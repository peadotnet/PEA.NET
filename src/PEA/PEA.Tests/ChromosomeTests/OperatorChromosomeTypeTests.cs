using System;
using System.Collections.Generic;
using FluentAssertions;
using Pea.Chromosome;
using Pea.Rnd;
using Xunit;
using BitVector = Pea.Chromosome.Implementation.BitVector;
using DoubleVector = Pea.Chromosome.Implementation.DoubleVector;
using Permutation = Pea.Chromosome.Implementation.Permutation;
using SortedSubset = Pea.Chromosome.Implementation.SortedSubset;
using StructVector = Pea.Chromosome.Implementation.StructVector;

namespace Pea.Tests.ChromosomeTests
{
    public class OperatorChromosomeTypeTests
    {
        public static IEnumerable<object[]> Crossovers()
        {
            yield return new object[] { typeof(BitVector.TwoPointCrossover) };
            yield return new object[] { typeof(DoubleVector.InterpolationCrossover) };
            yield return new object[] { typeof(DoubleVector.OneGeneInterpolationCrossover) };
            yield return new object[] { typeof(DoubleVector.OnePointCrossover) };
            yield return new object[] { typeof(DoubleVector.TwoPointCrossover) };
            yield return new object[] { typeof(DoubleVector.UniformCrossover) };
            yield return new object[] { typeof(DoubleVector.UniformInterpolationCrossover) };
            yield return new object[] { typeof(Permutation.Order1Crossover) };
            yield return new object[] { typeof(Permutation.PMXCrossover) };
            yield return new object[] { typeof(SortedSubset.OnePointCrossover) };
            yield return new object[] { typeof(SortedSubset.TwoPointCrossover) };
        }

        public static IEnumerable<object[]> Mutations()
        {
            yield return new object[] { typeof(DoubleVector.AllBlockParallelMutation) };
            yield return new object[] { typeof(DoubleVector.OneBlockGaussianMutation) };
            yield return new object[] { typeof(DoubleVector.OneBlockRegenerationMutation) };
            yield return new object[] { typeof(DoubleVector.OnePointGaussianMutation) };
            yield return new object[] { typeof(DoubleVector.SwapThreeBlocksMutation) };
            yield return new object[] { typeof(DoubleVector.SwapTwoBlocksMutation) };
            yield return new object[] { typeof(DoubleVector.TwoBlockInterpolationMutation) };
            yield return new object[] { typeof(DoubleVector.UniformBlockParallelMutation) };
            yield return new object[] { typeof(DoubleVector.UniformGaussianMutation) };
            yield return new object[] { typeof(DoubleVector.UniformParallelMutation) };
            yield return new object[] { typeof(StructVector.SwapTwoMutation<int>) };
        }

        [Theory]
        [MemberData(nameof(Crossovers))]
        public void GivenChromosomeOfAnotherType_WhenCross_ThenTheExceptionNamesThatType(Type crossoverType)
        {
            var crossover = (ICrossover)CreateOperator(crossoverType);

            Action cross = () => crossover.Cross(new ForeignChromosome(), new ForeignChromosome());

            cross.Should().Throw<InvalidCastException>().WithMessage($"*{nameof(ForeignChromosome)}*");
        }

        [Theory]
        [MemberData(nameof(Mutations))]
        public void GivenChromosomeOfAnotherType_WhenMutate_ThenTheExceptionNamesThatType(Type mutationType)
        {
            var mutation = (IMutation)CreateOperator(mutationType);

            Action mutate = () => mutation.Mutate(new ForeignChromosome());

            mutate.Should().Throw<InvalidCastException>().WithMessage($"*{nameof(ForeignChromosome)}*");
        }

        [Fact]
        public void GivenNoConflictDetectors_WhenCreatingAPermutationOperator_ThenItsListIsEmpty()
        {
            var crossover = new Permutation.PMXCrossover(new FastRandom(1), new ParameterSet());

            crossover.ConflictDetectors.Should().BeEmpty();
        }

        [Fact]
        public void GivenNoConflictDetectors_WhenCreatingABitVectorOperator_ThenItsListIsEmpty()
        {
            var crossover = new BitVector.TwoPointCrossover(new FastRandom(1), new ParameterSet());

            crossover.ConflictDetectors.Should().BeEmpty();
        }

        private static object CreateOperator(Type operatorType)
        {
            var arguments = new object?[] { new FastRandom(1), new ParameterSet(), null };
            return Activator.CreateInstance(operatorType, arguments)!;
        }

        private sealed class ForeignChromosome : IChromosome
        {
            public IChromosome DeepClone() => new ForeignChromosome();
        }
    }
}
