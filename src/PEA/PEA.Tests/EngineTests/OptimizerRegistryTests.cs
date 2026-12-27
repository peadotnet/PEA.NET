using System;
using FluentAssertions;
using Xunit;

namespace Pea.Tests.EngineTests
{
    public class OptimizerRegistryTests
    {
        [Fact]
        public void GivenCreatedOptimizer_WhenGetOptimizer_ThenItReturnsThatInstance()
        {
            var optimizer = Optimizer.Create();

            var found = Optimizer.GetOptimizer(optimizer.Id);

            found.Should().BeSameAs(optimizer);
        }

        [Fact]
        public void GivenUnknownId_WhenGetOptimizer_ThenItThrowsArgumentException()
        {
            Action get = () => Optimizer.GetOptimizer(Guid.NewGuid());

            get.Should().ThrowExactly<ArgumentException>();
        }
    }
}
