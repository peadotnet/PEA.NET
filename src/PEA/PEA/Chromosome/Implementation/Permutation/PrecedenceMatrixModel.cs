using Pea.Rnd;
using System;
using System.Collections.Generic;

namespace Pea.Chromosome.Implementation.Permutation
{
    public class PrecedenceMatrixModel : PermutationOperatorBase, IProbabilisticModel<PermutationChromosome>
    {
        private double[,]? _precedenceMatrix;
        internal double[,] PrecedenceMatrix
        {
            get => _precedenceMatrix ?? throw new InvalidOperationException("Precedence matrix is not inicialised yet.");
            private set => _precedenceMatrix = value;
        }

        public PrecedenceMatrixModel(IRandom random, IParameterSet parameterSet, IList<IConflictDetector>? conflictDetectors = null) 
            : base(random, parameterSet, conflictDetectors)
        {
        }

        public void Learn(IList<IChromosome> chromosomes)
        {
            for (int i = 0; i < chromosomes.Count; i++)
            {
                Add(chromosomes[i]);
            }
        }

        public void Remove(IChromosome chromosome)
        {
            var genes = ((PermutationChromosome)chromosome).Genes;
            RecalculateMatrix(genes, -1);
        }

        public void Add(IChromosome chromosome)
        {
            var genes = ((PermutationChromosome)chromosome).Genes;
            RecalculateMatrix(genes, 1);
        }

        public void RecalculateMatrix(int[] genes, int sign)
        {
            var length = genes.Length;

            if (_precedenceMatrix == null) _precedenceMatrix = new double[length, length];

            if (_precedenceMatrix.GetLength(0) != genes.Length) throw new ApplicationException("The size of the chromosome is different from the probabilistic model.");

            for (int i = 0; i < length; i++)
            {
                for (int j = 0; j < length; j++)
                {
                    var difference = Difference(i, j, length);
                    if (difference > 0)
                    {
                        _precedenceMatrix[i, j] += sign / difference;
                    }
                }
            }
        }

        public int Difference(int position1, int position2, int length)
        {
            var diff = position1 - position2;
            if (diff < 0) diff += length;

            return diff - length / 2;
        }

        public IChromosome GetSample()
        {
            if (PrecedenceMatrix == null) throw new InvalidOperationException("Precedence matrix is not inicialised yet.");

            var length = PrecedenceMatrix.GetLength(0);
            var precedences = new double[length];

            for (int i = 0; i < length; i++)
            {
                for (int j = 0; j < length; j++)
                {
                    precedences[i] += PrecedenceMatrix[i, j];
                }
            }

            var result = new PermutationChromosome(new int[length]);
            return result;
        }

    }
}
