using FluentAssertions;
using NSubstitute;
using Pea.Entity;
using Pea.Population.Selection;
using Pea.Rnd;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.PopulationTests
{
    public class TournamentSelectionTests
    {
        private static EntityBase SelectOneOfTwo(EntityBase incumbent, EntityBase challenger)
        {
            var random = Substitute.For<IRandom>();
            random.GetInt(0, 2).Returns(0, 1);
            var parameters = Substitute.For<IParameterSet>();
            parameters.GetValue(Pea.Population.ParameterNames.TournamentSize).Returns(2);
            var selection = new TournamentSelection(random, TestComparers.AllMaximized(1), parameters);

            return selection.Select(new EntityList(new[] { incumbent, challenger }), 1)[0];
        }

        [Fact]
        public void GivenBetterChallenger_WhenSelectingOne_ThenTheChallengerWinsAndTheIncumbentLoses()
        {
            var incumbent = TestEntities.WithFitness(1.0);
            var challenger = TestEntities.WithFitness(2.0);

            var selected = SelectOneOfTwo(incumbent, challenger);

            selected.Should().BeSameAs(challenger);
            challenger.TournamentWinner.Should().Be(1);
            challenger.TournamentLoser.Should().Be(0);
            incumbent.TournamentWinner.Should().Be(0);
            incumbent.TournamentLoser.Should().Be(1);
        }

        [Fact]
        public void GivenBetterIncumbent_WhenSelectingOne_ThenTheIncumbentWinsAndTheChallengerLoses()
        {
            var incumbent = TestEntities.WithFitness(2.0);
            var challenger = TestEntities.WithFitness(1.0);

            var selected = SelectOneOfTwo(incumbent, challenger);

            selected.Should().BeSameAs(incumbent);
            incumbent.TournamentWinner.Should().Be(1);
            incumbent.TournamentLoser.Should().Be(0);
            challenger.TournamentWinner.Should().Be(0);
            challenger.TournamentLoser.Should().Be(1);
        }

        [Fact]
        public void GivenEqualFitness_WhenSelectingOne_ThenTheIncumbentStays()
        {
            var incumbent = TestEntities.WithFitness(1.0);
            var challenger = TestEntities.WithFitness(1.0);

            var selected = SelectOneOfTwo(incumbent, challenger);

            selected.Should().BeSameAs(incumbent);
        }

        [Fact]
        public void GivenEqualFitness_WhenSelectingOne_ThenNeitherCounterChanges()
        {
            var incumbent = TestEntities.WithFitness(1.0);
            var challenger = TestEntities.WithFitness(1.0);

            SelectOneOfTwo(incumbent, challenger);

            incumbent.TournamentWinner.Should().Be(0);
            incumbent.TournamentLoser.Should().Be(0);
            challenger.TournamentWinner.Should().Be(0);
            challenger.TournamentLoser.Should().Be(0);
        }
    }
}
