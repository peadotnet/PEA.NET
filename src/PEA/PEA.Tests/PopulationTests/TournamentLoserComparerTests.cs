using FluentAssertions;
using Pea.Population.Reduction;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.PopulationTests
{
    public class TournamentLoserComparerTests
    {
        [Fact]
        public void GivenFewerLosses_WhenCompared_ThenTheEntitySortsFirst()
        {
            var fewerLosses = new PlainEntity { TournamentLoser = 1 };
            var moreLosses = new PlainEntity { TournamentLoser = 3 };
            var comparer = new TournamentLoserComparer();

            comparer.Compare(fewerLosses, moreLosses).Should().BeNegative();
            comparer.Compare(moreLosses, fewerLosses).Should().BePositive();
        }

        [Fact]
        public void GivenEqualLosses_WhenCompared_ThenTheyAreEqual()
        {
            var first = new PlainEntity { TournamentLoser = 2, TournamentWinner = 5 };
            var second = new PlainEntity { TournamentLoser = 2 };

            new TournamentLoserComparer().Compare(first, second).Should().Be(0);
        }
    }
}
