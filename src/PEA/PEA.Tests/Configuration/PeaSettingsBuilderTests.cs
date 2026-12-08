using System;
using FluentAssertions;
using Pea.Configuration;
using Pea.Configuration.Fitness;
using Pea.Configuration.Implementation;
using Pea.Fitness;
using Xunit;
using static Pea.Tests.TestInfrastructure.StopCriteriaDescriptions;

namespace Pea.Tests.Configuration
{
    public class PeaSettingsBuilderTests
    {
        [Fact]
        public void GivenBuilder_WhenWithFitness_ThenReturnsTheSameBuilder()
        {
            var builder = new PeaSettingsBuilder();

            var returned = builder.WithFitness(f => f.Minimize(0));

            returned.Should().BeSameAs(builder);
        }

        [Fact]
        public void GivenWithFitnessCalledTwice_WhenBuild_ThenTheLastCallWins()
        {
            var builder = new PeaSettingsBuilder()
                .WithFitness(f => f.Maximize(0))
                .WithFitness(f => f.Minimize(0));

            var settings = builder.Build();

            settings.Fitness.Should().BeEquivalentTo(new FitnessDescription(new[] { new ObjectiveDescription(0, Goal.Minimize, null) }));
        }

        [Fact]
        public void GivenNullConfigure_WhenWithFitness_ThenThrowsArgumentNull()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(null!);

            withFitness.Should().Throw<ArgumentNullException>().WithParameterName("configure");
        }

