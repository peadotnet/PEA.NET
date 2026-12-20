using System;
using System.Collections.Generic;
using FluentAssertions;
using NSubstitute;
using Pea.Algorithm;
using Pea.Algorithm.Implementation;
using Pea.Entity;
using Pea.Population;
using Pea.Population.Replacement;
using Pea.Rnd;
using Pea.StopCriteria;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.AlgorithmTests
{
    public class GenerationalGeneticAlgorithmTests
    {
        [Fact]
        public void GivenPopulation_WhenRunningOnce_ThenANewPopulationTakesItsPlace()
        {
            var population = PopulationOf(minNumberOfEntities: 2, maxNumberOfEntities: 4);
            var algorithm = Create(population);

            algorithm.RunOnce();

            algorithm.Population.Should().NotBeSameAs(population);
        }

        [Fact]
        public void GivenPopulation_WhenRunningOnce_ThenTheNewPopulationHoldsTheOffspring()
        {
            var crossover = new RecordingCrossover();
            var algorithm = Create(PopulationOf(minNumberOfEntities: 2, maxNumberOfEntities: 4), crossover);

            algorithm.RunOnce();

            algorithm.Population.Members().Should().Equal(crossover.Children.Members());
        }

        [Fact]
        public void GivenPopulationLimits_WhenRunningOnce_ThenTheMinimumIsTheParentCount()
        {
            var selection = new RecordingSelection();
            var algorithm = Create(PopulationOf(minNumberOfEntities: 4, maxNumberOfEntities: 10), selection: selection);

            algorithm.RunOnce();

            selection.Counts.Should().Equal(4);
        }

        [Fact]
        public void GivenPopulationLimits_WhenRunningOnce_ThenTheMaximumIsTheOffspringCount()
        {
            var crossover = new RecordingCrossover();
            var algorithm = Create(PopulationOf(minNumberOfEntities: 4, maxNumberOfEntities: 10), crossover);

            algorithm.RunOnce();

            crossover.Counts.Should().Equal(10);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        public void GivenPopulationMinimumBelowTwo_WhenRunningOnce_ThenTwoParentsAreSelected(int minNumberOfEntities)
        {
            var selection = new RecordingSelection();
            var algorithm = Create(PopulationOf(minNumberOfEntities, maxNumberOfEntities: 6), selection: selection);

            algorithm.RunOnce();

            selection.Counts.Should().Equal(2);
        }

        [Fact]
        public void GivenMergeCallback_WhenRunningOnce_ThenItSeesTheNewPopulation()
        {
            var population = PopulationOf(minNumberOfEntities: 2, maxNumberOfEntities: 4);
            IPopulation? seen = null;
            GenerationalGeneticAlgorithm algorithm = null!;
            algorithm = Create(population, mergeToBests: _ => seen = algorithm.Population);

            algorithm.RunOnce();

            seen.Should().NotBeSameAs(population).And.BeSameAs(algorithm.Population);
        }

        [Fact]
        public void GivenStopDecisionCallback_WhenRunningOnce_ThenItSeesTheNewPopulation()
        {
            var population = PopulationOf(minNumberOfEntities: 2, maxNumberOfEntities: 4);
            IPopulation? seen = null;
            GenerationalGeneticAlgorithm algorithm = null!;
            algorithm = Create(population, makeStopDecision: () =>
            {
                seen = algorithm.Population;
                return new StopDecision(false);
            });

            algorithm.RunOnce();

            seen.Should().NotBeSameAs(population).And.BeSameAs(algorithm.Population);
        }

        [Fact]
        public void GivenMergeCallback_WhenRunningOnce_ThenItReceivesTheEvaluatedOffspring()
        {
            var crossover = new RecordingCrossover();
            IEntityList? merged = null;
            var algorithm = Create(PopulationOf(minNumberOfEntities: 2, maxNumberOfEntities: 4), crossover, mergeToBests: entities => merged = entities);

            algorithm.RunOnce();

            merged!.Members().Should().Equal(crossover.Children.Members());
        }

        [Fact]
        public void GivenElitistReplacementAndOnlyLethalOffspring_WhenRunningOnce_ThenThePopulationKeepsTheBestEntity()
        {
            var best = TestEntities.WithFitness(9.0);
            var population = PopulationOf(2, 3, TestEntities.WithFitness(4.0), best, TestEntities.WithFitness(2.0));
            var algorithm = Create(population, replacement: Elitist(), evaluate: _ => new EntityList(0));

            algorithm.RunOnce();

            algorithm.Population.Members().Should().Equal(best);
        }

        [Fact]
        public void GivenElitistReplacement_WhenRunningManyGenerations_ThenThePopulationBestNeverWorsens()
        {
            var algorithm = Create(PopulationOf(minNumberOfEntities: 2, maxNumberOfEntities: 10), new RandomFitnessCrossover(seed: 1), replacement: Elitist());
            var bests = new List<double> { Best(algorithm.Population) };

            for (int generation = 0; generation < 50; generation++)
            {
                algorithm.RunOnce();
                bests.Add(Best(algorithm.Population));
            }

            bests.Should().BeInAscendingOrder();
        }

        private static GenerationalGeneticAlgorithm Create(IPopulation population, IEntityCrossover? crossover = null, ISelection? selection = null,
            IReplacement? replacement = null, Action<IEntityList>? mergeToBests = null, Func<StopDecision>? makeStopDecision = null,
            EvaluationDelegate? evaluate = null)
        {
            var algorithm = new GenerationalGeneticAlgorithm(new ParameterSet(), new SimpleProvider<IEntityCreator>(), population,
                mergeToBests ?? (_ => { }), makeStopDecision ?? (() => new StopDecision(false)));
            algorithm.FitnessComparer = TestComparers.AllMaximized(1);
            algorithm.Selections = new SimpleProvider<ISelection>().Add(selection ?? new RecordingSelection(), 1.0);
            algorithm.EntityCrossover = crossover ?? new RecordingCrossover();
            algorithm.EntityMutation = new NoMutation();
            algorithm.Replacements = new SimpleProvider<IReplacement>().Add(replacement ?? ReinsertAll(), 1.0);
            algorithm.SetEvaluationCallback(evaluate ?? (entities => entities));
            return algorithm;
        }

        private static FlatPopulation PopulationOf(int minNumberOfEntities, int maxNumberOfEntities, params EntityBase[] entities)
        {
            var population = new FlatPopulation(1, minNumberOfEntities, maxNumberOfEntities);
            for (int i = 0; i < entities.Length; i++)
            {
                population.Add(entities[i]);
            }
            for (int i = entities.Length; i < maxNumberOfEntities; i++)
            {
                population.Add(TestEntities.WithFitness(0.5));
            }
            return population;
        }

        private static IReplacement ReinsertAll() =>
            new ReinsertAll(Substitute.For<IRandom>(), TestComparers.AllMaximized(1), new ParameterSet());

        private static IReplacement Elitist() =>
            new ElitistReplacement(Substitute.For<IRandom>(), TestComparers.AllMaximized(1), new ParameterSet());

        private static double Best(IPopulation population)
        {
            var best = double.MinValue;
            for (int i = 0; i < population.Count; i++)
            {
                best = Math.Max(best, population[i].FitnessValues[0]);
            }
            return best;
        }

        private sealed class RecordingSelection : ISelection
        {
            public List<int> Counts { get; } = new List<int>();

            public IEntityList Select(IEntityList entities, int count)
            {
                Counts.Add(count);
                var selected = new EntityList(count);
                for (int i = 0; i < count; i++)
                {
                    selected.Add(entities[i % entities.Count]);
                }
                return selected;
            }
        }

        private sealed class RecordingCrossover : IEntityCrossover
        {
            public List<int> Counts { get; } = new List<int>();

            public IEntityList Children { get; private set; } = new EntityList(0);

            public IEntityList Cross(IEntityList parents, int count)
            {
                Counts.Add(count);
                Children = new EntityList(count);
                for (int i = 0; i < count; i++)
                {
                    Children.Add(TestEntities.WithFitness(i + 1.0));
                }
                return Children;
            }
        }

        private sealed class RandomFitnessCrossover : IEntityCrossover
        {
            private readonly Random _random;

            public RandomFitnessCrossover(int seed)
            {
                _random = new Random(seed);
            }

            public IEntityList Cross(IEntityList parents, int count)
            {
                var children = new EntityList(count);
                for (int i = 0; i < count; i++)
                {
                    children.Add(TestEntities.WithFitness(_random.NextDouble()));
                }
                return children;
            }
        }

        private sealed class NoMutation : IEntityMutation
        {
            public void Mutate(IEntityList entities)
            {
            }
        }
    }
}
