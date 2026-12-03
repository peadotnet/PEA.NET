using System;
using FluentAssertions;
using Pea.Fitness;
using Pea.Fitness.Implementation;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.FitnessTests
{
    public class LexTests
    {
        private static Lex CreateTwoLevelMaximizingLex() =>
            new Lex(new Objective(0, Goal.Maximize), new Objective(1, Goal.Maximize));

        [Fact]
        public void GivenFirstLevelDiffers_WhenCompare_ThenFirstLevelDecides()
        {
            CreateTwoLevelMaximizingLex().Compare(new[] { 2.0, 0.0 }, new[] { 1.0, 9.0 }).Should().Be(-1);
        }

        [Fact]
        public void GivenFirstLevelTies_WhenCompare_ThenSecondLevelDecides()
        {
            CreateTwoLevelMaximizingLex().Compare(new[] { 1.0, 0.0 }, new[] { 1.0, 9.0 }).Should().Be(1);
        }

        [Fact]
        public void GivenAllLevelsTie_WhenCompare_ThenReturnsZero()
        {
            var lex = CreateTwoLevelMaximizingLex();

            lex.Compare(new[] { 1.0, 2.0 }, new[] { 1.0, 2.0 }).Should().Be(0);
            lex.AreEquivalent(new[] { 1.0, 2.0 }, new[] { 1.0, 2.0 }).Should().BeTrue();
        }

        [Fact]
        public void GivenFirstLevelTiesWithinPrecision_WhenCompare_ThenSecondLevelDecides()
        {
            var lex = new Lex(new Objective(0, Goal.Maximize, 1.0), new Objective(1, Goal.Minimize));

            lex.Compare(new[] { 1.4, 5.0 }, new[] { 0.6, 3.0 }).Should().Be(1);
        }

        [Fact]
        public void GivenNestedLex_WhenCompare_ThenLevelsAreFlattenedInOrder()
        {
            var lex = new Lex(new Lex(new Objective(0), new Objective(1)), new Objective(2));

            lex.Compare(new[] { 1.0, 1.0, 0.0 }, new[] { 1.0, 1.0, 5.0 }).Should().Be(1);
            lex.Compare(new[] { 1.0, 2.0, 0.0 }, new[] { 1.0, 1.0, 5.0 }).Should().Be(-1);
        }

        [Fact]
        public void GivenLevels_WhenMaxIndex_ThenReturnsTheLargestIndex()
        {
            new Lex(new Objective(4), new Objective(1)).MaxIndex.Should().Be(4);
        }

        [Fact]
        public void GivenDifferenceOnlyInTheLastOfThreeLevels_WhenCompared_ThenTheLastLevelDecidesAndTheyAreNotEquivalent()
        {
            var lex = new Lex(new Objective(0), new Objective(1), new Objective(2));

            lex.Compare(new[] { 1.0, 1.0, 1.0 }, new[] { 1.0, 1.0, 2.0 }).Should().Be(1);
            lex.AreEquivalent(new[] { 1.0, 1.0, 1.0 }, new[] { 1.0, 1.0, 2.0 }).Should().BeFalse();
        }

#if DEBUG
        [Fact]
        public void GivenNullLevels_WhenConstructed_ThenDebugAssertFails()
        {
            Action create = () => new Lex(null!);

            create.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenNoLevels_WhenConstructed_ThenDebugAssertFails()
        {
            Action create = () => new Lex();

            create.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenNullLevel_WhenConstructed_ThenDebugAssertFails()
        {
            Action create = () => new Lex(new Objective(0), null!);

            create.Should().Throw<DebugAssertException>();
        }
#endif
    }
}
