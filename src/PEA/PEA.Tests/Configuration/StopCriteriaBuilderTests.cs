using System;
using FluentAssertions;
using Pea.Configuration;
using Pea.Configuration.Implementation;
using Pea.Configuration.StopCriteria;
using Xunit;
using static Pea.Tests.TestInfrastructure.StopCriteriaDescriptions;

namespace Pea.Tests.Configuration
{
    public class StopCriteriaBuilderTests
    {
        [Fact]
        public void GivenAnIterationCount_WhenIterationsReached_ThenTheRunStopsAfterThatManyIterations()
        {
            var settings = BuildWithStop(s => s.IterationsReached(5));

            Describe(settings.StopCriteria).Should().Be("Iterations(5)");
        }

        [Fact]
        public void GivenOneIteration_WhenIterationsReached_ThenTheCriterionIsKept()
        {
            var settings = BuildWithStop(s => s.IterationsReached(1));

            Describe(settings.StopCriteria).Should().Be("Iterations(1)");
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void GivenAnIterationCountBelowOne_WhenIterationsReached_ThenThrowsArgumentOutOfRange(int countdownInitValue)
        {
            var builder = new PeaSettingsBuilder();

            Action stopWhen = () => builder.StopWhen(s => s.IterationsReached(countdownInitValue));

            stopWhen.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("countdownInitValue");
        }

        [Fact]
        public void GivenATimeout_WhenTimeoutElapsed_ThenTheRunStopsAfterThatManyMilliseconds()
        {
            var settings = BuildWithStop(s => s.TimeoutElapsed(2000));

            Describe(settings.StopCriteria).Should().Be("Timeout(2000)");
        }

        [Fact]
        public void GivenOneMillisecond_WhenTimeoutElapsed_ThenTheCriterionIsKept()
        {
            var settings = BuildWithStop(s => s.TimeoutElapsed(1));

            Describe(settings.StopCriteria).Should().Be("Timeout(1)");
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void GivenATimeoutBelowOneMillisecond_WhenTimeoutElapsed_ThenThrowsArgumentOutOfRange(int timeoutMilliseconds)
        {
            var builder = new PeaSettingsBuilder();

            Action stopWhen = () => builder.StopWhen(s => s.TimeoutElapsed(timeoutMilliseconds));

            stopWhen.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("timeoutMilliseconds");
        }

        [Fact]
        public void GivenLimitValues_WhenFitnessLimitExceeded_ThenTheLimitIsKept()
        {
            var builder = new PeaSettingsBuilder()
                .WithFitness(f => f.Maximize(0).ThenMinimize(1))
                .StopWhen(s => s.FitnessLimitExceeded(1.5, -2.0));

            var settings = builder.Build();

            Describe(settings.StopCriteria).Should().Be("FitnessLimit(1.5, -2)");
        }

        [Fact]
        public void GivenTheLimitArrayChangedAfterStopWhen_WhenBuild_ThenTheLimitPassedToStopWhenIsKept()
        {
            var limit = new[] { 1.5, -2.0 };
            var builder = new PeaSettingsBuilder()
                .WithFitness(f => f.Maximize(0).ThenMinimize(1))
                .StopWhen(s => s.FitnessLimitExceeded(limit));
            limit[0] = 9.0;

            var settings = builder.Build();

            Describe(settings.StopCriteria).Should().Be("FitnessLimit(1.5, -2)");
        }

        [Fact]
        public void GivenNullLimitValues_WhenFitnessLimitExceeded_ThenThrowsArgumentNull()
        {
            var builder = new PeaSettingsBuilder();

            Action stopWhen = () => builder.StopWhen(s => s.FitnessLimitExceeded(null!));

            stopWhen.Should().Throw<ArgumentNullException>().WithParameterName("fitnessLimit");
        }

        [Fact]
        public void GivenNoLimitValues_WhenFitnessLimitExceeded_ThenThrowsArgument()
        {
            var builder = new PeaSettingsBuilder();

            Action stopWhen = () => builder.StopWhen(s => s.FitnessLimitExceeded());

            stopWhen.Should().ThrowExactly<ArgumentException>().WithParameterName("fitnessLimit");
        }

        [Fact]
        public void GivenALimitValueThatIsNaN_WhenFitnessLimitExceeded_ThenThrowsArgument()
        {
            var builder = new PeaSettingsBuilder();

            Action stopWhen = () => builder.StopWhen(s => s.FitnessLimitExceeded(1.0, double.NaN));

            stopWhen.Should().ThrowExactly<ArgumentException>().WithParameterName("fitnessLimit");
        }

        private static PeaSettings BuildWithStop(Func<StopCriteriaBuilder, StopCriteriaDefinition> configure)
        {
            return new PeaSettingsBuilder().StopWhen(configure).Build();
        }
    }
}
