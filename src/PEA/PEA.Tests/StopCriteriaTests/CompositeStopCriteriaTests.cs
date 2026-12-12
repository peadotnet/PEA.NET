using System;
using FluentAssertions;
using Pea.Archive.Implementation;
using Pea.StopCriteria;
using Pea.StopCriteria.Implementation;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.StopCriteriaTests
{
    public class CompositeStopCriteriaTests
    {
        [Theory]
        [InlineData(typeof(AndStopCriteria))]
        [InlineData(typeof(OrStopCriteria))]
        public void GivenCompositeCriteria_WhenDeciding_ThenBothChildrenJudgeTheSameArchive(Type compositeType)
        {
            var comparer = TestComparers.AllMaximized(1);
            var archive = new UnboundedArchive(comparer);
            var first = new RecordingStopCriteria(new StopDecision(false));
            var second = new RecordingStopCriteria(new StopDecision(false));
            var composite = (IStopCriteria)Activator.CreateInstance(compositeType, first, second)!;

            composite.MakeDecision(TestPopulations.Of(), archive, comparer);

            first.SeenArchive.Should().BeSameAs(archive);
            second.SeenArchive.Should().BeSameAs(archive);
        }
    }
}
