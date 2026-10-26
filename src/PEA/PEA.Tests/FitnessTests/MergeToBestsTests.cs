using System.Collections.Generic;
using FluentAssertions;
using Pea.Entity;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.FitnessTests
{
    public class MergeToBestsTests
    {
        [Fact]
        public void GivenNoBests_WhenMerging_ThenTheEntityIsAdded()
        {
            var bests = new List<EntityBase>();
            var entity = TestEntities.WithFitness(1.0);

            var merged = TestComparers.AllMaximized(1).MergeToBests(bests, entity);

            merged.Should().BeTrue();
            bests.Should().Equal(entity);
        }

        [Fact]
        public void GivenEquivalentBest_WhenMerging_ThenTheNewcomerIsRejected()
        {
            var best = TestEntities.WithFitness(1.0, 2.0);
            var bests = new List<EntityBase> { best };

            var merged = TestComparers.AllMaximized(2).MergeToBests(bests, TestEntities.WithFitness(1.0, 2.0));

            merged.Should().BeFalse();
            bests.Should().Equal(best);
        }

        [Fact]
        public void GivenBetterBest_WhenMerging_ThenTheEntityIsRejected()
        {
            var best = TestEntities.WithFitness(2.0);
            var bests = new List<EntityBase> { best };

            var merged = TestComparers.AllMaximized(1).MergeToBests(bests, TestEntities.WithFitness(1.0));

            merged.Should().BeFalse();
            bests.Should().Equal(best);
        }

        [Fact]
        public void GivenEntityDominatingEveryBest_WhenMerging_ThenItReplacesThem()
        {
            var bests = new List<EntityBase> { TestEntities.WithFitness(1.0, 3.0), TestEntities.WithFitness(3.0, 1.0) };
            var entity = TestEntities.WithFitness(4.0, 4.0);

            var merged = TestComparers.AllMaximized(2).MergeToBests(bests, entity);

            merged.Should().BeTrue();
            bests.Should().Equal(entity);
        }

        [Fact]
        public void GivenIncomparableBest_WhenMerging_ThenBothAreKept()
        {
            var best = TestEntities.WithFitness(1.0, 2.0);
            var entity = TestEntities.WithFitness(2.0, 1.0);
            var bests = new List<EntityBase> { best };

            var merged = TestComparers.AllMaximized(2).MergeToBests(bests, entity);

            merged.Should().BeTrue();
            bests.Should().Equal(best, entity);
        }
    }
}
