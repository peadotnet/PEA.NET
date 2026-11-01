using FluentAssertions;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.PopulationTests
{
    public class FlatPopulationStatisticsTests
    {
        [Fact]
        public void GivenEntities_WhenAdded_ThenTheStatisticsIncludeThem()
        {
            var population = TestPopulations.Of(TestEntities.WithFitness(1.0), TestEntities.WithFitness(3.0));

            population.FitnessStatistics[0].Mean.Should().Be(2.0);
            population.FitnessStatistics[0].Count.Should().Be(2);
        }

        [Fact]
        public void GivenEntityWithoutFitness_WhenAdded_ThenTheStatisticsAreUnchanged()
        {
            var population = TestPopulations.Of(TestEntities.WithFitness(1.0));

            population.Add(new PlainEntity());

            population.FitnessStatistics[0].Mean.Should().Be(1.0);
            population.FitnessStatistics[0].Count.Should().Be(1);
        }

        [Fact]
        public void GivenEntityWithoutFitness_WhenRemoved_ThenTheStatisticsAreUnchanged()
        {
            var withoutFitness = new PlainEntity();
            var population = TestPopulations.Of(withoutFitness, TestEntities.WithFitness(1.0));

            population.Remove(withoutFitness);

            population.FitnessStatistics[0].Mean.Should().Be(1.0);
            population.FitnessStatistics[0].Count.Should().Be(1);
        }

        [Fact]
        public void GivenEntityThatIsNotTheLast_WhenRemoved_ThenTheStatisticsExcludeIt()
        {
            var removed = TestEntities.WithFitness(1.0);
            var population = TestPopulations.Of(removed, TestEntities.WithFitness(3.0));

            population.Remove(removed);

            population.FitnessStatistics[0].Mean.Should().Be(3.0);
            population.FitnessStatistics[0].Count.Should().Be(1);
        }

        [Fact]
        public void GivenIndex_WhenRemovedAt_ThenTheStatisticsExcludeThatEntity()
        {
            var population = TestPopulations.Of(TestEntities.WithFitness(1.0), TestEntities.WithFitness(3.0));

            population.RemoveAt(0);

            population.FitnessStatistics[0].Mean.Should().Be(3.0);
            population.FitnessStatistics[0].Count.Should().Be(1);
        }

        [Fact]
        public void GivenNewcomerWithTheIndexOfAMember_WhenReplacing_ThenTheStatisticsSwapTheirFitness()
        {
            var population = TestPopulations.Of(TestEntities.WithFitness(1.0), TestEntities.WithFitness(3.0));
            var newcomer = TestEntities.WithFitness(5.0);
            newcomer.IndexInPopulation = 0;

            population.Replace(newcomer);

            population.FitnessStatistics[0].Mean.Should().Be(4.0);
            population.FitnessStatistics[0].Count.Should().Be(2);
        }

        [Fact]
        public void GivenIndex_WhenReplacingAt_ThenTheStatisticsSwapTheirFitness()
        {
            var population = TestPopulations.Of(TestEntities.WithFitness(1.0), TestEntities.WithFitness(3.0));

            population.Replace(1, TestEntities.WithFitness(7.0));

            population.FitnessStatistics[0].Mean.Should().Be(4.0);
            population.FitnessStatistics[0].Count.Should().Be(2);
        }
    }
}
