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

        private static PeaSettings BuildWithFitness(Func<FitnessBuilder, FitnessDefinition> configure)
        {
            var builder = new PeaSettingsBuilder().WithFitness(configure);
            builder.StopWhen().IterationsReached(1);
            return builder.Build();
        }

        private static FitnessDescription SingleObjective(int index, Goal goal) =>
            new FitnessDescription(new[] { new ObjectiveDescription(index, goal, null) });
    }
}
