using System;
using FluentAssertions;
using Pea.Entity;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.EntityTests
{
    public class EntityListTests
    {
        private const int WarmUpRounds = 1000;
        private const int MeasuredRounds = 100;

        [Fact]
        public void GivenEntities_WhenAListIsCreatedFromThem_ThenItHoldsThemInOrder()
        {
            var a = new PlainEntity();
            var b = new PlainEntity();
            var c = new PlainEntity();

            var list = new EntityList(new EntityBase[] { a, b, c });

            list.Members().Should().Equal(a, b, c);
        }

        [Fact]
        public void GivenAList_WhenAnEntityIsAdded_ThenItComesLast()
        {
            var a = new PlainEntity();
            var b = new PlainEntity();
            var list = new EntityList(new EntityBase[] { a });

            list.Add(b);

            list.Members().Should().Equal(a, b);
        }

        [Fact]
        public void GivenAList_WhenAnEntityInTheMiddleIsRemoved_ThenTheLastOneTakesItsPlace()
        {
            var a = new PlainEntity();
            var b = new PlainEntity();
            var c = new PlainEntity();
            var d = new PlainEntity();
            var list = new EntityList(new EntityBase[] { a, b, c, d });

            list.RemoveAt(1);

            list.Members().Should().Equal(a, d, c);
        }

        [Fact]
        public void GivenAList_WhenTheLastEntityIsRemoved_ThenTheOthersStayInOrder()
        {
            var a = new PlainEntity();
            var b = new PlainEntity();
            var c = new PlainEntity();
            var list = new EntityList(new EntityBase[] { a, b, c });

            list.RemoveAt(2);

            list.Members().Should().Equal(a, b);
        }

        [Fact]
        public void GivenAList_WhenAnEntityIsReplacedAtAnIndex_ThenOnlyThatPositionChanges()
        {
            var a = new PlainEntity();
            var b = new PlainEntity();
            var c = new PlainEntity();
            var newcomer = new PlainEntity();
            var list = new EntityList(new EntityBase[] { a, b, c });

            list.Replace(1, newcomer);

            list.Members().Should().Equal(a, newcomer, c);
        }

        [Fact]
        public void GivenTwoLists_WhenOneIsAddedToTheOther_ThenItsEntitiesFollowInOrder()
        {
            var a = new PlainEntity();
            var b = new PlainEntity();
            var c = new PlainEntity();
            var first = new EntityList(new EntityBase[] { a });

            first.AddRange(new EntityList(new EntityBase[] { b, c }));

            first.Members().Should().Equal(a, b, c);
        }

        [Fact]
        public void GivenAListWithSpareCapacity_WhenEntitiesAreAddedReplacedAndRemovedRepeatedly_ThenNothingIsAllocated()
        {
            var a = new PlainEntity();
            var b = new PlainEntity();
            var c = new PlainEntity();
            var list = new EntityList(3);
            list.Add(a);
            list.Add(b);
            ChurnRepeatedly(list, a, c, WarmUpRounds);

            var before = GC.GetAllocatedBytesForCurrentThread();
            ChurnRepeatedly(list, a, c, MeasuredRounds);
            var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

            allocated.Should().Be(0);
        }

        private static void ChurnRepeatedly(EntityList list, EntityBase first, EntityBase extra, int rounds)
        {
            for (int i = 0; i < rounds; i++)
            {
                list.Add(extra);
                list.Replace(0, first);
                list.RemoveAt(list.Count - 1);
            }
        }
    }
}
