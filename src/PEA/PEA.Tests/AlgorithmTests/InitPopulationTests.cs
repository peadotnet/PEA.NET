using FluentAssertions;
using Pea.Algorithm;
using Pea.Algorithm.Implementation;
using Pea.Entity;
using Pea.Evaluation;
using Pea.Rnd;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.AlgorithmTests
{
    public class InitPopulationTests
    {
        [Fact]
        public void GivenEvaluationDroppingEntities_WhenInitializing_ThenOnlyTheReturnedEntitiesEnterThePopulation()
        {
            var kept = new EntityList(1);
            var algorithm = AlgorithmEvaluatedBy(entities => KeepFirst(entities, kept));

            algorithm.InitPopulation();

            algorithm.Population.Members().Should().Equal(kept.Members());
        }

        [Fact]
        public void GivenEvaluationDroppingEntities_WhenInitializing_ThenOnlyTheReturnedEntitiesAreMergedToBests()
        {
            var kept = new EntityList(1);
            var merged = new List<EntityBase>();
            var algorithm = AlgorithmEvaluatedBy(entities => KeepFirst(entities, kept), entities => merged.AddRange(entities.Members()));

            algorithm.InitPopulation();

            merged.Should().Equal(kept.Members());
        }

        [Fact]
        public void GivenEvaluationDroppingEveryEntity_WhenInitializing_ThenThePopulationIsEmpty()
        {
            var algorithm = AlgorithmEvaluatedBy(entities => new EntityList(0));

            algorithm.InitPopulation();

            algorithm.Population.Count.Should().Be(0);
        }

        private static IEntityList KeepFirst(IEntityList entities, EntityList kept)
        {
            kept.Add(entities[0]);
            return kept;
        }

        private static SimpleSteadyStateGeneticAlgorithm AlgorithmEvaluatedBy(EvaluationDelegate evaluate, Action<IEntityList>? mergeToBests = null)
        {
            var parameters = new ParameterSet();
            parameters.SetValue(ParameterNames.FitnessLength, 1, ParameterSource.UserSetting);
            parameters.SetValue(ParameterNames.PopulationSize, 3, ParameterSource.UserSetting);
            parameters.SetValue(ParameterNames.SelectionRate, 1, ParameterSource.UserSetting);
            parameters.SetValue(ParameterNames.PopulationInitTimeout, 1000, ParameterSource.UserSetting);

            var creators = new SimpleProvider<IEntityCreator>().Add(new EvaluatedEntityCreator(), 1.0);
            var algorithm = new SimpleSteadyStateGeneticAlgorithm(parameters, creators, mergeToBests ?? (_ => { }));
            algorithm.SetEvaluationCallback(evaluate);
            return algorithm;
        }

        private sealed class EvaluatedEntityCreator : IEntityCreator
        {
            public EntityBase CreateEntity() => TestEntities.WithFitness(1.0);

            public void Init(IEvaluationInitData initData)
            {
            }
        }
    }
}
