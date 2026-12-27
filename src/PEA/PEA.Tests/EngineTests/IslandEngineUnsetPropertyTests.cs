using System;
using FluentAssertions;
using Pea.Engine;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.EngineTests
{
    public class IslandEngineUnsetPropertyTests
    {
        [Theory]
        [InlineData(nameof(IslandEngine.Algorithm))]
        [InlineData(nameof(IslandEngine.Archive))]
        [InlineData(nameof(IslandEngine.ConflictDetectors))]
        [InlineData(nameof(IslandEngine.Reduction))]
        [InlineData(nameof(IslandEngine.StopCriteria))]
        public void GivenPropertyNotSet_WhenReadingIt_ThenTheExceptionNamesIt(string propertyName)
        {
            var engine = new IslandEngine(null!, null!, new ParameterSet(), TestComparers.AllMaximized(1));

            Action read = () => PropertyReading.Read(engine, propertyName);

            read.Should().Throw<InvalidOperationException>().WithMessage($"*{propertyName}*");
        }
    }
}
