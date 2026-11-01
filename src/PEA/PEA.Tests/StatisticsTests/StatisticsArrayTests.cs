using System;
using FluentAssertions;
using Pea.Util.Statistics;
using Xunit;

namespace Pea.Tests.StatisticsTests
{
    public class StatisticsArrayTests
    {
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
    }
}
