using Pea.Chromosome;
using Pea.Fitness;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Pea.Entity
{
    public class EntityBase
    {
        public MultiKey OriginIslandKey { get; set; }
        public IDictionary<string, IChromosome> Chromosomes { get; set; }


        private double[]? _fitness;
        internal ReadOnlySpan<double> FitnessValues => _fitness;

        public IFitness Fitness { get; private set; }

        public bool IsLethal { get; internal set; }

        internal Dictionary<string, string> LastCrossOvers { get; set; } = new Dictionary<string, string>(2);
        internal Dictionary<string, string> LastMutations { get; set; } = new Dictionary<string, string>(1);

        public int TournamentWinner { get; internal set; }
        public int TournamentLoser { get; internal set; }

        internal int IndexInList { get; set; }
        internal int IndexInPopulation { get; set; }

        public EntityBase(int chromosomesCount)
		{
            Chromosomes = new Dictionary<string, IChromosome>(chromosomesCount);
        }

        internal Span<double> PrepareFitness(int length)
        {
            Debug.Assert(length > 0);
            Debug.Assert(_fitness == null || length == _fitness.Length);

            if (_fitness == null) _fitness = new double[length];

            for (int i = 0; i < length; i++)
            {
                _fitness[i] = double.NaN;
            }

            return new Span<double>(_fitness);
        }

        public virtual EntityBase Clone(bool cloneChromosomes)
        {
            var clone = (EntityBase)Activator.CreateInstance(GetType());
            clone.IndexInList = IndexInList;
            clone.IndexInPopulation = IndexInPopulation;
            clone.OriginIslandKey = OriginIslandKey;

            if (cloneChromosomes)
            {
                foreach (var key in Chromosomes.Keys)
                {
                    clone.Chromosomes.Add(key, Chromosomes[key].DeepClone());
                }
            }

            return clone;
        }

        public void SetFitness(IFitness fitness)
		{
            fitness.Entity = this;
            this.Fitness = fitness;

            if (_fitness == null) _fitness = new double[fitness.Value.Count];

            for (int i = 0; i < fitness.Value.Count; i++)
            {
                _fitness[i] = fitness.Value[i];
            }

            TournamentWinner = 0;
            TournamentLoser = 0;

            IsLethal = fitness.IsLethal();
		}
    }
}
