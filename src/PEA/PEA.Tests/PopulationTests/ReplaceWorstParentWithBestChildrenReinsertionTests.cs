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
    public class ReplaceWorstParentWithBestChildrenReinsertionTests
    {
        private static IEntityList Replace(FlatPopulation population, EntityBase[] parents, EntityBase[] offspring)
        {
            var replacement = new ReplaceWorstParentWithBestChildrenReinsertion(Substitute.For<IRandom>(), TestComparers.AllMaximized(1),
                TestParameters.With(Algorithm.ParameterNames.PopulationSize, 2));

            return replacement.Replace(population, new EntityList(offspring), new EntityList(parents), population);
        }

        [Fact]
        public void GivenTwoOffspring_WhenReplacing_ThenTheBetterOffspringReplacesTheWorseParent()
        {
            var worseParent = TestEntities.WithFitness(1.0);
            var betterParent = TestEntities.WithFitness(3.0);
            var worseOffspring = TestEntities.WithFitness(0.5);
            var betterOffspring = TestEntities.WithFitness(0.8);
            var population = TestPopulations.Of(worseParent, betterParent);

            var inserted = Replace(population, new[] { worseParent, betterParent }, new[] { worseOffspring, betterOffspring });

            inserted.Members().Should().Equal(betterOffspring);
            population.Members().Should().HaveCount(2).And.Contain(betterParent).And.Contain(betterOffspring);
        }

        [Fact]
        public void GivenParentsAndOffspringInReverseOrder_WhenReplacing_ThenTheSameEntitiesAreChosen()
        {
            var worseParent = TestEntities.WithFitness(1.0);
            var betterParent = TestEntities.WithFitness(3.0);
            var worseOffspring = TestEntities.WithFitness(0.5);
            var betterOffspring = TestEntities.WithFitness(0.8);
            var population = TestPopulations.Of(betterParent, worseParent);

            var inserted = Replace(population, new[] { betterParent, worseParent }, new[] { betterOffspring, worseOffspring });

            inserted.Members().Should().Equal(betterOffspring);
            population.Members().Should().HaveCount(2).And.Contain(betterParent).And.Contain(betterOffspring);
        }
    }
}
