using FluentAssertions;
using NSubstitute;
using Pea.Entity;
using Pea.Fitness;
using Pea.Fitness.Implementation;
using Pea.Population;
using Pea.Population.Replacement;
using Pea.Rnd;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.PopulationTests
{
    public class ElitistReplacementTests
    {
        [Fact]
        public void GivenEliteBetterThanTheWorstOffspring_WhenReplacing_ThenTheEliteTakesItsPlace()
        {
            var elite = TestEntities.WithFitness(9.0);
            var source = TestPopulations.Of(TestEntities.WithFitness(4.0), elite, TestEntities.WithFitness(2.0));
            var worstOffspring = TestEntities.WithFitness(3.0);
            var target = EmptyTarget(maxNumberOfEntities: 3);

            Replace(target, source, TestEntities.WithFitness(6.0), worstOffspring, TestEntities.WithFitness(5.0));

            target.Members().Should().HaveCount(3).And.Contain(elite).And.NotContain(worstOffspring);
        }

        [Fact]
        public void GivenEveryOffspringBetterThanTheElite_WhenReplacing_ThenTheTargetHoldsOnlyTheOffspring()
        {
            var elite = TestEntities.WithFitness(2.0);
            var source = TestPopulations.Of(TestEntities.WithFitness(1.0), elite);
            var offspring = new[] { TestEntities.WithFitness(5.0), TestEntities.WithFitness(4.0), TestEntities.WithFitness(3.0) };
            var target = EmptyTarget(maxNumberOfEntities: 3);

            Replace(target, source, offspring);

            target.Members().Should().HaveCount(3).And.Contain(offspring).And.NotContain(elite);
        }

        [Fact]
        public void GivenEliteEqualToTheWorstOffspring_WhenReplacing_ThenTheOffspringStays()
        {
            var elite = TestEntities.WithFitness(3.0);
            var source = TestPopulations.Of(elite, TestEntities.WithFitness(1.0));
            var worstOffspring = TestEntities.WithFitness(3.0);
            var target = EmptyTarget(maxNumberOfEntities: 2);

            Replace(target, source, TestEntities.WithFitness(5.0), worstOffspring);

            target.Members().Should().HaveCount(2).And.Contain(worstOffspring).And.NotContain(elite);
        }

        [Fact]
        public void GivenTargetWithRoom_WhenReplacing_ThenTheEliteIsAdded()
        {
            var elite = TestEntities.WithFitness(9.0);
            var source = TestPopulations.Of(TestEntities.WithFitness(4.0), elite);
            var offspring = TestEntities.WithFitness(6.0);
            var target = EmptyTarget(maxNumberOfEntities: 3);

            Replace(target, source, offspring);

            target.Members().Should().HaveCount(2).And.Contain(offspring).And.Contain(elite);
        }

        [Fact]
        public void GivenNoOffspring_WhenReplacing_ThenTheTargetHoldsTheElite()
        {
            var elite = TestEntities.WithFitness(9.0);
            var source = TestPopulations.Of(TestEntities.WithFitness(4.0), elite, TestEntities.WithFitness(2.0));
            var target = EmptyTarget(maxNumberOfEntities: 3);

            Replace(target, source);

            target.Members().Should().Equal(elite);
        }

        [Fact]
        public void GivenEmptySource_WhenReplacing_ThenTheTargetHoldsOnlyTheOffspring()
        {
            var first = TestEntities.WithFitness(6.0);
            var second = TestEntities.WithFitness(3.0);
            var target = EmptyTarget(maxNumberOfEntities: 3);

            Replace(target, TestPopulations.Of(), first, second);

            target.Members().Should().Equal(first, second);
        }

        [Fact]
        public void GivenMinimizingComparer_WhenReplacing_ThenTheLowestEntityTakesTheHighestOffspringsPlace()
        {
            var elite = TestEntities.WithFitness(2.0);
            var source = TestPopulations.Of(TestEntities.WithFitness(9.0), elite, TestEntities.WithFitness(4.0));
            var worstOffspring = TestEntities.WithFitness(6.0);
            var target = EmptyTarget(maxNumberOfEntities: 3);

            Replace(new FitnessComparer(new Objective(0, Goal.Minimize)), target, source, TestEntities.WithFitness(3.0), worstOffspring, TestEntities.WithFitness(5.0));

            target.Members().Should().HaveCount(3).And.Contain(elite).And.NotContain(worstOffspring);
        }

        [Fact]
        public void GivenParentBetterThanTheSource_WhenReplacing_ThenTheEliteComesFromTheSource()
        {
            var elite = TestEntities.WithFitness(9.0);
            var source = TestPopulations.Of(TestEntities.WithFitness(4.0), elite);
            var parent = TestEntities.WithFitness(100.0);
            var target = EmptyTarget(maxNumberOfEntities: 1);
            var replacement = Create(TestComparers.AllMaximized(1));

            replacement.Replace(target, new EntityList(new[] { TestEntities.WithFitness(1.0) }), new EntityList(new[] { parent }), source);

            target.Members().Should().Equal(elite);
        }

        [Fact]
        public void GivenEliteTakingAPlace_WhenReplacing_ThenItReturnsEveryOffspring()
        {
            var source = TestPopulations.Of(TestEntities.WithFitness(9.0));
            var offspring = new[] { TestEntities.WithFitness(6.0), TestEntities.WithFitness(3.0), TestEntities.WithFitness(5.0) };
            var target = EmptyTarget(maxNumberOfEntities: 3);

            var inserted = Replace(target, source, offspring);

            inserted.Members().Should().Equal(offspring);
        }

        private static FlatPopulation EmptyTarget(int maxNumberOfEntities) => new FlatPopulation(1, 0, maxNumberOfEntities);

        private static ElitistReplacement Create(IFitnessComparer comparer) =>
            new ElitistReplacement(Substitute.For<IRandom>(), comparer, new ParameterSet());

        private static IEntityList Replace(FlatPopulation target, FlatPopulation source, params EntityBase[] offspring) =>
            Replace(TestComparers.AllMaximized(1), target, source, offspring);

        private static IEntityList Replace(IFitnessComparer comparer, FlatPopulation target, FlatPopulation source, params EntityBase[] offspring)
        {
            var replacement = Create(comparer);
            return replacement.Replace(target, new EntityList(offspring), new EntityList(0), source);
        }
    }
}
