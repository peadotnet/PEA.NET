using FluentAssertions;
using Pea.Archive;
using Pea.Archive.Implementation;
using Pea.Entity;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.ArchiveTests
{
    public class UnboundedArchiveTests
    {
        [Fact]
        public void GivenEmptyArchive_WhenMerging_ThenTheEntityIsAdded()
        {
            var archive = NewArchive(1);
            var entity = TestEntities.WithFitness(1.0);

            var merged = archive.TryMerge(entity);

            merged.Should().BeTrue();
            archive.Should().Equal(entity);
        }

        [Fact]
        public void GivenEquivalentMember_WhenMerging_ThenTheNewcomerIsRejected()
        {
            var member = TestEntities.WithFitness(1.0, 2.0);
            var archive = NewArchive(2, member);

            var merged = archive.TryMerge(TestEntities.WithFitness(1.0, 2.0));

            merged.Should().BeFalse();
            archive.Should().Equal(member);
        }

        [Fact]
        public void GivenMember_WhenMergingTheSameInstanceAgain_ThenItIsRejected()
        {
            var member = TestEntities.WithFitness(1.0, 2.0);
            var archive = NewArchive(2, member);

            var merged = archive.TryMerge(member);

            merged.Should().BeFalse();
            archive.Should().Equal(member);
        }

        [Fact]
        public void GivenBetterMember_WhenMerging_ThenTheEntityIsRejected()
        {
            var member = TestEntities.WithFitness(2.0);
            var archive = NewArchive(1, member);

            var merged = archive.TryMerge(TestEntities.WithFitness(1.0));

            merged.Should().BeFalse();
            archive.Should().Equal(member);
        }

        [Fact]
        public void GivenEntityDominatingEveryMember_WhenMerging_ThenItReplacesThem()
        {
            var archive = NewArchive(2, TestEntities.WithFitness(1.0, 3.0), TestEntities.WithFitness(3.0, 1.0));
            var entity = TestEntities.WithFitness(4.0, 4.0);

            var merged = archive.TryMerge(entity);

            merged.Should().BeTrue();
            archive.Should().Equal(entity);
        }

        [Fact]
        public void GivenIncomparableMember_WhenMerging_ThenBothAreKept()
        {
            var member = TestEntities.WithFitness(1.0, 2.0);
            var archive = NewArchive(2, member);
            var entity = TestEntities.WithFitness(2.0, 1.0);

            var merged = archive.TryMerge(entity);

            merged.Should().BeTrue();
            archive.Should().Equal(member, entity);
        }

        [Fact]
        public void GivenEntityDominatingOnlyTheMiddleMember_WhenMerging_ThenTheOthersKeepTheirOrderAndTheEntityComesLast()
        {
            var first = TestEntities.WithFitness(1.0, 3.0);
            var middle = TestEntities.WithFitness(2.0, 2.0);
            var last = TestEntities.WithFitness(3.0, 1.0);
            var archive = NewArchive(2, first, middle, last);
            var entity = TestEntities.WithFitness(2.5, 2.5);

            var merged = archive.TryMerge(entity);

            merged.Should().BeTrue();
            archive.Should().Equal(first, last, entity);
        }

        [Fact]
        public void GivenTwoMembers_WhenReadingByIndex_ThenCountAndIndexerFollowTheMergeOrder()
        {
            var first = TestEntities.WithFitness(1.0, 2.0);
            var second = TestEntities.WithFitness(2.0, 1.0);
            var archive = NewArchive(2, first, second);

            var count = archive.Count;
            var atZero = archive[0];
            var atOne = archive[1];

            count.Should().Be(2);
            atZero.Should().BeSameAs(first);
            atOne.Should().BeSameAs(second);
        }

        [Fact]
        public void GivenEmptyArchive_WhenTakingSnapshot_ThenItIsEmpty()
        {
            var archive = NewArchive(1);

            var snapshot = archive.Snapshot();

            snapshot.Should().NotBeNull().And.BeEmpty();
        }

        [Fact]
        public void GivenArchive_WhenTakingSnapshot_ThenItHoldsTheSameEntityInstances()
        {
            var first = TestEntities.WithFitness(1.0, 2.0);
            var second = TestEntities.WithFitness(2.0, 1.0);
            var archive = NewArchive(2, first, second);

            var snapshot = archive.Snapshot();

            snapshot.Should().HaveCount(2);
            snapshot[0].Should().BeSameAs(first);
            snapshot[1].Should().BeSameAs(second);
        }

        [Fact]
        public void GivenSnapshot_WhenMergingAfterwards_ThenTheSnapshotIsUnchanged()
        {
            var member = TestEntities.WithFitness(1.0, 2.0);
            var archive = NewArchive(2, member);
            var snapshot = archive.Snapshot();

            archive.TryMerge(TestEntities.WithFitness(3.0, 3.0));

            snapshot.Should().Equal(member);
        }

        private static IArchive NewArchive(int objectiveCount, params EntityBase[] members)
        {
            var archive = new UnboundedArchive(TestComparers.AllMaximized(objectiveCount));

            foreach (var member in members)
            {
                archive.TryMerge(member);
            }

            return archive;
        }
    }
}
