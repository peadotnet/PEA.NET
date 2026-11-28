using FluentAssertions;
using Pea.Configuration;
using Pea.Configuration.Implementation;
using Pea.Configuration.Scenarios;
using Pea.Engine;
using Pea.Fitness;
using Pea.Rnd;
using Xunit;

namespace Pea.Tests.EngineTests
{
    public class IslandEngineFactoryTests
    {
        private const string SubProblemKey = "A";
        private const int Seed = 20251127;

        [Fact]
        public void GivenGlobalFitnessDescription_WhenCreate_ThenTheAlgorithmComparesByIt()
        {
            var settings = SettingsWithFitnessLength(1);
            settings.Fitness = new FitnessDescription(new[] { new ObjectiveDescription(0, Goal.Minimize, null) });

            var engine = IslandEngineFactory.Create(SubProblemKey, settings, Seed);

            engine.Algorithm.FitnessComparer.Compare(new[] { 1.0 }, new[] { 2.0 }).Should().Be(-1);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public void GivenNoFitnessDescription_WhenCreate_ThenTheAlgorithmMaximizesTheFirstValueOnly(int fitnessLength)
        {
            var settings = SettingsWithFitnessLength(fitnessLength);

            var engine = IslandEngineFactory.Create(SubProblemKey, settings, Seed);

            engine.Algorithm.FitnessComparer.IsMultiObjective.Should().BeFalse();
            engine.Algorithm.FitnessComparer.Compare(new[] { 1.0, 9.0 }, new[] { 2.0, 0.0 }).Should().Be(1);
        }

        private static PeaSettings SettingsWithFitnessLength(int fitnessLength)
        {
            var builder = new PeaSettingsBuilder();
            builder.WithRandom<FastRandom>().WithSeed(Seed);
            builder.AddSubProblem(SubProblemKey, new TravelingSalesman(10))
                .SetParameter(Algorithm.ParameterNames.FitnessLength, fitnessLength);
            builder.StopWhen().IterationsReached(1);
            return builder.Build();
        }
    }
}
