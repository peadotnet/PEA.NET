using System;
using FluentAssertions;
using Pea.Algorithm;
using Pea.Entity;
using Pea.Fitness;
using Pea.Fitness.Implementation;
using Pea.Population;
using Pea.Rnd;
using Pea.StopCriteria;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.AlgorithmTests
{
    public class CreatePopulationTests
    {
        [Theory]
        [InlineData(typeof(SteadyState))]
        [InlineData(typeof(GenerationalGenetic))]
        public void GivenPopulationSize_WhenCreatingTheAlgorithm_ThenItsPopulationsMaximumIsThatSize(Type factoryType)
        {
            var factory = TestAlgorithmFactories.Create(factoryType, TestComparers.AllMaximized(1), Parameters(size: 10, selectionRate: 0.3));

            var population = PopulationOf(factory);

            population.MaxNumberOfEntities.Should().Be(10);
        }

        [Theory]
        [InlineData(typeof(SteadyState))]
        [InlineData(typeof(GenerationalGenetic))]
        public void GivenSelectionRate_WhenCreatingTheAlgorithm_ThenItsPopulationsMinimumIsThatShareOfTheSize(Type factoryType)
        {
            var factory = TestAlgorithmFactories.Create(factoryType, TestComparers.AllMaximized(1), Parameters(size: 10, selectionRate: 0.3));

            var population = PopulationOf(factory);

            population.MinNumberOfEntities.Should().Be(3);
        }

        [Theory]
        [InlineData(typeof(SteadyState))]
        [InlineData(typeof(GenerationalGenetic))]
        public void GivenComparerReadingThreeValues_WhenCreatingTheAlgorithm_ThenItsPopulationsStatisticsTrackThreeValues(Type factoryType)
        {
            IFitnessComparer comparer = new FitnessComparer(new Objective(2));
            var factory = TestAlgorithmFactories.Create(factoryType, comparer, Parameters(size: 10, selectionRate: 0.3));

            var population = PopulationOf(factory);

            population.FitnessStatistics.Length.Should().Be(3);
        }

        private static IPopulation PopulationOf(AlgorithmFactory factory) =>
            factory.CreateAlgorithm(NoCreators(), _ => { }, () => new StopDecision(false)).Population;

        private static ParameterSet Parameters(int size, double selectionRate)
        {
            var parameters = new ParameterSet();
            parameters.SetValue(Algorithm.ParameterNames.PopulationSize, size, ParameterSource.UserSetting);
            parameters.SetValue(Algorithm.ParameterNames.SelectionRate, selectionRate, ParameterSource.UserSetting);
            return parameters;
        }

        private static IProvider<IEntityCreator> NoCreators() =>
            new SimpleProvider<IEntityCreator>().Add(new NoEntityCreator(), 1.0);
    }
}
