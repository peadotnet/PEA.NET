using FluentAssertions;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.FitnessTests
{
    public class EntityComparisonTests
    {
        [Fact]
        public void GivenBetterSecondEntity_WhenCompared_ThenReturnsOne()
        {
            var comparer = TestComparers.AllMaximized(1);

            comparer.Compare(TestEntities.WithFitness(1.0), TestEntities.WithFitness(2.0)).Should().Be(1);
        }

        [Fact]
        public void GivenBetterFirstEntity_WhenCompared_ThenReturnsMinusOne()
        {
            var comparer = TestComparers.AllMaximized(1);

            comparer.Compare(TestEntities.WithFitness(2.0), TestEntities.WithFitness(1.0)).Should().Be(-1);
        }

        [Fact]
        public void GivenEqualFitness_WhenCompared_ThenReturnsZero()
        {
            var comparer = TestComparers.AllMaximized(1);

            comparer.Compare(TestEntities.WithFitness(1.0), TestEntities.WithFitness(1.0)).Should().Be(0);
        }

        [Fact]
        public void GivenSecondEntityBetterOnEveryObjective_WhenCompared_ThenReturnsOne()
        {
            var comparer = TestComparers.AllMaximized(2);

            comparer.Compare(TestEntities.WithFitness(1.0, 1.0), TestEntities.WithFitness(2.0, 1.5)).Should().Be(1);
        }

        [Fact]
        public void GivenParetoIncomparableEntities_WhenCompared_ThenReturnsZero()
        {
            var comparer = TestComparers.AllMaximized(2);

            comparer.Compare(TestEntities.WithFitness(1.0, 2.0), TestEntities.WithFitness(2.0, 1.0)).Should().Be(0);
        }
    }
}