        [Fact]
        public void GivenConfigureReturningNull_WhenWithFitness_ThenThrowsArgument()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => null!);

            withFitness.Should().ThrowExactly<ArgumentException>().WithParameterName("configure");
        }

        [Fact]
        public void GivenDuplicateIndex_WhenWithFitness_ThenThrowsArgument()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Minimize(0).ThenMaximize(0));

            withFitness.Should().ThrowExactly<ArgumentException>().WithParameterName("configure");
        }

        [Fact]
        public void GivenIndexInALevelAndInAParetoMember_WhenWithFitness_ThenThrowsArgument()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Minimize(0).ThenPareto(p => p.Minimize(0).AndMaximize(1)));

            withFitness.Should().ThrowExactly<ArgumentException>().WithParameterName("configure");
        }

        [Fact]
        public void GivenIndexInTwoParetoMembers_WhenWithFitness_ThenThrowsArgument()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Pareto(p => p.Minimize(0).AndMaximize(0)));

            withFitness.Should().ThrowExactly<ArgumentException>().WithParameterName("configure");
        }

        [Fact]
        public void GivenIndexTwiceInsideOneParetoMember_WhenWithFitness_ThenThrowsArgument()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Pareto(p => p.Minimize(1).AndMinimize(0).ThenMaximize(0)));

            withFitness.Should().ThrowExactly<ArgumentException>().WithParameterName("configure");
        }

        [Fact]
        public void GivenEarlierFitness_WhenWithFitnessHasDuplicateIndex_ThenTheEarlierFitnessIsKept()
        {
            var builder = new PeaSettingsBuilder().WithFitness(f => f.Maximize(0));

            var rejected = Record.Exception(() => builder.WithFitness(f => f.Minimize(1).ThenMinimize(1)));

            rejected.Should().BeOfType<ArgumentException>();
            builder.Build().Fitness.Should().BeEquivalentTo(Levels(Objective(0, Goal.Maximize)));
        }

        [Fact]
        public void GivenGapBetweenIndices_WhenWithFitness_ThenTheLevelsAreKept()
        {
            var settings = BuildWithFitness(f => f.Minimize(0).ThenMaximize(2));

            settings.Fitness.Should().BeEquivalentTo(
                Levels(Objective(0, Goal.Minimize), Objective(2, Goal.Maximize)),
                options => options.WithStrictOrdering());
        }

        [Fact]
        public void GivenSingleLevelNotAtIndexZero_WhenWithFitness_ThenTheLevelIsKept()
        {
            var settings = BuildWithFitness(f => f.Minimize(1));

            settings.Fitness.Should().BeEquivalentTo(Levels(Objective(1, Goal.Minimize)));
        }

        [Fact]
        public void GivenBuilder_WhenStopWhen_ThenReturnsTheSameBuilder()
        {
            var builder = new PeaSettingsBuilder();

            var returned = builder.StopWhen(s => s.IterationsReached(1));

            returned.Should().BeSameAs(builder);
        }

        [Fact]
        public void GivenNoStopWhen_WhenBuild_ThenTheRunStopsAfterTenSeconds()
        {
            var builder = new PeaSettingsBuilder();

            var settings = builder.Build();

            Describe(settings.StopCriteria).Should().Be("Timeout(10000)");
        }

        [Fact]
        public void GivenStopWhenCalledTwice_WhenBuild_ThenTheLastCallWins()
        {
            var builder = new PeaSettingsBuilder()
                .StopWhen(s => s.IterationsReached(1))
                .StopWhen(s => s.TimeoutElapsed(2000));

            var settings = builder.Build();

            Describe(settings.StopCriteria).Should().Be("Timeout(2000)");
        }

        [Fact]
        public void GivenNullConfigure_WhenStopWhen_ThenThrowsArgumentNull()
        {
            var builder = new PeaSettingsBuilder();

            Action stopWhen = () => builder.StopWhen(null!);

            stopWhen.Should().Throw<ArgumentNullException>().WithParameterName("configure");
        }

        [Fact]
        public void GivenConfigureReturningNull_WhenStopWhen_ThenThrowsArgument()
        {
            var builder = new PeaSettingsBuilder();

            Action stopWhen = () => builder.StopWhen(s => null!);

            stopWhen.Should().ThrowExactly<ArgumentException>().WithParameterName("configure");
        }

        [Fact]
        public void GivenEarlierStopWhen_WhenStopWhenReturnsNull_ThenTheEarlierCriteriaIsKept()
        {
            var builder = new PeaSettingsBuilder().StopWhen(s => s.IterationsReached(1));

            var rejected = Record.Exception(() => builder.StopWhen(s => null!));

            rejected.Should().BeOfType<ArgumentException>();
            Describe(builder.Build().StopCriteria).Should().Be("Iterations(1)");
        }

        [Fact]
        public void GivenALimitLongerThanTheFitness_WhenBuild_ThenThrowsInvalidOperation()
        {
            var builder = new PeaSettingsBuilder()
                .WithFitness(f => f.Maximize(0).ThenMinimize(1))
                .StopWhen(s => s.FitnessLimitExceeded(1.0, 2.0, 3.0));

            Action build = () => builder.Build();

            build.Should().ThrowExactly<InvalidOperationException>()
                .WithMessage("The FitnessLimitExceeded limit length must equal the fitness length (2), which is the largest fitness index + 1.");
        }

        [Fact]
        public void GivenALimitShorterThanTheFitness_WhenBuild_ThenThrowsInvalidOperation()
        {
            var builder = new PeaSettingsBuilder()
                .WithFitness(f => f.Maximize(0).ThenMinimize(1).ThenMaximize(2))
                .StopWhen(s => s.FitnessLimitExceeded(1.0, 2.0));

            Action build = () => builder.Build();

            build.Should().ThrowExactly<InvalidOperationException>()
                .WithMessage("The FitnessLimitExceeded limit length must equal the fitness length (3), which is the largest fitness index + 1.");
        }

        [Fact]
        public void GivenNoWithFitnessAndALimitOfTwoValues_WhenBuild_ThenThrowsInvalidOperation()
        {
            var builder = new PeaSettingsBuilder()
                .StopWhen(s => s.FitnessLimitExceeded(1.0, 2.0));

            Action build = () => builder.Build();

            build.Should().ThrowExactly<InvalidOperationException>()
                .WithMessage("The FitnessLimitExceeded limit length must equal the fitness length (1), which is the largest fitness index + 1.");
        }

        [Fact]
        public void GivenAGapBetweenFitnessIndices_WhenBuild_ThenTheLimitMustCoverTheLargestIndex()
        {
            var builder = new PeaSettingsBuilder()
                .WithFitness(f => f.Maximize(0).ThenMinimize(2))
                .StopWhen(s => s.FitnessLimitExceeded(1.0, 2.0, 3.0));

            var settings = builder.Build();

            Describe(settings.StopCriteria).Should().Be("FitnessLimit(1, 2, 3)");
        }

        [Fact]
        public void GivenParetoMembersWithRefinedLevels_WhenBuild_ThenTheirIndicesCountInTheFitnessLength()
        {
            var builder = new PeaSettingsBuilder()
                .WithFitness(f => f.Maximize(0).ThenPareto(p => p.Maximize(1).ThenMinimize(3).AndMinimize(2)))
                .StopWhen(s => s.FitnessLimitExceeded(1.0, 2.0, 3.0, 4.0));

            var settings = builder.Build();

            Describe(settings.StopCriteria).Should().Be("FitnessLimit(1, 2, 3, 4)");
        }

        [Fact]
        public void GivenStopWhenBeforeWithFitness_WhenBuild_ThenTheLimitIsCheckedAgainstTheLastFitness()
        {
            var builder = new PeaSettingsBuilder()
                .StopWhen(s => s.FitnessLimitExceeded(1.0, 2.0))
                .WithFitness(f => f.Maximize(0).ThenMinimize(1));

            var settings = builder.Build();

            Describe(settings.StopCriteria).Should().Be("FitnessLimit(1, 2)");
        }

        [Fact]
        public void GivenAWrongLimitOnTheLeftOfOr_WhenBuild_ThenThrowsInvalidOperation()
        {
            var builder = new PeaSettingsBuilder()
                .StopWhen(s => s.FitnessLimitExceeded(1.0, 2.0).Or().IterationsReached(5));

            Action build = () => builder.Build();

            build.Should().ThrowExactly<InvalidOperationException>();
        }

        [Fact]
        public void GivenAWrongLimitOnTheRightOfAnd_WhenBuild_ThenThrowsInvalidOperation()
        {
            var builder = new PeaSettingsBuilder()
                .StopWhen(s => s.IterationsReached(5).And().FitnessLimitExceeded(1.0, 2.0));

            Action build = () => builder.Build();

            build.Should().ThrowExactly<InvalidOperationException>();
        }

        [Fact]
        public void GivenAWrongLimitInANestedOrDefinition_WhenBuild_ThenThrowsInvalidOperation()
        {
            var builder = new PeaSettingsBuilder()
                .StopWhen(s => s.IterationsReached(5).Or(n => n.TimeoutElapsed(10).And().FitnessLimitExceeded(1.0, 2.0)));

            Action build = () => builder.Build();

            build.Should().ThrowExactly<InvalidOperationException>();
        }

        [Fact]
        public void GivenAWrongLimitInANestedAndDefinition_WhenBuild_ThenThrowsInvalidOperation()
        {
            var builder = new PeaSettingsBuilder()
                .StopWhen(s => s.IterationsReached(5).And(n => n.FitnessLimitExceeded(1.0, 2.0)));

            Action build = () => builder.Build();

            build.Should().ThrowExactly<InvalidOperationException>();
        }

        [Fact]
        public void GivenCriteriaWithoutALimit_WhenBuild_ThenAnyFitnessLengthIsAccepted()
        {
            var builder = new PeaSettingsBuilder()
                .WithFitness(f => f.Maximize(0).ThenMinimize(1))
                .StopWhen(s => s.IterationsReached(5).Or().TimeoutElapsed(10));

            var settings = builder.Build();

            Describe(settings.StopCriteria).Should().Be("Or(Iterations(5), Timeout(10))");
        }

        [Fact]
        public void GivenTwoLimitsWithTheSecondWrong_WhenBuild_ThenThrowsInvalidOperation()
        {
            var builder = new PeaSettingsBuilder()
                .StopWhen(s => s.FitnessLimitExceeded(1.0).Or().FitnessLimitExceeded(1.0, 2.0));

            Action build = () => builder.Build();

            build.Should().ThrowExactly<InvalidOperationException>();
        }

        [Fact]
        public void GivenTwoLimitsWithTheFirstWrong_WhenBuild_ThenThrowsInvalidOperation()
        {
            var builder = new PeaSettingsBuilder()
                .StopWhen(s => s.FitnessLimitExceeded(1.0, 2.0).Or().FitnessLimitExceeded(1.0));

            Action build = () => builder.Build();

            build.Should().ThrowExactly<InvalidOperationException>();
        }

        private static PeaSettings BuildWithFitness(Func<FitnessBuilder, FitnessDefinition> configure)
        {
            var builder = new PeaSettingsBuilder().WithFitness(configure);
            return builder.Build();
        }

        private static FitnessDescription Levels(params ObjectiveDescription[] levels) => new FitnessDescription(levels);

        private static ObjectiveDescription Objective(int index, Goal goal) => new ObjectiveDescription(index, goal, null);
    }
}
