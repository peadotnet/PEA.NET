using System;
using FluentAssertions;
using Pea.Fitness;
using Pea.Fitness.Implementation;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.FitnessTests
{
    public class FitnessComparerTests
    {
        private static FitnessComparer CreateConstraintThenParetoComparer() =>
            new FitnessComparer(
                new TotalCriterion[] { new Objective(0, Goal.Minimize) },
                new Pareto(new Objective(1, Goal.Maximize), new Objective(2, Goal.Maximize)));

        [Fact]
        public void GivenEqualValues_WhenCheckingEquivalenceThroughTheInterface_ThenTheyAreEquivalent()
        {
            var comparer = TestComparers.AllMaximized(2);

            var equivalent = comparer.AreEquivalent(new[] { 3.0, 1.0 }, new[] { 3.0, 1.0 });

            equivalent.Should().BeTrue();
        }

        [Fact]
        public void GivenParetoIncomparableValues_WhenCheckingEquivalenceThroughTheInterface_ThenTheyAreNotEquivalent()
        {
            var comparer = TestComparers.AllMaximized(2);

            var equivalent = comparer.AreEquivalent(new[] { 3.0, 1.0 }, new[] { 1.0, 3.0 });

            equivalent.Should().BeFalse();
        }

        [Fact]
        public void GivenOnlyTotalLevels_WhenIsMultiObjective_ThenReturnsFalse()
        {
            new FitnessComparer(new Objective(0), new Objective(1)).IsMultiObjective.Should().BeFalse();
        }

        [Fact]
        public void GivenParetoAsLastLevel_WhenIsMultiObjective_ThenReturnsTrue()
        {
            CreateConstraintThenParetoComparer().IsMultiObjective.Should().BeTrue();
        }

        [Fact]
        public void GivenOnlyPareto_WhenConstructed_ThenIsMultiObjective()
        {
            var comparer = new FitnessComparer(new Pareto(new Objective(0), new Objective(1)));

            comparer.IsMultiObjective.Should().BeTrue();
            comparer.Compare(new[] { 1.0, 1.0 }, new[] { 2.0, 2.0 }).Should().Be(1);
        }

        [Fact]
        public void GivenCriteria_WhenFitnessLength_ThenReturnsLargestIndexPlusOne()
        {
            CreateConstraintThenParetoComparer().FitnessLength.Should().Be(3);
            new FitnessComparer(new Objective(4)).FitnessLength.Should().Be(5);
        }

        [Fact]
        public void GivenLowerConstraintViolation_WhenCompare_ThenItWinsRegardlessOfObjectives()
        {
            CreateConstraintThenParetoComparer().Compare(new[] { 0.0, 1.0, 1.0 }, new[] { 1.0, 9.0, 9.0 }).Should().Be(-1);
        }

        [Fact]
        public void GivenEqualConstraintViolation_WhenCompare_ThenParetoDecides()
        {
            var comparer = CreateConstraintThenParetoComparer();

            comparer.Compare(new[] { 2.0, 1.0, 1.0 }, new[] { 2.0, 9.0, 9.0 }).Should().Be(1);
            comparer.Compare(new[] { 2.0, 1.0, 9.0 }, new[] { 2.0, 9.0, 1.0 }).Should().Be(0);
        }

        [Fact]
        public void GivenIncomparableVectors_WhenAreEquivalent_ThenReturnsFalseAlthoughCompareIsZero()
        {
            var comparer = CreateConstraintThenParetoComparer();
            var x = new[] { 0.0, 1.0, 9.0 };
            var y = new[] { 0.0, 9.0, 1.0 };

            comparer.Compare(x, y).Should().Be(0);
            comparer.AreEquivalent(x, y).Should().BeFalse();
        }

        [Fact]
        public void GivenEqualVectors_WhenAreEquivalent_ThenReturnsTrue()
        {
            CreateConstraintThenParetoComparer().AreEquivalent(new[] { 0.0, 1.0, 9.0 }, new[] { 0.0, 1.0, 9.0 }).Should().BeTrue();
        }

        [Fact]
        public void GivenTiesOnTheLeadingLevels_WhenCompared_ThenTheLastLevelDecidesAndTheyAreNotEquivalent()
        {
            var comparer = new FitnessComparer(new Objective(0), new Objective(1), new Objective(2));

            comparer.Compare(new[] { 1.0, 1.0, 1.0 }, new[] { 1.0, 1.0, 2.0 }).Should().Be(1);
            comparer.AreEquivalent(new[] { 1.0, 1.0, 1.0 }, new[] { 1.0, 1.0, 2.0 }).Should().BeFalse();
        }

#if DEBUG
        [Fact]
        public void GivenNullPareto_WhenConstructedFromParetoOnly_ThenDebugAssertFails()
        {
            Action create = () => new FitnessComparer((Pareto)null!);

            create.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenEmptyLeadingLevels_WhenConstructedWithPareto_ThenDebugAssertFails()
        {
            Action create = () => new FitnessComparer(Array.Empty<TotalCriterion>(), new Pareto(new Objective(0), new Objective(1)));

            create.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenNullLevels_WhenConstructed_ThenDebugAssertFails()
        {
            Action create = () => new FitnessComparer((TotalCriterion[])null!);

            create.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenNullLevel_WhenConstructed_ThenDebugAssertFails()
        {
            Action create = () => new FitnessComparer(new Objective(0), null!);

            create.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenNullLeadingLevel_WhenConstructedWithPareto_ThenDebugAssertFails()
        {
            Action create = () => new FitnessComparer(new TotalCriterion[] { new Objective(0), null! }, new Pareto(new Objective(1), new Objective(2)));

            create.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenNoLevels_WhenConstructed_ThenDebugAssertFails()
        {
            Action create = () => new FitnessComparer();

            create.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenNullLeadingLevels_WhenConstructedWithPareto_ThenDebugAssertFails()
        {
            Action create = () => new FitnessComparer(null!, new Pareto(new Objective(0), new Objective(1)));

            create.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenNullPareto_WhenConstructed_ThenDebugAssertFails()
        {
            Action create = () => new FitnessComparer(new TotalCriterion[] { new Objective(0) }, null!);

            create.Should().Throw<DebugAssertException>();
        }
#endif
    }
}
