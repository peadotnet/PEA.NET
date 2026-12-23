using FluentAssertions;
using Pea.Engine;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.EngineTests
{
    public class IslandEngineFitnessLengthTests
    {
        [Fact]
        public void GivenComparerOfThreeValues_WhenReadingTheFitnessLength_ThenItIsThree()
        {
            IEngine engine = new IslandEngine(null!, null!, new ParameterSet(), TestComparers.AllMaximized(3));

            var fitnessLength = engine.FitnessLength;

            fitnessLength.Should().Be(3);
        }
    }
}
