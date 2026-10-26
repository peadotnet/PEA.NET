using System;
using FluentAssertions;
using Pea.Fitness;
using Pea.Fitness.Implementation;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.FitnessTests
{
    public class AllMaximizedComparerTests
    {
        [Fact]
        public void GivenOneObjective_WhenCreated_ThenItIsASingleMaximizedObjective()
        {
            var comparer = FitnessComparer.CreateAllMaximized(1);

            comparer.FitnessLength.Should().Be(1);
            ((IFitnessComparer)comparer).IsMultiObjective.Should().BeFalse();
            comparer.Compare(new[] { 1.0 }, new[] { 2.0 }).Should().Be(1);
            comparer.Compare(new[] { 2.0 }, new[] { 1.0 }).Should().Be(-1);
        }

        [Fact]
        public void GivenThreeObjectives_WhenCreated_ThenItIsParetoOverAllOfThem()
        {
            var comparer = FitnessComparer.CreateAllMaximized(3);

            comparer.FitnessLength.Should().Be(3);
            ((IFitnessComparer)comparer).IsMultiObjective.Should().BeTrue();
            comparer.Compare(new[] { 1.0, 1.0, 1.0 }, new[] { 1.0, 1.0, 2.0 }).Should().Be(1);
            comparer.Compare(new[] { 1.0, 2.0, 3.0 }, new[] { 3.0, 2.0, 1.0 }).Should().Be(0);
        }

        [Fact]
        public void GivenEntities_WhenCompared_ThenTheResultMatchesTheirFitnessValues()
        {
            IFitnessComparer comparer = FitnessComparer.CreateAllMaximized(2);
            var x = TestEntities.WithFitness(1.0, 3.0);
            var y = TestEntities.WithFitness(2.0, 3.0);

            comparer.Compare(x, y).Should().Be(comparer.Compare(new[] { 1.0, 3.0 }, new[] { 2.0, 3.0 })).And.Be(1);
        }

#if DEBUG
        [Fact]
        public void GivenZeroObjectives_WhenCreated_ThenDebugAssertFails()
        {
            Action create = () => FitnessComparer.CreateAllMaximized(0);

            create.Should().Throw<DebugAssertException>();
        }
#endif
    }
}
