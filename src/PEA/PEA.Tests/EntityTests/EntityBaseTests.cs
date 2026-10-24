using FluentAssertions;
using Pea.Fitness.Implementation.MultiObjective;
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
        public void GivenTournamentHistory_WhenFitnessIsSet_ThenTheHistoryIsCleared()
        {
            var entity = TestEntities.WithFitness(1.0);
            entity.TournamentWinner = 3;
            entity.TournamentLoser = 2;

            entity.SetFitness(new MultiObjectiveFitness(new[] { 1.0 }));

            entity.TournamentWinner.Should().Be(0);
            entity.TournamentLoser.Should().Be(0);
        }

        [Theory]
        [InlineData(double.PositiveInfinity)]
        [InlineData(double.NegativeInfinity)]
        public void GivenInfiniteFitnessValue_WhenFitnessIsSet_ThenEntityIsLethal(double value)
        {
            var entity = new PlainEntity();

            entity.SetFitness(new MultiObjectiveFitness(new[] { 1.0, value }));

            entity.IsLethal.Should().BeTrue();
        }

        [Fact]
        public void GivenLethalEntity_WhenFiniteFitnessIsSet_ThenItIsNoLongerLethal()
        {
            var entity = TestEntities.WithFitness(double.NegativeInfinity);

            entity.SetFitness(new MultiObjectiveFitness(new[] { 1.0 }));

            entity.IsLethal.Should().BeFalse();
        }

        [Fact]
        public void GivenLethalEntityWithTournamentHistory_WhenCloned_ThenTheCloneHasNoHistoryAndIsNotLethal()
        {
            var entity = TestEntities.WithFitness(double.NegativeInfinity);
            entity.TournamentWinner = 3;
            entity.TournamentLoser = 2;

            var clone = entity.Clone(false);

            clone.TournamentWinner.Should().Be(0);
            clone.TournamentLoser.Should().Be(0);
            clone.IsLethal.Should().BeFalse();
        }
    }
}
