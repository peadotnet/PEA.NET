using System;
using FluentAssertions;
using Pea.Algorithm;
using Pea.Archive;
using Pea.Configuration;
using Pea.Configuration.Implementation;
using Pea.Configuration.Scenarios;
using Pea.Engine;
using Pea.Fitness;
using Pea.Entity;
using Pea.Evaluation;
using Pea.Population;
using Pea.Rnd;
using Pea.StopCriteria;
using Pea.Tests.AlgorithmTests;
using Pea.Tests.ChromosomeTests.SortedSubsetTests;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.EngineTests
{
    public class IslandEngineFactoryTests
    {
        private const string SubProblemKey = "A";
        private const int Seed = 20251127;

        [Fact]
        public void GivenGlobalFitnessDescription_WhenCreate_ThenTheAlgorithmComparesByIt()
        {
            var settings = Settings();
            settings.Fitness = new FitnessDescription(new[] { new ObjectiveDescription(0, Goal.Minimize, null) });

            var engine = IslandEngineFactory.Create(SubProblemKey, settings, Seed);

            engine.Algorithm.FitnessComparer.Compare(new[] { 1.0 }, new[] { 2.0 }).Should().Be(-1);
        }

        [Fact]
        public void GivenNoFitnessDescription_WhenCreate_ThenTheAlgorithmMaximizesOneValue()
        {
            var engine = IslandEngineFactory.Create(SubProblemKey, Settings(), Seed);

            var comparer = engine.Algorithm.FitnessComparer;
            comparer.IsMultiObjective.Should().BeFalse();
            comparer.FitnessLength.Should().Be(1);
            comparer.Compare(new[] { 1.0 }, new[] { 2.0 }).Should().Be(1);
        }

        [Fact]
        public void GivenSortedSubsetWithNeighborhoodConflictDetector_WhenCreate_ThenTheEngineIsCreated()
        {
            var builder = new PeaSettingsBuilder();
            builder.WithRandom<FastRandom>().WithSeed(Seed);
            builder.AddSubProblem(SubProblemKey, new VehicleScheduling(20))
                .AddConflictDetector<DifferentParityConflictDetector>();
            var settings = builder.Build();

            Action create = () => IslandEngineFactory.Create(SubProblemKey, settings, Seed);

            create.Should().NotThrow();
        }

        [Fact]
        public void GivenMinimizingFitnessDescription_WhenCreate_ThenTheEnginesArchiveJudgesByIt()
        {
            var lower = TestEntities.WithFitness(1.0);
            var settings = Settings();
            settings.Fitness = new FitnessDescription(new[] { new ObjectiveDescription(0, Goal.Minimize, null) });
            var engine = IslandEngineFactory.Create(SubProblemKey, settings, Seed);
            engine.Archive.TryMerge(TestEntities.WithFitness(2.0));

            engine.Archive.TryMerge(lower);

            engine.Archive.Should().Equal(lower);
        }

        [Fact]
        public void GivenPopulationSizeInTheSettings_WhenCreate_ThenTheAlgorithmsPopulationHasThatMaximum()
        {
            var settings = SettingsOf(new PopulationSizeScenario(7));

            var engine = IslandEngineFactory.Create(SubProblemKey, settings, Seed);

            engine.Algorithm.Population.MaxNumberOfEntities.Should().Be(7);
        }

        [Fact]
        public void GivenNoPopulationSizeInTheSettings_WhenCreate_ThenTheAlgorithmsPopulationHasTheDefaultMaximum()
        {
            var settings = SettingsOf(new PopulationSizeScenario(null));

            var engine = IslandEngineFactory.Create(SubProblemKey, settings, Seed);

            engine.Algorithm.Population.MaxNumberOfEntities.Should().Be(100);
        }

        [Fact]
        public void GivenStopCriteriaInTheSettings_WhenCreate_ThenTheEngineHoldsThem()
        {
            var settings = Settings();

            var engine = IslandEngineFactory.Create(SubProblemKey, settings, Seed);

            engine.StopCriteria.Should().BeSameAs(settings.StopCriteria);
        }

        [Fact]
        public void GivenStopCriteriaInTheSettings_WhenTheCreatedEngineRunsOnce_ThenTheirDecisionIsReturned()
        {
            var decision = new StopDecision(true, "decided by the settings' criteria");
            var settings = RunnableSettings();
            settings.StopCriteria = new FixedStopCriteria(decision);
            var engine = IslandEngineFactory.Create(SubProblemKey, settings, Seed);
            engine.SetEvaluationCallback(ZeroFitness());
            engine.Init(new TestInitData());

            var result = engine.RunOnce();

            result.Should().BeSameAs(decision);
        }

        private static PeaSettings RunnableSettings()
        {
            var builder = new PeaSettingsBuilder();
            builder.WithRandom<FastRandom>().WithSeed(Seed);
            builder.AddSubProblem(SubProblemKey, new TravelingSalesman(10));
            builder.WithEntityType<PlainEntity>();
            builder.SetParameter(Algorithm.ParameterNames.PopulationInitTimeout, 1000);
            return builder.Build();
        }

        private static EvaluationDelegate ZeroFitness()
        {
            var evaluation = new TestEvaluation(new ParameterSet());
            return entities =>
            {
                for (int i = 0; i < entities.Count; i++)
                {
                    evaluation.Evaluate(entities[i], 1);
                }
                return entities;
            };
        }

        private sealed class FixedStopCriteria : IStopCriteria
        {
            private readonly StopDecision _decision;

            public FixedStopCriteria(StopDecision decision)
            {
                _decision = decision;
            }

            public StopDecision MakeDecision(IPopulation population, IArchive archive, IFitnessComparer fitnessComparer) => _decision;
        }

        private static PeaSettings Settings() => SettingsOf(new TravelingSalesman(10));

        private static PeaSettings SettingsOf(IScenario scenario)
        {
            var builder = new PeaSettingsBuilder();
            builder.WithRandom<FastRandom>().WithSeed(Seed);
            builder.AddSubProblem(SubProblemKey, scenario);
            return builder.Build();
        }

        private sealed class PopulationSizeScenario : IScenario
        {
            private readonly int? _populationSize;

            public PopulationSizeScenario(int? populationSize)
            {
                _populationSize = populationSize;
            }

            public SubProblemBuilder Apply(string key, SubProblemBuilder subProblemBuilder)
            {
                var subProblem = subProblemBuilder
                    .WithEncoding<Pea.Chromosome.Permutation>(key)
                    .WithAlgorithm<SteadyState>()
                    .SetParameter("ProblemSize", 10);

                return _populationSize.HasValue
                    ? subProblem.SetParameter(Algorithm.ParameterNames.PopulationSize, _populationSize.Value)
                    : subProblem;
            }
        }
    }
}
