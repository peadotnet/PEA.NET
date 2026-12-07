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

        private static PeaSettings BuildWithFitness(Func<FitnessBuilder, FitnessDefinition> configure)
        {
            var builder = new PeaSettingsBuilder().WithFitness(configure);
            return builder.Build();
        }

        private static FitnessDescription Levels(params ObjectiveDescription[] levels) => new FitnessDescription(levels);

        private static ObjectiveDescription Objective(int index, Goal goal) => new ObjectiveDescription(index, goal, null);
    }
}
