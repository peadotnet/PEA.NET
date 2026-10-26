using FluentAssertions;
using Pea.Entity;
using Pea.StopCriteria;
using Pea.StopCriteria.Implementation;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests
{
    public class FitnessLimitExceededTests
    {
        private static bool MustStop(double limit, double bestFitness)
        {
            var population = TestPopulations.Of();
            population.Bests = new List<EntityBase> { TestEntities.WithFitness(bestFitness) };
            var criteria = new FitnessLimitExceededStopCriteria(limit);

            return criteria.MakeDecision(population, TestComparers.AllMaximized(1)).MustStop;
        }

        [Fact]
        public void GivenBestBetterThanTheLimit_WhenDeciding_ThenItStops()
        {
            MustStop(limit: -7545, bestFitness: -7000).Should().BeTrue();
        }

        [Fact]
        public void GivenBestEqualToTheLimit_WhenDeciding_ThenItGoesOn()
        {
            MustStop(limit: -7545, bestFitness: -7545).Should().BeFalse();
        }

        [Fact]
        public void GivenBestWorseThanTheLimit_WhenDeciding_ThenItGoesOn()
        {
            MustStop(limit: -7545, bestFitness: -7849).Should().BeFalse();
        }

        [Fact]
        public void GivenLimitValues_WhenCreated_ThenTheyAreExposed()
        {
            new FitnessLimitExceededStopCriteria(1.0, 2.0).FitnessLimit.ToArray().Should().Equal(1.0, 2.0);
        }

        [Fact]
        public void GivenNoLimitValues_WhenBuildingTheCriteria_ThenArgumentExceptionIsThrown()
        {
            Action build = () => StopCriteriaBuilder.StopWhen().FitnessLimitExceeded();

            build.Should().Throw<ArgumentException>();
        }
    }
}
