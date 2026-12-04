using FluentAssertions;
using Pea.Configuration;
using Pea.Configuration.Implementation;
using Pea.Fitness;
using Xunit;

namespace Pea.Tests.Configuration
{
    public class FitnessBuilderTests
    {
        [Fact]
        public void GivenMinimize_WhenWithFitness_ThenTheFitnessIsOneMinimizedObjective()
        {
            var settings = BuildWithFitness(f => f.Minimize(0));

            settings.Fitness.Should().BeEquivalentTo(SingleObjective(0, Goal.Minimize));
        }

        [Fact]
        public void GivenMaximize_WhenWithFitness_ThenTheFitnessIsOneMaximizedObjective()
        {
            var settings = BuildWithFitness(f => f.Maximize(0));

            settings.Fitness.Should().BeEquivalentTo(SingleObjective(0, Goal.Maximize));
        }

        [Fact]
        public void GivenSatisfyConstraints_WhenWithFitness_ThenTheFitnessIsOneMinimizedObjective()
        {
            var settings = BuildWithFitness(f => f.SatisfyConstraints(0));

            settings.Fitness.Should().BeEquivalentTo(SingleObjective(0, Goal.Minimize));
        }

        [Fact]
        public void GivenNegativeIndex_WhenMinimize_ThenThrowsArgumentOutOfRange()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Minimize(-1));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("index");
        }

        [Fact]
        public void GivenNegativeIndex_WhenMaximize_ThenThrowsArgumentOutOfRange()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Maximize(-1));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("index");
        }

        [Fact]
        public void GivenNegativeIndex_WhenSatisfyConstraints_ThenThrowsArgumentOutOfRange()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.SatisfyConstraints(-1));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("index");
        }

        [Fact]
        public void GivenMinimizeWithPrecision_WhenWithFitness_ThenTheObjectiveKeepsThePrecision()
        {
            var settings = BuildWithFitness(f => f.Minimize(0, 0.5));

            settings.Fitness.Should().BeEquivalentTo(SingleObjective(0, Goal.Minimize, 0.5));
        }

        [Fact]
        public void GivenMaximizeWithPrecision_WhenWithFitness_ThenTheObjectiveKeepsThePrecision()
        {
            var settings = BuildWithFitness(f => f.Maximize(0, 0.5));

            settings.Fitness.Should().BeEquivalentTo(SingleObjective(0, Goal.Maximize, 0.5));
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

            Action withFitness = () => builder.WithFitness(f => f.Minimize(0, precision));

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

            Action withFitness = () => builder.WithFitness(f => f.Maximize(0, precision));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("precision");
        }

        [Fact]
        public void GivenNegativeIndex_WhenMinimizeWithPrecision_ThenThrowsArgumentOutOfRange()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Minimize(-1, 0.5));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("index");
        }

        [Fact]
        public void GivenNegativeIndex_WhenMaximizeWithPrecision_ThenThrowsArgumentOutOfRange()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Maximize(-1, 0.5));

            withFitness.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("index");
        }

        [Fact]
        public void GivenPareto_WhenWithFitness_ThenTheFitnessHasNoLevelsAndOneMemberPerObjective()
        {
            var settings = BuildWithFitness(f => f.Pareto(p => p.Minimize(0).AndMaximize(1)));

            settings.Fitness.Should().BeEquivalentTo(
                new FitnessDescription(
                    Array.Empty<ObjectiveDescription>(),
                    new[]
                    {
                        new ParetoMemberDescription(new[] { new ObjectiveDescription(0, Goal.Minimize, null) }),
                        new ParetoMemberDescription(new[] { new ObjectiveDescription(1, Goal.Maximize, null) }),
                    }),
                options => options.WithStrictOrdering());
        }

        [Fact]
        public void GivenParetoWithOneMember_WhenWithFitness_ThenTheMemberObjectivesBecomeTheLevels()
        {
            var settings = BuildWithFitness(f => f.Pareto(p => p.Minimize(0).ThenMaximize(1)));

            settings.Fitness.Should().BeEquivalentTo(
                new FitnessDescription(new[]
                {
                    new ObjectiveDescription(0, Goal.Minimize, null),
                    new ObjectiveDescription(1, Goal.Maximize, null),
                }),
                options => options.WithStrictOrdering());
        }

        [Fact]
        public void GivenNullConfigure_WhenPareto_ThenThrowsArgumentNull()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Pareto(null!));

            withFitness.Should().Throw<ArgumentNullException>().WithParameterName("configure");
        }

        [Fact]
        public void GivenConfigureReturningNull_WhenPareto_ThenThrowsArgument()
        {
            var builder = new PeaSettingsBuilder();

            Action withFitness = () => builder.WithFitness(f => f.Pareto(p => null!));

            withFitness.Should().ThrowExactly<ArgumentException>().WithParameterName("configure");
        }

        private static PeaSettings BuildWithFitness(Func<FitnessBuilder, FitnessDefinition> configure)
        {
            var builder = new PeaSettingsBuilder().WithFitness(configure);
            builder.StopWhen().IterationsReached(1);
            return builder.Build();
        }

        private static FitnessDescription SingleObjective(int index, Goal goal, double? precision = null) =>
            new FitnessDescription(new[] { new ObjectiveDescription(index, goal, precision) });
    }
}
