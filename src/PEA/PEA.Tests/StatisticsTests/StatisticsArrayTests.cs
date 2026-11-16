using System;
using FluentAssertions;
using Pea.Tests.TestInfrastructure;
using Pea.Util.Statistics;
using Xunit;

namespace Pea.Tests.StatisticsTests
{
    public class StatisticsArrayTests
    {
        private const int WarmUpRounds = 1000;
        private const int MeasuredRounds = 100;

        [Fact]
        public void GivenValues_WhenAdded_ThenEachVariableTakesItsOwnElement()
        {
            var statistics = new StatisticsArray(2);

            statistics.Add(new[] { 1.0, 10.0 });
            statistics.Add(new[] { 3.0, 30.0 });

            statistics[0].Mean.Should().Be(2.0);
            statistics[1].Mean.Should().Be(20.0);
            statistics[1].Count.Should().Be(2);
        }

        [Fact]
        public void GivenAddedValues_WhenOneIsRemoved_ThenTheStatisticsGoBack()
        {
            var statistics = new StatisticsArray(2);
            statistics.Add(new[] { 1.0, 10.0 });
            statistics.Add(new[] { 3.0, 30.0 });

            statistics.Remove(new[] { 3.0, 30.0 });

            statistics[0].Mean.Should().Be(1.0);
            statistics[1].Mean.Should().Be(10.0);
            statistics[1].Count.Should().Be(1);
        }

        [Fact]
        public void GivenNoValues_WhenAdded_ThenNothingChanges()
        {
            var statistics = new StatisticsArray(2);

            statistics.Add(Array.Empty<double>());

            statistics[0].Count.Should().Be(0);
            statistics[1].Count.Should().Be(0);
        }

        [Fact]
        public void GivenNoValues_WhenRemoved_ThenNothingChanges()
        {
            var statistics = new StatisticsArray(2);
            statistics.Add(new[] { 1.0, 10.0 });

            statistics.Remove(Array.Empty<double>());

            statistics[0].Mean.Should().Be(1.0);
            statistics[1].Mean.Should().Be(10.0);
            statistics[1].Count.Should().Be(1);
        }

        [Fact]
        public void GivenZeroInTheFirstElement_WhenValuesAreAdded_ThenEveryVariableTakesItsElement()
        {
            var statistics = new StatisticsArray(2);

            statistics.Add(new[] { 0.0, 10.0 });
            statistics.Add(new[] { 0.0, 30.0 });

            statistics[0].Count.Should().Be(2);
            statistics[0].Mean.Should().Be(0.0);
            statistics[1].Count.Should().Be(2);
            statistics[1].Mean.Should().Be(20.0);
        }

        [Fact]
        public void GivenAddedValuesWithZero_WhenOneIsRemoved_ThenEveryVariableGoesBack()
        {
            var statistics = new StatisticsArray(2);
            statistics.Add(new[] { 0.0, 10.0 });
            statistics.Add(new[] { 0.0, 30.0 });

            statistics.Remove(new[] { 0.0, 30.0 });

            statistics[0].Count.Should().Be(1);
            statistics[1].Count.Should().Be(1);
            statistics[1].Mean.Should().Be(10.0);
        }

        [Fact]
        public void GivenSubnormalValue_WhenAdded_ThenItIsCounted()
        {
            var statistics = new StatisticsArray(2);

            statistics.Add(new[] { double.Epsilon, 5.0 });

            statistics[0].Count.Should().Be(1);
            statistics[1].Count.Should().Be(1);
        }

        [Fact]
        public void GivenStatistics_WhenValuesAreAddedAndRemovedRepeatedly_ThenNothingIsAllocated()
        {
            var statistics = new StatisticsArray(2);
            var first = new[] { 0.0, 10.0 };
            var second = new[] { 3.0, 30.0 };
            ChurnRepeatedly(statistics, first, second, WarmUpRounds);

            var before = GC.GetAllocatedBytesForCurrentThread();
            ChurnRepeatedly(statistics, first, second, MeasuredRounds);
            var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

            allocated.Should().Be(0);
        }

#if DEBUG
        [Theory]
        [InlineData(double.NaN)]
        [InlineData(double.PositiveInfinity)]
        [InlineData(double.NegativeInfinity)]
        public void GivenNonFiniteValue_WhenAdded_ThenDebugAssertFails(double value)
        {
            var statistics = new StatisticsArray(2);

            Action add = () => statistics.Add(new[] { 1.0, value });

            add.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenNonFiniteValue_WhenRemoved_ThenDebugAssertFails()
        {
            var statistics = new StatisticsArray(2);
            statistics.Add(new[] { 1.0, 10.0 });

            Action remove = () => statistics.Remove(new[] { 1.0, double.NaN });

            remove.Should().Throw<DebugAssertException>();
        }
#endif

        private static void ChurnRepeatedly(StatisticsArray statistics, double[] first, double[] second, int rounds)
        {
            for (int i = 0; i < rounds; i++)
            {
                statistics.Add(first);
                statistics.Add(second);
                statistics.Remove(second);
                statistics.Remove(first);
            }
        }
    }
}
