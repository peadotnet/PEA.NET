using FluentAssertions;
using Pea.Archive.Implementation;
using Pea.Restart.Implementation;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.RestartTests
{
    public class UnchangedMeanRestartStrategyTests
    {
        [Fact]
        public void GivenArchive_WhenChoosingTheSurvivors_ThenTheyAreTheArchiveMembersInOrder()
        {
            var first = TestEntities.WithFitness(1.0, 3.0);
            var second = TestEntities.WithFitness(3.0, 1.0);
            var archive = new UnboundedArchive(TestComparers.AllMaximized(2));
            archive.TryMerge(first);
            archive.TryMerge(second);

            var survivors = new UnchangedMeanRestartStrategy().GetRemainingEntities(TestPopulations.Of(), archive);

            survivors.Members().Should().Equal(first, second);
        }
    }
}
