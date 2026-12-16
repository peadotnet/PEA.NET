using FluentAssertions;
using Pea.Algorithm;
using Pea.Algorithm.Implementation;
using Pea.Entity;
using Pea.Evaluation;
using Pea.Population;
using Pea.Rnd;
using Pea.StopCriteria;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.AlgorithmTests
{
    public class InitPopulationTests
    {
        private const int PopulationSizeParameter = 3;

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

        [Fact]
        public void GivenInjectedPopulation_WhenInitializing_ThenTheAlgorithmFillsIt()
        {
            var population = new FlatPopulation(1, 0, PopulationSizeParameter);
            var algorithm = AlgorithmOn(population, entities => entities);

            algorithm.InitPopulation();

            population.Count.Should().Be(PopulationSizeParameter);
        }

        [Fact]
        public void GivenPopulationSmallerThanThePopulationSizeParameter_WhenInitializing_ThenThePopulationsMaximumDecides()
        {
            var population = new FlatPopulation(1, 0, PopulationSizeParameter - 1);
            var algorithm = AlgorithmOn(population, entities => entities);

            algorithm.InitPopulation();

            population.Count.Should().Be(PopulationSizeParameter - 1);
        }

        [Fact]
        public void GivenInitializedAlgorithm_WhenInitializingAgain_ThenThePopulationHoldsOnlyTheNewEntities()
        {
            IEntityList lastEvaluated = new EntityList(0);
            var algorithm = AlgorithmEvaluatedBy(entities =>
            {
                lastEvaluated = entities;
                return entities;
            });
            algorithm.InitPopulation();

            algorithm.InitPopulation();

            algorithm.Population.Members().Should().Equal(lastEvaluated.Members());
        }

        private static IEntityList KeepFirst(IEntityList entities, EntityList kept)
        {
            kept.Add(entities[0]);
            return kept;
        }

        private static SimpleSteadyStateGeneticAlgorithm AlgorithmEvaluatedBy(EvaluationDelegate evaluate, Action<IEntityList>? mergeToBests = null) =>
            AlgorithmOn(new FlatPopulation(1, 0, PopulationSizeParameter), evaluate, mergeToBests);

        private static SimpleSteadyStateGeneticAlgorithm AlgorithmOn(IPopulation population, EvaluationDelegate evaluate, Action<IEntityList>? mergeToBests = null)
        {
            var parameters = new ParameterSet();
            parameters.SetValue(Algorithm.ParameterNames.PopulationSize, PopulationSizeParameter, ParameterSource.UserSetting);
            parameters.SetValue(Algorithm.ParameterNames.PopulationInitTimeout, 1000, ParameterSource.UserSetting);

            var creators = new SimpleProvider<IEntityCreator>().Add(new EvaluatedEntityCreator(), 1.0);
            var algorithm = new SimpleSteadyStateGeneticAlgorithm(parameters, creators, population, mergeToBests ?? (_ => { }), () => new StopDecision(false));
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
