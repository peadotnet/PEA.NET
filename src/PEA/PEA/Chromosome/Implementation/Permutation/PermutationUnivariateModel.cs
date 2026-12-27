using Pea.Rnd;
using Pea.Util;
using Pea.Util.Statistics;
using System;
using System.Collections.Generic;

namespace Pea.Chromosome.Implementation.Permutation
{
    public class PermutationUnivariateModel : PermutationOperatorBase, IProbabilisticModel
    {
        private RunningVariance[]? _variances;
        internal RunningVariance[] Variances
        {
            get => _variances ?? throw new InvalidOperationException("The probabilistic model is uninitialized.");
            private set => _variances = value;
        }

        protected PermutationUnivariateModel(IRandom random, IParameterSet parameterSet, IList<IConflictDetector>? conflictDetectors = null) 
            : base(random, parameterSet, conflictDetectors)
        {
        }

        public void Add(IChromosome chromosome)
        {
            var genes = ((PermutationChromosome)chromosome).Genes;
            int length = genes.Length;

            if (_variances == null) _variances = InitVariances(length);

            for (int i = 0; i < length; i++)
            {
                _variances[genes[i]].Add(i);
            }
        }

        private static RunningVariance[] InitVariances(int length)
        {
            var variances = new RunningVariance[length];
            for (int i = 0; i < length; i++)
            {
                variances[i] = new RunningVariance();
            }
            return variances;
        }

        public void Remove(IChromosome chromosome)
        {
            if (Variances == null) throw new InvalidOperationException("The probabilistic model is uninitialized.");

            var genes = ((PermutationChromosome)chromosome).Genes;
            int length = genes.Length;

            for (int i = 0; i < length; i++)
            {
                Variances[genes[i]].Remove(i);
            }
        }

        public void Learn(IList<IChromosome> chromosomes)
        {
            Variances = null;

            for (int i = 0; i < chromosomes.Count; i++)
            {
                Add(chromosomes[i]);
            }
        }

        public IChromosome GetSample()
        {
            //TODO: Unit tests!
            var length = Variances?.Length ?? 0;
            var positions = new List<PositionValuePair<double>>();

            for (int i = 0; i < length; i++)
            {
                var mean = Variances?[i].Mean ?? 0;
                var deviation = Variances?[i].Deviation ?? 0;

                var position = Random.GetGaussian(mean, deviation);
                positions.Add(new PositionValuePair<double>(position, i));
            }

            var quickSorter = new QuickSorter<PositionValuePair<double>>();
            quickSorter.Sort(positions, PositionValuePair<double>.ComparerByPosition.Instance, 0, length-1);

            var genes = new int[length];

            for (int i = 0; i < length; i++)
            {
                genes[i] = positions[i].Value;
            }

            return new PermutationChromosome(genes);
        }
    }
}
