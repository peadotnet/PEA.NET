using System;
using FluentAssertions;
using Pea.Configuration.Implementation;
using Pea.Fitness;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.Configuration
{
    public class ObjectiveDescriptionTests
    {
        [Fact]
        public void GivenValues_WhenConstructed_ThenPropertiesReturnThem()
        {
            var objective = new ObjectiveDescription(2, Goal.Minimize, 0.001);

            objective.Index.Should().Be(2);
            objective.Goal.Should().Be(Goal.Minimize);
            objective.Precision.Should().Be(0.001);
        }

        [Fact]
        public void GivenNoPrecision_WhenConstructed_ThenPrecisionIsNull()
        {
            var objective = new ObjectiveDescription(0, Goal.Maximize, null);

            objective.Precision.Should().BeNull();
        }

#if DEBUG
        [Fact]
        public void GivenNegativeIndex_WhenConstructed_ThenDebugAssertFails()
        {
            Action create = () => new ObjectiveDescription(-1, Goal.Maximize, null);

            create.Should().Throw<DebugAssertException>();
        }

        [Theory]
        [InlineData(0.0)]
        [InlineData(-0.5)]
        [InlineData(double.NaN)]
        [InlineData(double.PositiveInfinity)]
        public void GivenInvalidPrecision_WhenConstructed_ThenDebugAssertFails(double precision)
        {
            Action create = () => new ObjectiveDescription(0, Goal.Maximize, precision);

            create.Should().Throw<DebugAssertException>();
        }
#endif
    }
}
