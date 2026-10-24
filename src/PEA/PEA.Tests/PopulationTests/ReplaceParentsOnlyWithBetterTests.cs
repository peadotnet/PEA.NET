using FluentAssertions;
using NSubstitute;
using Pea.Entity;
using Pea.Population;
using Pea.Population.Replacement;
using Pea.Rnd;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.PopulationTests
{
    public class ReplaceParentsOnlyWithBetterTests
    {
        private static IEntityList Replace(FlatPopulation population, EntityBase[] parents, EntityBase[] offspring, int populationSize)
        {
            var replacement = new ReplaceParentsOnlyWithBetter(Substitute.For<IRandom>(), TestComparers.AllMaximized(1),
                TestParameters.With(Algorithm.ParameterNames.PopulationSize, populationSize));

            return replacement.Replace(population, new EntityList(offspring), new EntityList(parents), population);
        }

        [Fact]
        public void GivenOffspringBetterThanTheWorseParent_WhenReplacing_ThenTheOffspringTakesItsPlace()
        {
            var worseParent = TestEntities.WithFitness(1.0);
            var betterParent = TestEntities.WithFitness(3.0);
            var offspring = TestEntities.WithFitness(2.0);
            var population = TestPopulations.Of(worseParent, betterParent);

            var inserted = Replace(population, new[] { worseParent, betterParent }, new[] { offspring }, populationSize: 2);

            inserted.Members().Should().Equal(offspring);
            population.Members().Should().HaveCount(2).And.Contain(betterParent).And.Contain(offspring);
        }

        [Fact]
        public void GivenParentsInReverseOrder_WhenReplacing_ThenTheWorseParentIsStillTheOneRemoved()
        {
            var worseParent = TestEntities.WithFitness(1.0);
            var betterParent = TestEntities.WithFitness(3.0);
            var offspring = TestEntities.WithFitness(2.0);
            var population = TestPopulations.Of(betterParent, worseParent);

            Replace(population, new[] { betterParent, worseParent }, new[] { offspring }, populationSize: 2);

            population.Members().Should().HaveCount(2).And.Contain(betterParent).And.Contain(offspring);
        }

        [Fact]
        public void GivenOffspringEqualToTheWorseParent_WhenReplacing_ThenNothingChanges()
        {
            var worseParent = TestEntities.WithFitness(1.0);
            var betterParent = TestEntities.WithFitness(3.0);
            var offspring = TestEntities.WithFitness(1.0);
            var population = TestPopulations.Of(worseParent, betterParent);

            var inserted = Replace(population, new[] { worseParent, betterParent }, new[] { offspring }, populationSize: 2);

            inserted.Members().Should().BeEmpty();
            population.Members().Should().HaveCount(2).And.Contain(worseParent).And.Contain(betterParent);
        }

        [Fact]
        public void GivenTwoOffspring_WhenReplacing_ThenOnlyTheBetterOneIsInserted()
        {
            var worseParent = TestEntities.WithFitness(1.0);
            var betterParent = TestEntities.WithFitness(3.0);
            var worseOffspring = TestEntities.WithFitness(2.0);
            var betterOffspring = TestEntities.WithFitness(2.5);
            var population = TestPopulations.Of(worseParent, betterParent);

            var inserted = Replace(population, new[] { worseParent, betterParent }, new[] { worseOffspring, betterOffspring }, populationSize: 2);

            inserted.Members().Should().Equal(betterOffspring);
        }

        [Fact]
        public void GivenPopulationNotAboveItsSize_WhenReplacing_ThenNoParentIsRemoved()
        {
            var worseParent = TestEntities.WithFitness(1.0);
            var betterParent = TestEntities.WithFitness(3.0);
            var offspring = TestEntities.WithFitness(2.0);
            var population = TestPopulations.Of(worseParent, betterParent);

            Replace(population, new[] { worseParent, betterParent }, new[] { offspring }, populationSize: 10);

            population.Members().Should().HaveCount(3).And.Contain(worseParent);
        }
    }
}
