using FluentAssertions;
using Pea.Archive.Implementation;
using Pea.Fitness;
using Pea.Fitness.Implementation;
using Pea.StopCriteria.Implementation;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests
{
    public class FitnessLimitExceededTests
    {
        private static bool MustStop(double limit, double bestFitness, Goal goal = Goal.Maximize)
        {
            var comparer = new FitnessComparer(new Objective(0, goal));
            var archive = new UnboundedArchive(comparer);
            archive.TryMerge(TestEntities.WithFitness(bestFitness));
            var criteria = new FitnessLimitExceededStopCriteria(limit);

            return criteria.MakeDecision(TestPopulations.Of(), archive, comparer).MustStop;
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
        public void GivenMinimizedBestBelowTheLimit_WhenDeciding_ThenItStops()
        {
            MustStop(limit: 7545, bestFitness: 7544.37, goal: Goal.Minimize).Should().BeTrue();
        }

        [Fact]
        public void GivenMinimizedBestEqualToTheLimit_WhenDeciding_ThenItGoesOn()
        {
            MustStop(limit: 7545, bestFitness: 7545, goal: Goal.Minimize).Should().BeFalse();
        }

        [Fact]
        public void GivenMinimizedBestAboveTheLimit_WhenDeciding_ThenItGoesOn()
        {
            MustStop(limit: 7545, bestFitness: 7849, goal: Goal.Minimize).Should().BeFalse();
        }

        [Fact]
        public void GivenLimitValues_WhenCreated_ThenTheyAreExposed()
        {
            new FitnessLimitExceededStopCriteria(1.0, 2.0).FitnessLimit.ToArray().Should().Equal(1.0, 2.0);
        }
    }
}
