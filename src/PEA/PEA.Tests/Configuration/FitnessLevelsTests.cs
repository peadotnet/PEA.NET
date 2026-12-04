using System;
using FluentAssertions;
using Pea.Configuration;
using Pea.Configuration.Implementation;
using Pea.Fitness;
using Xunit;

namespace Pea.Tests.Configuration
{
    public class FitnessLevelsTests
    {
        [Fact]
        public void GivenThenMinimize_WhenWithFitness_ThenAMinimizedLevelFollowsTheFirst()
        {
            var settings = BuildWithFitness(f => f.Maximize(0).ThenMinimize(1));

            settings.Fitness.Should().BeEquivalentTo(
                Levels(Objective(0, Goal.Maximize), Objective(1, Goal.Minimize)),
                options => options.WithStrictOrdering());
        }

        [Fact]
        public void GivenThenMaximize_WhenWithFitness_ThenAMaximizedLevelFollowsTheFirst()
        {
            var settings = BuildWithFitness(f => f.Minimize(0).ThenMaximize(1));

            settings.Fitness.Should().BeEquivalentTo(
                Levels(Objective(0, Goal.Minimize), Objective(1, Goal.Maximize)),
                options => options.WithStrictOrdering());
        }

        [Fact]
        public void GivenThenSatisfyConstraints_WhenWithFitness_ThenAMinimizedLevelFollowsTheFirst()
        {
            var settings = BuildWithFitness(f => f.SatisfyConstraints(0).ThenSatisfyConstraints(1));

            settings.Fitness.Should().BeEquivalentTo(
                Levels(Objective(0, Goal.Minimize), Objective(1, Goal.Minimize)),
                options => options.WithStrictOrdering());
        }

        [Fact]
        public void GivenIndicesOutOfOrder_WhenWithFitness_ThenTheLevelsKeepTheCallOrder()
        {
            var settings = BuildWithFitness(f => f.Minimize(2).ThenMaximize(0).ThenMinimize(1));

            settings.Fitness.Should().BeEquivalentTo(
                Levels(Objective(2, Goal.Minimize), Objective(0, Goal.Maximize), Objective(1, Goal.Minimize)),
                options => options.WithStrictOrdering());
        }

