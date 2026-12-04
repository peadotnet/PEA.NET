using System;
using FluentAssertions;
using Pea.Configuration;
using Pea.Configuration.Implementation;
using Pea.Fitness;
using Xunit;

namespace Pea.Tests.Configuration
{
    public class ParetoMembersTests
    {
        [Fact]
        public void GivenMinimizeAndMaximize_WhenWithFitness_ThenEachObjectiveIsAMember()
        {
            var settings = BuildWithFitness(f => f.Pareto(p => p.Minimize(0).AndMaximize(1)));

            settings.Fitness.Should().BeEquivalentTo(
                Pareto(Member(Objective(0, Goal.Minimize)), Member(Objective(1, Goal.Maximize))),
                options => options.WithStrictOrdering());
        }

        [Fact]
        public void GivenMaximizeAndMinimize_WhenWithFitness_ThenEachObjectiveIsAMember()
        {
            var settings = BuildWithFitness(f => f.Pareto(p => p.Maximize(0).AndMinimize(1)));

            settings.Fitness.Should().BeEquivalentTo(
                Pareto(Member(Objective(0, Goal.Maximize)), Member(Objective(1, Goal.Minimize))),
                options => options.WithStrictOrdering());
        }

        [Fact]
        public void GivenThenMinimizeInsideAMember_WhenWithFitness_ThenTheMemberHasBothObjectivesInOrder()
        {
            var settings = BuildWithFitness(f => f.Pareto(p => p.Maximize(0).ThenMinimize(1).AndMaximize(2)));

            settings.Fitness.Should().BeEquivalentTo(
                Pareto(
                    Member(Objective(0, Goal.Maximize), Objective(1, Goal.Minimize)),
                    Member(Objective(2, Goal.Maximize))),
                options => options.WithStrictOrdering());
        }

        [Fact]
        public void GivenThenMaximizeInsideAMember_WhenWithFitness_ThenTheMemberHasBothObjectivesInOrder()
        {
            var settings = BuildWithFitness(f => f.Pareto(p => p.Minimize(0).ThenMaximize(1).AndMinimize(2)));

            settings.Fitness.Should().BeEquivalentTo(
                Pareto(
                    Member(Objective(0, Goal.Minimize), Objective(1, Goal.Maximize)),
                    Member(Objective(2, Goal.Minimize))),
                options => options.WithStrictOrdering());
        }

        [Fact]
        public void GivenThenAfterAnd_WhenWithFitness_ThenTheLastMemberIsRefined()
        {
            var settings = BuildWithFitness(f => f.Pareto(p => p.Minimize(0).AndMaximize(1).ThenMinimize(2)));

            settings.Fitness.Should().BeEquivalentTo(
                Pareto(
                    Member(Objective(0, Goal.Minimize)),
                    Member(Objective(1, Goal.Maximize), Objective(2, Goal.Minimize))),
                options => options.WithStrictOrdering());
        }

        [Fact]
        public void GivenThreeMembers_WhenWithFitness_ThenAllThreeAreKept()
        {
            var settings = BuildWithFitness(f => f.Pareto(p => p.Minimize(0).AndMinimize(1).AndMaximize(2)));

            settings.Fitness.Should().BeEquivalentTo(
                Pareto(
                    Member(Objective(0, Goal.Minimize)),
                    Member(Objective(1, Goal.Minimize)),
                    Member(Objective(2, Goal.Maximize))),
                options => options.WithStrictOrdering());
        }

        [Fact]
        public void GivenIndicesOutOfOrder_WhenWithFitness_ThenTheMembersKeepTheCallOrder()
        {
            var settings = BuildWithFitness(f => f.Pareto(p => p.Minimize(2).AndMaximize(0).ThenMinimize(1)));

            settings.Fitness.Should().BeEquivalentTo(
                Pareto(
                    Member(Objective(2, Goal.Minimize)),
                    Member(Objective(0, Goal.Maximize), Objective(1, Goal.Minimize))),
                options => options.WithStrictOrdering());
        }

