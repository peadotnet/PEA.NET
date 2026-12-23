using FluentAssertions;
using Pea.Algorithm;
using Pea.Engine;
using Xunit;

namespace Pea.Tests.EngineTests
{
    public class EngineApiSurfaceTests
    {
        [Fact]
        public void GivenTheEngineInterface_WhenInspected_ThenItOffersNoAlgorithm()
        {
            var algorithm = typeof(IEngine).GetProperty("Algorithm");

            algorithm.Should().BeNull();
        }

        [Fact]
        public void GivenTheIslandEngine_WhenInspected_ThenItIsNotPublic()
        {
            var isPublic = typeof(IslandEngine).IsPublic;

            isPublic.Should().BeFalse();
        }

        [Fact]
        public void GivenTheAlgorithmInterface_WhenInspected_ThenItOffersNoFitnessComparer()
        {
            var fitnessComparer = typeof(IAlgorithm).GetProperty("FitnessComparer");

            fitnessComparer.Should().BeNull();
        }
    }
}
