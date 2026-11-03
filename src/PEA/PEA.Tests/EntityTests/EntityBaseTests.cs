using FluentAssertions;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.EntityTests
{
    public class EntityBaseTests
    {
        [Fact]
        public void GivenNewEntity_WhenCreated_ThenItHasNoTournamentHistoryAndIsNotLethal()
        {
            var entity = new PlainEntity();

            entity.TournamentWinner.Should().Be(0);
            entity.TournamentLoser.Should().Be(0);
            entity.IsLethal.Should().BeFalse();
        }

        [Fact]
        public void GivenLethalEntityWithTournamentHistory_WhenCloned_ThenTheCloneHasNoHistoryAndIsNotLethal()
        {
            var entity = TestEntities.WithFitness(1.0);
            entity.IsLethal = true;
            entity.TournamentWinner = 3;
            entity.TournamentLoser = 2;

            var clone = entity.Clone(false);

            clone.TournamentWinner.Should().Be(0);
            clone.TournamentLoser.Should().Be(0);
            clone.IsLethal.Should().BeFalse();
        }
    }
}
