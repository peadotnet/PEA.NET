using Pea.Entity;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Pea.Fitness.Implementation
{
    internal sealed class FitnessComparer : IFitnessComparer
    {
        public bool IsMultiObjective { get; }
        internal int FitnessLength { get; }

        private readonly Criterion[] _levels;

        public FitnessComparer(params TotalCriterion[] levels)
        { 
            Debug.Assert(levels != null);
            Debug.Assert(levels.Length > 0);
            Debug.Assert(!levels.Any(l => l == null));

            _levels = levels;
            FitnessLength = _levels.Max(l => l.MaxIndex) + 1;
        }

        public FitnessComparer(TotalCriterion[] leadingLevels, Pareto lastLevel)
        {
            Debug.Assert(leadingLevels != null);
            Debug.Assert(leadingLevels.Length > 0);
            Debug.Assert(lastLevel != null);
            Debug.Assert(!leadingLevels.Any(l => l == null));


            _levels = new Criterion[leadingLevels.Length + 1];
            Array.Copy(leadingLevels, _levels, leadingLevels.Length);
            _levels[_levels.Length - 1] = lastLevel;
            FitnessLength = _levels.Max(l => l.MaxIndex) + 1;
            IsMultiObjective = true;
        }

        public FitnessComparer(Pareto pareto)
        {
            Debug.Assert(pareto != null);
            _levels = new Criterion[] { pareto };
            FitnessLength = pareto.MaxIndex + 1;
            IsMultiObjective = true;
        }

        public int Compare(EntityBase x, EntityBase y)
        {
            return Compare(x.FitnessValues, y.FitnessValues);
        }

        public int Compare(ReadOnlySpan<double> x, ReadOnlySpan<double> y)
        {
            int result = 0;

            for (int i = 0; i < _levels.Length; i++)
            {
                result = _levels[i].Compare(x, y);
                if (result != 0)
                {
                    break;
                }
            }

            return result;
        }

        internal bool AreEquivalent(ReadOnlySpan<double> x, ReadOnlySpan<double> y)
        {
            return Criterion.AllAreEquivalent(x, y, _levels);
        }

        /// <inheritdoc/>
        public bool MergeToBests(IList<EntityBase> bests, EntityBase entity)
        {
            bool hasToBeAdded = true;

            for (int i = bests.Count - 1; i >= 0; i--)
            {
                if (AreEquivalent(bests[i].FitnessValues, entity.FitnessValues))
                {
                    hasToBeAdded = false;
                    break;
                }

                switch (Compare(bests[i], entity))
                {
                    case -1:
                        hasToBeAdded = false;
                        break;
                    case 1:
                        bests.RemoveAt(i);
                        break;
                }
            }

            if (hasToBeAdded)
            {
                bests.Add(entity);
            }

            return hasToBeAdded;
        }

        internal static FitnessComparer CreateAllMaximized(int length)
        {
            Debug.Assert(length > 0);

            if (length == 1)
            {
                return new FitnessComparer(new Objective(0));
            }
            else
            {
                var members = new TotalCriterion[length];
                for (int i = 0; i < length; i++)
                {
                    members[i] = new Objective(i);
                }
                return new FitnessComparer(new Pareto(members));
            }
        }
    }
}
