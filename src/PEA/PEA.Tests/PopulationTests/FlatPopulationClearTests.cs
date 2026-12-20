using FluentAssertions;
using Pea.Population;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.PopulationTests
{
    public class FlatPopulationClearTests
    {
        [Fact]
        public void GivenMembers_WhenCleared_ThenThePopulationIsEmpty()
        {
            var population = TestPopulations.Of(TestEntities.WithFitness(1.0), TestEntities.WithFitness(3.0));

            population.Clear();

            population.Count.Should().Be(0);
        }

        [Fact]
        public void GivenClearedPopulation_WhenAddingANewcomer_ThenTheStatisticsIncludeOnlyTheNewcomer()
        {
            var population = TestPopulations.Of(TestEntities.WithFitness(1.0), TestEntities.WithFitness(3.0));
            population.Clear();

            population.Add(TestEntities.WithFitness(5.0));

            population.FitnessStatistics[0].Mean.Should().Be(5.0);
            population.FitnessStatistics[0].Count.Should().Be(1);
        }

        [Fact]
        public void GivenTwoFitnessValues_WhenCleared_ThenTheStatisticsOfTheSecondValueStartOver()
        {
            var population = new FlatPopulation(2, 0, 1);
            population.Add(TestEntities.WithFitness(1.0, 3.0));

            population.Clear();

            population.FitnessStatistics[1].Count.Should().Be(0);
        }
    }
}
