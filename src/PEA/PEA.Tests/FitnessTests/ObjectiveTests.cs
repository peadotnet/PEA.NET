using System;
using FluentAssertions;
using Pea.Fitness;
using Pea.Fitness.Implementation;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.FitnessTests
{
    public class ObjectiveTests
    {
        [Theory]
        [InlineData(1.0, 2.0, 1)]
        [InlineData(2.0, 1.0, -1)]
        [InlineData(1.0, 1.0, 0)]
        public void GivenMaximize_WhenCompare_ThenLargerValueIsBetter(double x, double y, int expected)
        {
            var objective = new Objective(0, Goal.Maximize);

            objective.Compare(new[] { x }, new[] { y }).Should().Be(expected);
        }

        [Theory]
        [InlineData(1.0, 2.0, -1)]
        [InlineData(2.0, 1.0, 1)]
        [InlineData(1.0, 1.0, 0)]
        public void GivenMinimize_WhenCompare_ThenSmallerValueIsBetter(double x, double y, int expected)
        {
            var objective = new Objective(0, Goal.Minimize);

            objective.Compare(new[] { x }, new[] { y }).Should().Be(expected);
        }

        [Fact]
        public void GivenNoGoal_WhenCompare_ThenMaximizes()
        {
            var objective = new Objective(0);

            objective.Compare(new[] { 1.0 }, new[] { 2.0 }).Should().Be(1);
        }

        [Fact]
        public void GivenIndex_WhenCompare_ThenOnlyThatElementIsRead()
        {
            var objective = new Objective(1, Goal.Maximize);

            objective.Compare(new[] { 100.0, 1.0 }, new[] { -100.0, 2.0 }).Should().Be(1);
        }

        [Theory]
        [InlineData(double.NegativeInfinity, double.NegativeInfinity, 0)]
        [InlineData(double.PositiveInfinity, double.PositiveInfinity, 0)]
        [InlineData(double.NegativeInfinity, 0.0, 1)]
        [InlineData(double.PositiveInfinity, 0.0, -1)]
        public void GivenInfiniteValues_WhenCompare_ThenComparesWithoutNaN(double x, double y, int expected)
        {
            var objective = new Objective(0, Goal.Maximize);

            objective.Compare(new[] { x }, new[] { y }).Should().Be(expected);
        }

        [Fact]
        public void GivenNoPrecision_WhenCompareNearlyEqualValues_ThenTheyDiffer()
        {
            var objective = new Objective(0, Goal.Maximize);

            objective.Compare(new[] { 0.1 + 0.2 }, new[] { 0.3 }).Should().Be(-1);
            objective.AreEquivalent(new[] { 0.1 + 0.2 }, new[] { 0.3 }).Should().BeFalse();
        }

        [Theory]
        [InlineData(0.6, 1.4, 1.0)]
        [InlineData(1.0004, 1.0001, 0.001)]
        [InlineData(0.29, 0.2949, 0.01)]
        public void GivenPrecision_WhenValuesRoundToTheSameMultiple_ThenTheyAreEqual(double x, double y, double precision)
        {
            var objective = new Objective(0, Goal.Maximize, precision);

            objective.Compare(new[] { x }, new[] { y }).Should().Be(0);
            objective.AreEquivalent(new[] { x }, new[] { y }).Should().BeTrue();
        }

        [Theory]
        [InlineData(0.4, 0.6, 1.0, 1)]
        [InlineData(-0.6, -0.4, 1.0, 1)]
        [InlineData(2.5, 0.5, 1.0, -1)]
        [InlineData(0.28, 0.29, 0.01, 1)]
        [InlineData(0.56, 0.57, 0.01, 1)]
        public void GivenPrecision_WhenValuesRoundToDifferentMultiples_ThenTheMultiplesAreCompared(double x, double y, double precision, int expected)
        {
            var objective = new Objective(0, Goal.Maximize, precision);

            objective.Compare(new[] { x }, new[] { y }).Should().Be(expected);
            objective.AreEquivalent(new[] { x }, new[] { y }).Should().BeFalse();
        }

        [Theory]
        [InlineData(0.5, 1.0, 1.0)]
        [InlineData(-0.5, 0.0, 1.0)]
        [InlineData(1.5, 2.0, 1.0)]
        [InlineData(0.25, 0.5, 0.5)]
        public void GivenPrecision_WhenValueIsHalfwayBetweenTwoMultiples_ThenItRoundsUp(double halfway, double upperMultiple, double precision)
        {
            var objective = new Objective(0, Goal.Maximize, precision);

            objective.Compare(new[] { halfway }, new[] { upperMultiple }).Should().Be(0);
            objective.AreEquivalent(new[] { halfway }, new[] { upperMultiple }).Should().BeTrue();
            objective.AreEquivalent(new[] { halfway - 0.01 }, new[] { upperMultiple }).Should().BeFalse();
        }

        [Fact]
        public void GivenPrecisionAndMinimize_WhenValuesFallIntoDifferentCells_ThenTheSmallerCellIsBetter()
        {
            var objective = new Objective(0, Goal.Minimize, 1.0);

            objective.Compare(new[] { 0.5 }, new[] { 1.5 }).Should().Be(-1);
        }

        [Fact]
        public void GivenIndex_WhenMaxIndex_ThenReturnsTheIndex()
        {
            new Objective(3).MaxIndex.Should().Be(3);
        }

#if DEBUG
        [Fact]
        public void GivenNegativeIndex_WhenConstructed_ThenDebugAssertFails()
        {
            Action create = () => new Objective(-1);

            create.Should().Throw<DebugAssertException>();
        }

        [Theory]
        [InlineData(0.0)]
        [InlineData(-0.5)]
        [InlineData(double.NaN)]
        [InlineData(double.PositiveInfinity)]
        public void GivenInvalidPrecision_WhenConstructed_ThenDebugAssertFails(double precision)
        {
            Action create = () => new Objective(0, Goal.Maximize, precision);

            create.Should().Throw<DebugAssertException>();
        }
#endif
    }
}
