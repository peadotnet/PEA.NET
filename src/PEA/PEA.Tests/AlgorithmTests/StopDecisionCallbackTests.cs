using System;
using System.Collections.Generic;
using FluentAssertions;
using Pea.Algorithm;
using Pea.Entity;
using Pea.Evaluation;
using Pea.Population;
using Pea.Rnd;
using Pea.StopCriteria;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.AlgorithmTests
{
    public class StopDecisionCallbackTests
    {
        [Theory]
        [InlineData(typeof(SteadyState))]
        [InlineData(typeof(GenerationalGenetic))]
        public void GivenStopDecisionCallback_WhenRunningOnce_ThenTheAlgorithmReturnsItsDecision(Type factoryType)
        {
            var decision = new StopDecision(true, "decided by the engine");
            var algorithm = InitializedAlgorithm(factoryType, _ => { }, () => decision);

            var result = algorithm.RunOnce();

            result.Should().BeSameAs(decision);
        }

        [Theory]
        [InlineData(typeof(SteadyState))]
        [InlineData(typeof(GenerationalGenetic))]
        public void GivenInitializedAlgorithm_WhenRunningOnce_ThenTheStopDecisionIsAskedOnceAfterTheMerge(Type factoryType)
        {
            var calls = new List<string>();
            var algorithm = InitializedAlgorithm(factoryType, _ => calls.Add("merge"), () =>
            {
                calls.Add("stop");
                return new StopDecision(false);
            });
            calls.Clear();

            algorithm.RunOnce();

            calls.Should().Equal("merge", "stop");
        }

        private static IAlgorithm InitializedAlgorithm(Type factoryType, Action<IEntityList> mergeToBests, Func<StopDecision> makeStopDecision)
        {
            var factory = (IAlgorithmFactory)Activator.CreateInstance(factoryType)!;
            var algorithm = factory.GetAlgorithm(Parameters(), Creators(), mergeToBests, makeStopDecision);
            algorithm.FitnessComparer = TestComparers.AllMaximized(1);
            algorithm.Selections = new SimpleProvider<ISelection>().Add(new FirstEntitiesSelection(), 1.0);
            algorithm.EntityCrossover = new FreshEntitiesCrossover();
            algorithm.EntityMutation = new NoMutation();
            algorithm.Replacements = new SimpleProvider<IReplacement>().Add(new NoReplacement(), 1.0);
            algorithm.SetEvaluationCallback(entities => entities);
            algorithm.InitPopulation();
            return algorithm;
        }

        private static ParameterSet Parameters()
        {
            var parameters = new ParameterSet();
            parameters.SetValue(Algorithm.ParameterNames.PopulationSize, 3, ParameterSource.UserSetting);
            parameters.SetValue(Algorithm.ParameterNames.SelectionRate, 1, ParameterSource.UserSetting);
            parameters.SetValue(Algorithm.ParameterNames.PopulationInitTimeout, 1000, ParameterSource.UserSetting);
            return parameters;
        }

        private static IProvider<IEntityCreator> Creators() =>
            new SimpleProvider<IEntityCreator>().Add(new EvaluatedEntityCreator(), 1.0);

        private sealed class EvaluatedEntityCreator : IEntityCreator
        {
            public EntityBase CreateEntity() => TestEntities.WithFitness(1.0);

            public void Init(IEvaluationInitData initData)
            {
            }
        }

        private sealed class FirstEntitiesSelection : ISelection
        {
            public IEntityList Select(IEntityList entities, int count)
            {
                var selected = new EntityList(count);
                for (int i = 0; i < count; i++)
                {
                    selected.Add(entities[i]);
                }
                return selected;
            }
        }

        private sealed class FreshEntitiesCrossover : IEntityCrossover
        {
            public IEntityList Cross(IEntityList parents, int count)
            {
                var children = new EntityList(count);
                for (int i = 0; i < count; i++)
                {
                    children.Add(TestEntities.WithFitness(1.0));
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

        private sealed class NoReplacement : IReplacement
        {
            public IEntityList Replace(IPopulation targetPopulation, IEntityList offspring, IEntityList parents, IPopulation sourcePopulation) =>
                new EntityList(0);
        }
    }
}
