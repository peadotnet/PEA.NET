using FluentAssertions;
using Pea.Population;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.PopulationTests
{
    public class FlatPopulationCloneEmptyTests
    {
        [Fact]
        public void GivenPopulationWithLimits_WhenCloningEmpty_ThenTheCloneKeepsTheMinimum()
        {
            var population = new FlatPopulation(fitnessLength: 2, minNumberOfEntities: 3, maxNumberOfEntities: 7);

            var clone = population.CloneEmpty();

            clone.MinNumberOfEntities.Should().Be(3);
        }

        [Fact]
        public void GivenPopulationWithLimits_WhenCloningEmpty_ThenTheCloneKeepsTheMaximum()
        {
            var population = new FlatPopulation(fitnessLength: 2, minNumberOfEntities: 3, maxNumberOfEntities: 7);

            var clone = population.CloneEmpty();

            clone.MaxNumberOfEntities.Should().Be(7);
        }

        [Fact]
        public void GivenPopulationWithFitnessLength_WhenCloningEmpty_ThenTheCloneKeepsTheFitnessLength()
        {
            var population = new FlatPopulation(fitnessLength: 2, minNumberOfEntities: 3, maxNumberOfEntities: 7);

            var clone = population.CloneEmpty();

            clone.FitnessStatistics.Length.Should().Be(2);
        }

        [Fact]
        public void GivenPopulationWithEntities_WhenCloningEmpty_ThenTheCloneIsEmpty()
        {
            var population = TestPopulations.Of(TestEntities.WithFitness(1.0), TestEntities.WithFitness(2.0));

            var clone = population.CloneEmpty();

            clone.Count.Should().Be(0);
        }

        [Fact]
        public void GivenClone_WhenAddingAnEntity_ThenItsStatisticsCountTheEntity()
        {
            var population = new FlatPopulation(fitnessLength: 2, minNumberOfEntities: 3, maxNumberOfEntities: 7);
            var clone = population.CloneEmpty();

            clone.Add(TestEntities.WithFitness(1.0, 3.0));

            clone.FitnessStatistics[1].Mean.Should().Be(3.0);
        }
    }
}