        [Fact]
        public void GivenNegativeIndex_WhenMinimize_ThenThrowsArgumentOutOfRange()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Pareto(p => p.Minimize(-1).AndMinimize(1)));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("index");
        }

        [Fact]
        public void GivenNegativeIndex_WhenMaximize_ThenThrowsArgumentOutOfRange()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Pareto(p => p.Maximize(-1).AndMinimize(1)));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("index");
        }

        [Fact]
        public void GivenNegativeIndex_WhenThenMinimize_ThenThrowsArgumentOutOfRange()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Pareto(p => p.Minimize(0).ThenMinimize(-1).AndMinimize(1)));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("index");
        }

        [Fact]
        public void GivenNegativeIndex_WhenThenMaximize_ThenThrowsArgumentOutOfRange()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Pareto(p => p.Minimize(0).ThenMaximize(-1).AndMinimize(1)));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("index");
        }

        [Fact]
        public void GivenNegativeIndex_WhenAndMinimize_ThenThrowsArgumentOutOfRange()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Pareto(p => p.Minimize(0).AndMinimize(-1)));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("index");
        }

        [Fact]
        public void GivenNegativeIndex_WhenAndMaximize_ThenThrowsArgumentOutOfRange()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Pareto(p => p.Minimize(0).AndMaximize(-1)));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("index");
        }

        [Fact]
        public void GivenMinimizeWithPrecision_WhenWithFitness_ThenOnlyTheFirstMemberKeepsThePrecision()
        {
            var settings = BuildWithFitness(f => f.Pareto(p => p.Minimize(0, 0.5).AndMaximize(1)));

            settings.Fitness.Should().BeEquivalentTo(
                Pareto(Member(Objective(0, Goal.Minimize, 0.5)), Member(Objective(1, Goal.Maximize))),
                options => options.WithStrictOrdering());
        }

        [Fact]
        public void GivenMaximizeWithPrecision_WhenWithFitness_ThenOnlyTheFirstMemberKeepsThePrecision()
        {
            var settings = BuildWithFitness(f => f.Pareto(p => p.Maximize(0, 0.5).AndMinimize(1)));

            settings.Fitness.Should().BeEquivalentTo(
                Pareto(Member(Objective(0, Goal.Maximize, 0.5)), Member(Objective(1, Goal.Minimize))),
                options => options.WithStrictOrdering());
        }

        [Fact]
        public void GivenThenMinimizeWithPrecision_WhenWithFitness_ThenOnlyTheAddedObjectiveKeepsThePrecision()
        {
            var settings = BuildWithFitness(f => f.Pareto(p => p.Maximize(0).ThenMinimize(1, 0.5).AndMaximize(2)));

            settings.Fitness.Should().BeEquivalentTo(
                Pareto(
                    Member(Objective(0, Goal.Maximize), Objective(1, Goal.Minimize, 0.5)),
                    Member(Objective(2, Goal.Maximize))),
                options => options.WithStrictOrdering());
        }

        [Fact]
        public void GivenThenMaximizeWithPrecision_WhenWithFitness_ThenOnlyTheAddedObjectiveKeepsThePrecision()
        {
            var settings = BuildWithFitness(f => f.Pareto(p => p.Minimize(0).ThenMaximize(1, 0.5).AndMinimize(2)));

            settings.Fitness.Should().BeEquivalentTo(
                Pareto(
                    Member(Objective(0, Goal.Minimize), Objective(1, Goal.Maximize, 0.5)),
                    Member(Objective(2, Goal.Minimize))),
                options => options.WithStrictOrdering());
        }

        [Fact]
        public void GivenAndMinimizeWithPrecision_WhenWithFitness_ThenOnlyTheAddedMemberKeepsThePrecision()
        {
            var settings = BuildWithFitness(f => f.Pareto(p => p.Maximize(0).AndMinimize(1, 0.5)));

            settings.Fitness.Should().BeEquivalentTo(
                Pareto(Member(Objective(0, Goal.Maximize)), Member(Objective(1, Goal.Minimize, 0.5))),
                options => options.WithStrictOrdering());
        }

        [Fact]
        public void GivenAndMaximizeWithPrecision_WhenWithFitness_ThenOnlyTheAddedMemberKeepsThePrecision()
        {
            var settings = BuildWithFitness(f => f.Pareto(p => p.Minimize(0).AndMaximize(1, 0.5)));

            settings.Fitness.Should().BeEquivalentTo(
                Pareto(Member(Objective(0, Goal.Minimize)), Member(Objective(1, Goal.Maximize, 0.5))),
                options => options.WithStrictOrdering());
        }

        [Theory]
        [InlineData(0.0)]
        [InlineData(-0.5)]
        [InlineData(double.NaN)]
        [InlineData(double.PositiveInfinity)]
        [InlineData(double.NegativeInfinity)]
        public void GivenInvalidPrecision_WhenMinimize_ThenThrowsArgumentOutOfRange(double precision)
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Pareto(p => p.Minimize(0, precision).AndMinimize(1)));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("precision");
        }

        [Theory]
        [InlineData(0.0)]
        [InlineData(-0.5)]
        [InlineData(double.NaN)]
        [InlineData(double.PositiveInfinity)]
        [InlineData(double.NegativeInfinity)]
        public void GivenInvalidPrecision_WhenMaximize_ThenThrowsArgumentOutOfRange(double precision)
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Pareto(p => p.Maximize(0, precision).AndMinimize(1)));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("precision");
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

            Action withFitness = () => builder.WithFitness(f => f.Pareto(p => p.Minimize(0).ThenMinimize(1, precision).AndMinimize(2)));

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

            Action withFitness = () => builder.WithFitness(f => f.Pareto(p => p.Minimize(0).ThenMaximize(1, precision).AndMinimize(2)));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("precision");
        }

        [Theory]
        [InlineData(0.0)]
        [InlineData(-0.5)]
        [InlineData(double.NaN)]
        [InlineData(double.PositiveInfinity)]
        [InlineData(double.NegativeInfinity)]
        public void GivenInvalidPrecision_WhenAndMinimize_ThenThrowsArgumentOutOfRange(double precision)
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Pareto(p => p.Minimize(0).AndMinimize(1, precision)));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("precision");
        }

        [Theory]
        [InlineData(0.0)]
        [InlineData(-0.5)]
        [InlineData(double.NaN)]
        [InlineData(double.PositiveInfinity)]
        [InlineData(double.NegativeInfinity)]
        public void GivenInvalidPrecision_WhenAndMaximize_ThenThrowsArgumentOutOfRange(double precision)
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Pareto(p => p.Minimize(0).AndMaximize(1, precision)));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("precision");
        }

        [Fact]
        public void GivenNegativeIndex_WhenMinimizeWithPrecision_ThenThrowsArgumentOutOfRange()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Pareto(p => p.Minimize(-1, 0.5).AndMinimize(1)));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("index");
        }

        [Fact]
        public void GivenNegativeIndex_WhenMaximizeWithPrecision_ThenThrowsArgumentOutOfRange()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Pareto(p => p.Maximize(-1, 0.5).AndMinimize(1)));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("index");
        }

        [Fact]
        public void GivenNegativeIndex_WhenThenMinimizeWithPrecision_ThenThrowsArgumentOutOfRange()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Pareto(p => p.Minimize(0).ThenMinimize(-1, 0.5).AndMinimize(1)));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("index");
        }

        [Fact]
        public void GivenNegativeIndex_WhenThenMaximizeWithPrecision_ThenThrowsArgumentOutOfRange()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Pareto(p => p.Minimize(0).ThenMaximize(-1, 0.5).AndMinimize(1)));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("index");
        }

        [Fact]
        public void GivenNegativeIndex_WhenAndMinimizeWithPrecision_ThenThrowsArgumentOutOfRange()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Pareto(p => p.Minimize(0).AndMinimize(-1, 0.5)));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("index");
        }

        [Fact]
        public void GivenNegativeIndex_WhenAndMaximizeWithPrecision_ThenThrowsArgumentOutOfRange()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Pareto(p => p.Minimize(0).AndMaximize(-1, 0.5)));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("index");
        }

        [Fact]
        public void GivenACommonGroup_WhenTwoBranchesRefineItsLastMember_ThenEachBranchKeepsOnlyItsOwnObjective()
        {
            var prefix = CaptureGroup(p => p.Minimize(0).AndMaximize(1));

            var minimizing = BuildWithFitness(f => f.Pareto(_ => prefix.ThenMinimize(2)));
            var maximizing = BuildWithFitness(f => f.Pareto(_ => prefix.ThenMaximize(2)));

            minimizing.Fitness.Should().BeEquivalentTo(
                Pareto(
                    Member(Objective(0, Goal.Minimize)),
                    Member(Objective(1, Goal.Maximize), Objective(2, Goal.Minimize))),
                options => options.WithStrictOrdering());
            maximizing.Fitness.Should().BeEquivalentTo(
                Pareto(
                    Member(Objective(0, Goal.Minimize)),
                    Member(Objective(1, Goal.Maximize), Objective(2, Goal.Maximize))),
                options => options.WithStrictOrdering());
        }

        [Fact]
        public void GivenACommonGroup_WhenTwoBranchesAddAMember_ThenEachBranchKeepsOnlyItsOwnMember()
        {
            var prefix = CaptureGroup(p => p.Minimize(0).AndMaximize(1));

            var minimizing = BuildWithFitness(f => f.Pareto(_ => prefix.AndMinimize(2)));
            var maximizing = BuildWithFitness(f => f.Pareto(_ => prefix.AndMaximize(2)));

            minimizing.Fitness.Should().BeEquivalentTo(
                Pareto(Member(Objective(0, Goal.Minimize)), Member(Objective(1, Goal.Maximize)), Member(Objective(2, Goal.Minimize))),
                options => options.WithStrictOrdering());
            maximizing.Fitness.Should().BeEquivalentTo(
                Pareto(Member(Objective(0, Goal.Minimize)), Member(Objective(1, Goal.Maximize)), Member(Objective(2, Goal.Maximize))),
                options => options.WithStrictOrdering());
        }

        private static ParetoMembers CaptureGroup(Func<ParetoBuilder, ParetoMembers> configure)
        {
            ParetoMembers? group = null;
            new PeaSettingsBuilder().WithFitness(f => f.Pareto(p => group = configure(p)));
            return group!;
        }

        private static PeaSettings BuildWithFitness(Func<FitnessBuilder, FitnessDefinition> configure)
        {
            var builder = new PeaSettingsBuilder().WithFitness(configure);
            builder.StopWhen().IterationsReached(1);
            return builder.Build();
        }

        private static FitnessDescription Pareto(params ParetoMemberDescription[] members) =>
            new FitnessDescription(Array.Empty<ObjectiveDescription>(), members);

        private static ParetoMemberDescription Member(params ObjectiveDescription[] objectives) => new ParetoMemberDescription(objectives);

        private static ObjectiveDescription Objective(int index, Goal goal, double? precision = null) => new ObjectiveDescription(index, goal, precision);
    }
}
