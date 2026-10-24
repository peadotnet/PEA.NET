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
    public class ReplaceWorstEntitiesOfPopulationTests
    {
        private static IEntityList ReplaceWithTournamentOfTwo(FlatPopulation population, EntityBase offspring, int firstDraw, int secondDraw)
        {
            var random = Substitute.For<IRandom>();
            random.GetInt(0, 2).Returns(firstDraw, secondDraw);
            var replacement = new ReplaceWorstEntitiesOfPopulation(random, TestComparers.AllMaximized(1),
                TestParameters.With(Pea.Population.ParameterNames.TournamentSize, 2));

            return replacement.Replace(population, new EntityList(new[] { offspring }), new EntityList(0), population);
        }

        [Theory]
        [InlineData(0, 1)]
        [InlineData(1, 0)]
        public void GivenTournamentOfTwo_WhenReplacing_ThenTheWorseEntityIsReplaced(int firstDraw, int secondDraw)
        {
            var better = TestEntities.WithFitness(2.0);
            var worse = TestEntities.WithFitness(1.0);
            var offspring = TestEntities.WithFitness(1.5);
            var population = TestPopulations.Of(better, worse);

            var inserted = ReplaceWithTournamentOfTwo(population, offspring, firstDraw, secondDraw);

            inserted.Members().Should().Equal(offspring);
            population.Members().Should().HaveCount(2).And.Contain(better).And.Contain(offspring);
        }

        [Fact]
        public void GivenEqualFitness_WhenReplacing_ThenTheFirstDrawnEntityIsReplaced()
        {
            var first = TestEntities.WithFitness(1.0);
            var second = TestEntities.WithFitness(1.0);
            var offspring = TestEntities.WithFitness(1.5);
            var population = TestPopulations.Of(first, second);

            ReplaceWithTournamentOfTwo(population, offspring, firstDraw: 1, secondDraw: 0);

            population.Members().Should().HaveCount(2).And.Contain(first).And.Contain(offspring);
        }
    }
}
