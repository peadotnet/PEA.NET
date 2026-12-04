using System;
using FluentAssertions;
using Pea.Configuration;
using Pea.Configuration.Implementation;
using Pea.Configuration.Scenarios;
using Pea.Engine;
using Pea.Fitness;
using Pea.Rnd;
using Pea.Tests.ChromosomeTests.SortedSubsetTests;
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
            var settings = Settings();
            settings.Fitness = new FitnessDescription(new[] { new ObjectiveDescription(0, Goal.Minimize, null) });

            var engine = IslandEngineFactory.Create(SubProblemKey, settings, Seed);

            engine.Algorithm.FitnessComparer.Compare(new[] { 1.0 }, new[] { 2.0 }).Should().Be(-1);
        }

        [Fact]
        public void GivenNoFitnessDescription_WhenCreate_ThenTheAlgorithmMaximizesOneValue()
        {
            var engine = IslandEngineFactory.Create(SubProblemKey, Settings(), Seed);

            var comparer = engine.Algorithm.FitnessComparer;
            comparer.IsMultiObjective.Should().BeFalse();
            comparer.FitnessLength.Should().Be(1);
            comparer.Compare(new[] { 1.0 }, new[] { 2.0 }).Should().Be(1);
        }

        [Fact]
        public void GivenSortedSubsetWithNeighborhoodConflictDetector_WhenCreate_ThenTheEngineIsCreated()
        {
            var builder = new PeaSettingsBuilder();
            builder.WithRandom<FastRandom>().WithSeed(Seed);
            builder.AddSubProblem(SubProblemKey, new VehicleScheduling(20))
                .AddConflictDetector<DifferentParityConflictDetector>();
            builder.StopWhen().IterationsReached(1);
            var settings = builder.Build();

            Action create = () => IslandEngineFactory.Create(SubProblemKey, settings, Seed);

            create.Should().NotThrow();
        }

        private static PeaSettings Settings()
        {
            var builder = new PeaSettingsBuilder();
            builder.WithRandom<FastRandom>().WithSeed(Seed);
            builder.AddSubProblem(SubProblemKey, new TravelingSalesman(10));
            builder.StopWhen().IterationsReached(1);
            return builder.Build();
        }
    }
}
