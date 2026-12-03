using System;
using FluentAssertions;
using Pea.Configuration.Implementation;
using Pea.Engine;
using Pea.Fitness;
using Pea.Fitness.Implementation;
using Xunit;

namespace Pea.Tests.EngineTests
{
    public class FitnessFactoryTests
    {
        private static readonly IFitnessFactory Factory = new FitnessFactory();

        [Theory]
        [InlineData(1.0, 2.0)]
        [InlineData(2.0, 1.0)]
        [InlineData(1.0, 1.0)]
        public void GivenOneMaximizedObjective_WhenCreateComparer_ThenComparesLikeAllMaximizedOfOne(double x, double y)
        {
            var description = new FitnessDescription(new[] { Maximize(0) });

            var comparer = Factory.CreateComparer(description);

            comparer.IsMultiObjective.Should().BeFalse();
            comparer.Compare(new[] { x }, new[] { y })
                .Should().Be(FitnessComparer.CreateAllMaximized(1).Compare(new[] { x }, new[] { y }));
        }

        [Theory]
        [InlineData(1.0, 1.0, 2.0, 2.0)]
        [InlineData(2.0, 2.0, 1.0, 1.0)]
        [InlineData(1.0, 2.0, 2.0, 1.0)]
        [InlineData(1.0, 1.0, 1.0, 2.0)]
        public void GivenTwoMaximizedParetoMembers_WhenCreateComparer_ThenComparesLikeAllMaximizedOfTwo(double x0, double x1, double y0, double y1)
        {
            var description = new FitnessDescription(
                Array.Empty<ObjectiveDescription>(),
                new[] { Member(Maximize(0)), Member(Maximize(1)) });

            var comparer = Factory.CreateComparer(description);

            comparer.IsMultiObjective.Should().BeTrue();
            comparer.Compare(new[] { x0, x1 }, new[] { y0, y1 })
                .Should().Be(FitnessComparer.CreateAllMaximized(2).Compare(new[] { x0, x1 }, new[] { y0, y1 }));
        }

        [Theory]
        [InlineData(0.0, 9.0, 1.0, 1.0, -1)]
        [InlineData(1.0, 1.0, 1.0, 2.0, -1)]
        [InlineData(1.0, 2.0, 1.0, 1.0, 1)]
        [InlineData(1.0, 1.0, 1.0, 1.0, 0)]
        public void GivenTwoMinimizedLevels_WhenCreateComparer_ThenTheFirstDecidesAndTheSecondBreaksTies(double x0, double x1, double y0, double y1, int expected)
        {
            var description = new FitnessDescription(new[] { Minimize(0), Minimize(1) });

            var comparer = Factory.CreateComparer(description);

            comparer.IsMultiObjective.Should().BeFalse();
            comparer.Compare(new[] { x0, x1 }, new[] { y0, y1 }).Should().Be(expected);
        }

        [Theory]
        [InlineData(1.01, 1.04, 0)]
        [InlineData(1.01, 1.11, 1)]
        public void GivenPrecision_WhenCreateComparer_ThenValuesWithinOneStepAreTied(double x, double y, int expected)
        {
            var description = new FitnessDescription(new[] { new ObjectiveDescription(0, Goal.Maximize, 0.1) });

            var comparer = Factory.CreateComparer(description);

            comparer.Compare(new[] { x }, new[] { y }).Should().Be(expected);
        }

        [Theory]
        [InlineData(1.0, 5.0, 0.0, 1.0, 3.0, 0.0, 1)]
        [InlineData(1.0, 5.0, 0.0, 2.0, 1.0, 0.0, -1)]
        [InlineData(1.0, 5.0, 0.0, 1.0, 5.0, 1.0, 1)]
        public void GivenParetoMemberWithTwoLevels_WhenCreateComparer_ThenTheMemberComparesLexicographically(
            double x0, double x1, double x2, double y0, double y1, double y2, int expected)
        {
            var description = new FitnessDescription(
                Array.Empty<ObjectiveDescription>(),
                new[] { Member(Minimize(0), Minimize(1)), Member(Maximize(2)) });

            var comparer = Factory.CreateComparer(description);

            comparer.Compare(new[] { x0, x1, x2 }, new[] { y0, y1, y2 }).Should().Be(expected);
        }

        [Theory]
        [InlineData(0.0, 1.0, 1.0, 1.0, 9.0, 9.0, -1)]
        [InlineData(2.0, 1.0, 1.0, 2.0, 9.0, 9.0, 1)]
        [InlineData(2.0, 1.0, 9.0, 2.0, 9.0, 1.0, 0)]
        public void GivenLevelsThenParetoMembers_WhenCreateComparer_ThenTheLevelsDecideFirstAndParetoLast(
            double x0, double x1, double x2, double y0, double y1, double y2, int expected)
        {
            var description = new FitnessDescription(
                new[] { Minimize(0) },
                new[] { Member(Maximize(1)), Member(Maximize(2)) });

            var comparer = Factory.CreateComparer(description);

            comparer.IsMultiObjective.Should().BeTrue();
            comparer.Compare(new[] { x0, x1, x2 }, new[] { y0, y1, y2 }).Should().Be(expected);
        }

        [Fact]
        public void GivenDescription_WhenCreateComparer_ThenTheFitnessLengthIsTheLargestIndexPlusOne()
        {
            var description = new FitnessDescription(
                new[] { Minimize(2) },
                new[] { Member(Maximize(0)), Member(Maximize(1)) });

            var comparer = Factory.CreateComparer(description);

            comparer.FitnessLength.Should().Be(3);
        }

        [Theory]
        [InlineData(1.0, 100.0, 5.0, 1.0, -100.0, 5.0, 0)]
        [InlineData(1.0, 0.0, 5.0, 1.0, 0.0, 6.0, 1)]
        [InlineData(0.0, 0.0, 5.0, 1.0, 0.0, 9.0, -1)]
        public void GivenGapBetweenIndices_WhenCreateComparer_ThenTheSkippedValueHasASlotButIsNotCompared(
            double x0, double x1, double x2, double y0, double y1, double y2, int expected)
        {
            var description = new FitnessDescription(new[] { Minimize(0), Maximize(2) });

            var comparer = Factory.CreateComparer(description);

            comparer.FitnessLength.Should().Be(3);
            comparer.Compare(new[] { x0, x1, x2 }, new[] { y0, y1, y2 }).Should().Be(expected);
        }

        private static ObjectiveDescription Maximize(int index) => new ObjectiveDescription(index, Goal.Maximize, null);

        private static ObjectiveDescription Minimize(int index) => new ObjectiveDescription(index, Goal.Minimize, null);

        private static ParetoMemberDescription Member(params ObjectiveDescription[] levels) => new ParetoMemberDescription(levels);
    }
}
