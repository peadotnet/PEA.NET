using System;
using System.Collections.Generic;
using FluentAssertions;
using Pea.Fitness;
using Pea.Fitness.Implementation;
using Xunit;

namespace Pea.Tests.FitnessTests
{
    public class CriterionPropertyTests
    {
        private const int Seed = 20261020;
        private const int VectorCount = 60;

        private delegate int CompareFunction(ReadOnlySpan<double> x, ReadOnlySpan<double> y);
        private delegate bool EquivalenceFunction(ReadOnlySpan<double> x, ReadOnlySpan<double> y);

        private sealed class ComparisonUnderTest
        {
            public ComparisonUnderTest(CompareFunction compare, EquivalenceFunction areEquivalent)
            {
                Compare = compare;
                AreEquivalent = areEquivalent;
            }

            public CompareFunction Compare { get; }
            public EquivalenceFunction AreEquivalent { get; }
        }

        public static IEnumerable<object[]> TotalCriteria()
        {
            yield return new object[] { "Objective" };
            yield return new object[] { "Lex" };
            yield return new object[] { "LexWithPrecision" };
            yield return new object[] { "Comparer.SingleLevel" };
            yield return new object[] { "Comparer.TotalLevels" };
        }

        public static IEnumerable<object[]> AllCriteria()
        {
            foreach (var total in TotalCriteria()) yield return total;
            yield return new object[] { "Pareto" };
            yield return new object[] { "ParetoWithLexMember" };
            yield return new object[] { "Comparer.ConstraintThenPareto" };
            yield return new object[] { "Comparer.ParetoOnly" };
        }

        [Theory]
        [MemberData(nameof(AllCriteria))]
        public void GivenAnyCriterion_WhenComparedBothWays_ThenResultsAreAntisymmetric(string name)
        {
            var criterion = Create(name);
            var vectors = CreateVectors();

            foreach (var x in vectors)
                foreach (var y in vectors)
                    criterion.Compare(x, y).Should().Be(-criterion.Compare(y, x), name);
        }

        [Theory]
        [MemberData(nameof(AllCriteria))]
        public void GivenAnyCriterion_WhenComparedWithItself_ThenTiesAndIsEquivalent(string name)
        {
            var criterion = Create(name);

            foreach (var x in CreateVectors())
            {
                criterion.Compare(x, x).Should().Be(0, name);
                criterion.AreEquivalent(x, x).Should().BeTrue(name);
            }
        }

        [Theory]
        [MemberData(nameof(AllCriteria))]
        public void GivenEquivalentVectors_WhenCompare_ThenReturnsZero(string name)
        {
            var criterion = Create(name);
            var vectors = CreateVectors();

            foreach (var x in vectors)
                foreach (var y in vectors)
                    if (criterion.AreEquivalent(x, y)) criterion.Compare(x, y).Should().Be(0, name);
        }

        [Theory]
        [MemberData(nameof(TotalCriteria))]
        public void GivenTotalCriterion_WhenCompareIsZero_ThenVectorsAreEquivalent(string name)
        {
            var criterion = Create(name);
            var vectors = CreateVectors();

            foreach (var x in vectors)
                foreach (var y in vectors)
                    if (criterion.Compare(x, y) == 0) criterion.AreEquivalent(x, y).Should().BeTrue(name);
        }

        [Theory]
        [MemberData(nameof(AllCriteria))]
        public void GivenAnyCriterion_WhenStrictlyBetterIsChained_ThenItIsTransitive(string name)
        {
            var criterion = Create(name);
            var vectors = CreateVectors();

            foreach (var x in vectors)
                foreach (var y in vectors)
                {
                    if (criterion.Compare(x, y) != -1) continue;
                    foreach (var z in vectors)
                        if (criterion.Compare(y, z) == -1) criterion.Compare(x, z).Should().Be(-1, name);
                }
        }

        [Theory]
        [MemberData(nameof(TotalCriteria))]
        public void GivenTotalCriterion_WhenNotWorseIsChained_ThenItIsTransitive(string name)
        {
            var criterion = Create(name);
            var vectors = CreateVectors();

            foreach (var x in vectors)
                foreach (var y in vectors)
                {
                    if (criterion.Compare(x, y) > 0) continue;
                    foreach (var z in vectors)
                        if (criterion.Compare(y, z) <= 0) criterion.Compare(x, z).Should().BeLessThanOrEqualTo(0, name);
                }
        }

        [Theory]
        [MemberData(nameof(AllCriteria))]
        public void GivenAnyCriterion_WhenEquivalenceIsChained_ThenItIsTransitive(string name)
        {
            var criterion = Create(name);
            var vectors = CreateVectors();

            foreach (var x in vectors)
                foreach (var y in vectors)
                {
                    if (!criterion.AreEquivalent(x, y)) continue;
                    foreach (var z in vectors)
                        if (criterion.AreEquivalent(y, z)) criterion.AreEquivalent(x, z).Should().BeTrue(name);
                }
        }

        private static ComparisonUnderTest Create(string name) => name switch
        {
            "Objective" => From(new Objective(0, Goal.Minimize)),
            "Lex" => From(new Lex(new Objective(0), new Objective(1, Goal.Minimize), new Objective(2))),
            "LexWithPrecision" => From(new Lex(new Objective(0, Goal.Maximize, 0.5), new Objective(1))),
            "Pareto" => From(new Pareto(new Objective(0), new Objective(1, Goal.Minimize), new Objective(2))),
            "ParetoWithLexMember" => From(new Pareto(new Lex(new Objective(0), new Objective(1)), new Objective(2, Goal.Minimize))),
            "Comparer.SingleLevel" => From(new FitnessComparer(new Objective(0, Goal.Maximize, 0.5))),
            "Comparer.TotalLevels" => From(new FitnessComparer(new Objective(1, Goal.Minimize), new Objective(0), new Objective(2))),
            "Comparer.ConstraintThenPareto" => From(new FitnessComparer(
                new TotalCriterion[] { new Objective(1, Goal.Minimize) },
                new Pareto(new Objective(0, Goal.Maximize, 0.5), new Objective(2)))),
            "Comparer.ParetoOnly" => From(new FitnessComparer(new Pareto(new Objective(0), new Objective(1), new Objective(2, Goal.Minimize)))),
            _ => throw new ArgumentOutOfRangeException(nameof(name), name, null)
        };

        private static ComparisonUnderTest From(Criterion criterion) => new ComparisonUnderTest(criterion.Compare, criterion.AreEquivalent);

        private static ComparisonUnderTest From(FitnessComparer comparer) => new ComparisonUnderTest(comparer.Compare, comparer.AreEquivalent);

        private static List<double[]> CreateVectors()
        {
            var random = new Random(Seed);
            var vectors = new List<double[]>(VectorCount);
            for (int i = 0; i < VectorCount; i++)
            {
                vectors.Add(new[]
                {
                    random.Next(3) + random.NextDouble() * 0.9,
                    random.Next(3),
                    random.Next(3)
                });
            }
            return vectors;
        }
    }
}
