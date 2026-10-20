using System;
using FluentAssertions;
using Pea.Fitness;
using Pea.Fitness.Implementation;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.FitnessTests
{
    public class ParetoTests
    {
        private static Pareto CreateTwoObjectiveMaximizingPareto() =>
            new Pareto(new Objective(0, Goal.Maximize), new Objective(1, Goal.Maximize));

        [Theory]
        [InlineData(new[] { 1.0, 1.0 }, new[] { 2.0, 1.0 }, 1)]
        [InlineData(new[] { 2.0, 2.0 }, new[] { 1.0, 2.0 }, -1)]
        [InlineData(new[] { 1.0, 2.0 }, new[] { 2.0, 1.0 }, 0)]
        [InlineData(new[] { 1.0, 2.0 }, new[] { 1.0, 2.0 }, 0)]
        public void GivenTwoMaximizedObjectives_WhenCompare_ThenOnlyDominanceDecides(double[] x, double[] y, int expected)
        {
            CreateTwoObjectiveMaximizingPareto().Compare(x, y).Should().Be(expected);
        }

        [Fact]
        public void GivenIncomparableVectors_WhenAreEquivalent_ThenReturnsFalse()
        {
            CreateTwoObjectiveMaximizingPareto().AreEquivalent(new[] { 1.0, 2.0 }, new[] { 2.0, 1.0 }).Should().BeFalse();
        }

        [Fact]
        public void GivenEqualVectors_WhenAreEquivalent_ThenReturnsTrue()
        {
            CreateTwoObjectiveMaximizingPareto().AreEquivalent(new[] { 1.0, 2.0 }, new[] { 1.0, 2.0 }).Should().BeTrue();
        }

        [Fact]
        public void GivenMixedGoals_WhenCompare_ThenEachMemberUsesItsOwnDirection()
        {
            var pareto = new Pareto(new Objective(0, Goal.Maximize), new Objective(1, Goal.Minimize));

            pareto.Compare(new[] { 1.0, 5.0 }, new[] { 2.0, 3.0 }).Should().Be(1);
            pareto.Compare(new[] { 1.0, 3.0 }, new[] { 2.0, 5.0 }).Should().Be(0);
        }

        [Fact]
        public void GivenLexMember_WhenCompare_ThenTheLexDecidesThatMember()
        {
            var pareto = new Pareto(new Lex(new Objective(0), new Objective(1)), new Objective(2));

            pareto.Compare(new[] { 1.0, 0.0, 5.0 }, new[] { 1.0, 1.0, 5.0 }).Should().Be(1);
            pareto.Compare(new[] { 1.0, 0.0, 9.0 }, new[] { 1.0, 1.0, 5.0 }).Should().Be(0);
        }

        [Fact]
        public void GivenMemberWithPrecision_WhenDifferenceIsInsideTheCell_ThenThatMemberTies()
        {
            var pareto = new Pareto(new Objective(0, Goal.Maximize, 1.0), new Objective(1, Goal.Maximize));

            pareto.Compare(new[] { 0.2, 1.0 }, new[] { 0.9, 2.0 }).Should().Be(1);
            pareto.AreEquivalent(new[] { 0.2, 1.0 }, new[] { 0.9, 1.0 }).Should().BeTrue();
        }

        [Fact]
        public void GivenMembers_WhenMaxIndex_ThenReturnsTheLargestIndex()
        {
            new Pareto(new Objective(2), new Objective(5)).MaxIndex.Should().Be(5);
        }

#if DEBUG
        [Fact]
        public void GivenNullMembers_WhenConstructed_ThenDebugAssertFails()
        {
            Action create = () => new Pareto(null!);

            create.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenSingleMember_WhenConstructed_ThenDebugAssertFails()
        {
            Action create = () => new Pareto(new Objective(0));

            create.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenNullMember_WhenConstructed_ThenDebugAssertFails()
        {
            Action create = () => new Pareto(new Objective(0), null!);

            create.Should().Throw<DebugAssertException>();
        }
#endif
    }
}