        [Fact]
        public void GivenNegativeIndex_WhenThenMinimize_ThenThrowsArgumentOutOfRange()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Minimize(0).ThenMinimize(-1));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("index");
        }

        [Fact]
        public void GivenNegativeIndex_WhenThenMaximize_ThenThrowsArgumentOutOfRange()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Minimize(0).ThenMaximize(-1));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("index");
        }

        [Fact]
        public void GivenNegativeIndex_WhenThenSatisfyConstraints_ThenThrowsArgumentOutOfRange()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Minimize(0).ThenSatisfyConstraints(-1));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("index");
        }

        [Fact]
        public void GivenACommonPrefix_WhenTwoBranchesContinueIt_ThenEachBranchKeepsOnlyItsOwnLevels()
        {
            FitnessLevels? prefix = null;
            new PeaSettingsBuilder().WithFitness(f => prefix = f.Minimize(0));

            var maximizing = BuildWithFitness(_ => prefix!.ThenMaximize(1));
            var minimizing = BuildWithFitness(_ => prefix!.ThenMinimize(1));

            maximizing.Fitness.Should().BeEquivalentTo(
                Levels(Objective(0, Goal.Minimize), Objective(1, Goal.Maximize)),
                options => options.WithStrictOrdering());
            minimizing.Fitness.Should().BeEquivalentTo(
                Levels(Objective(0, Goal.Minimize), Objective(1, Goal.Minimize)),
                options => options.WithStrictOrdering());
        }

        [Fact]
        public void GivenThenMinimizeWithPrecision_WhenWithFitness_ThenOnlyThatLevelKeepsThePrecision()
        {
            var settings = BuildWithFitness(f => f.Maximize(0).ThenMinimize(1, 0.5));

            settings.Fitness.Should().BeEquivalentTo(
                Levels(Objective(0, Goal.Maximize), Objective(1, Goal.Minimize, 0.5)),
                options => options.WithStrictOrdering());
        }

        [Fact]
        public void GivenThenMaximizeWithPrecision_WhenWithFitness_ThenOnlyThatLevelKeepsThePrecision()
        {
            var settings = BuildWithFitness(f => f.Minimize(0).ThenMaximize(1, 0.5));

            settings.Fitness.Should().BeEquivalentTo(
                Levels(Objective(0, Goal.Minimize), Objective(1, Goal.Maximize, 0.5)),
                options => options.WithStrictOrdering());
        }

        [Theory]
        [InlineData(0.0)]
        [InlineData(-0.5)]
        [InlineData(double.NaN)]
        [InlineData(double.PositiveInfinity)]
        [InlineData(double.NegativeInfinity)]
        public void GivenInvalidPrecision_WhenThenMinimize_ThenThrowsArgumentOutOfRange(double precision)
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Minimize(0).ThenMinimize(1, precision));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("precision");
        }

        [Theory]
        [InlineData(0.0)]
        [InlineData(-0.5)]
        [InlineData(double.NaN)]
        [InlineData(double.PositiveInfinity)]
        [InlineData(double.NegativeInfinity)]
        public void GivenInvalidPrecision_WhenThenMaximize_ThenThrowsArgumentOutOfRange(double precision)
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Minimize(0).ThenMaximize(1, precision));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("precision");
        }

        [Fact]
        public void GivenNegativeIndex_WhenThenMinimizeWithPrecision_ThenThrowsArgumentOutOfRange()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Minimize(0).ThenMinimize(-1, 0.5));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("index");
        }

        [Fact]
        public void GivenNegativeIndex_WhenThenMaximizeWithPrecision_ThenThrowsArgumentOutOfRange()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Minimize(0).ThenMaximize(-1, 0.5));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("index");
        }

        [Fact]
        public void GivenThenParetoWithOneMemberWithPrecision_WhenWithFitness_ThenTheLevelKeepsThePrecision()
        {
            var settings = BuildWithFitness(f => f.Minimize(0).ThenPareto(p => p.Maximize(1, 0.5)));

            settings.Fitness.Should().BeEquivalentTo(
                Levels(Objective(0, Goal.Minimize), Objective(1, Goal.Maximize, 0.5)),
                options => options.WithStrictOrdering());
        }

        [Fact]
        public void GivenThenPareto_WhenWithFitness_ThenTheLevelsComeFirstAndTheParetoLast()
        {
            var settings = BuildWithFitness(f => f.SatisfyConstraints(0).ThenPareto(p => p.Minimize(1).ThenMinimize(2).AndMaximize(3)));

            settings.Fitness.Should().BeEquivalentTo(
                new FitnessDescription(
                    new[] { Objective(0, Goal.Minimize) },
                    new[]
                    {
                        new ParetoMemberDescription(new[] { Objective(1, Goal.Minimize), Objective(2, Goal.Minimize) }),
                        new ParetoMemberDescription(new[] { Objective(3, Goal.Maximize) }),
                    }),
                options => options.WithStrictOrdering());
        }

        [Fact]
        public void GivenThenParetoWithOneSingleObjectiveMember_WhenWithFitness_ThenItBecomesTheLastLevel()
        {
            var settings = BuildWithFitness(f => f.Minimize(0).ThenPareto(p => p.Maximize(1)));

            settings.Fitness.Should().BeEquivalentTo(
                Levels(Objective(0, Goal.Minimize), Objective(1, Goal.Maximize)),
                options => options.WithStrictOrdering());
        }

        [Fact]
        public void GivenThenParetoWithOneMultiObjectiveMember_WhenWithFitness_ThenItsObjectivesFollowTheLevels()
        {
            var settings = BuildWithFitness(f => f.SatisfyConstraints(0).ThenMinimize(1).ThenPareto(p => p.Minimize(2).ThenMaximize(3)));

            settings.Fitness.Should().BeEquivalentTo(
                Levels(Objective(0, Goal.Minimize), Objective(1, Goal.Minimize), Objective(2, Goal.Minimize), Objective(3, Goal.Maximize)),
                options => options.WithStrictOrdering());
        }

        [Fact]
        public void GivenNullConfigure_WhenThenPareto_ThenThrowsArgumentNull()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Minimize(0).ThenPareto(null!));

            withFitness.Should().Throw<ArgumentNullException>().WithParameterName("configure");
        }

        [Fact]
        public void GivenConfigureReturningNull_WhenThenPareto_ThenThrowsArgument()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Minimize(0).ThenPareto(p => null!));

            withFitness.Should().ThrowExactly<ArgumentException>().WithParameterName("configure");
        }

        private static PeaSettings BuildWithFitness(Func<FitnessBuilder, FitnessDefinition> configure)
        {
            var builder = new PeaSettingsBuilder().WithFitness(configure);
            builder.StopWhen().IterationsReached(1);
            return builder.Build();
        }

        private static FitnessDescription Levels(params ObjectiveDescription[] levels) => new FitnessDescription(levels);

        private static ObjectiveDescription Objective(int index, Goal goal, double? precision = null) => new ObjectiveDescription(index, goal, precision);
    }
}
