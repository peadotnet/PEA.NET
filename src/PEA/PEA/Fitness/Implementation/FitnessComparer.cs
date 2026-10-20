using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace Pea.Fitness.Implementation
{
    internal sealed class FitnessComparer
    {
        internal bool IsMultiObjective { get; }
        internal int FitnessLength { get; }

        private readonly Criterion[] _levels;

        public FitnessComparer(params TotalCriterion[] levels)
        { 
            Debug.Assert(levels != null);
            Debug.Assert(levels.Length > 0);

            _levels = levels;
            FitnessLength = _levels.Max(l => l.MaxIndex) + 1;
        }

        public FitnessComparer(TotalCriterion[] leadingLevels, Pareto lastLevel)
        {
            Debug.Assert(leadingLevels != null);
            Debug.Assert(leadingLevels.Length > 0);
            Debug.Assert(lastLevel != null);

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
            for (int i = 0; i < _levels.Length; i++)
            {
                if (!_levels[i].AreEquivalent(x, y)) return false;
            }

            return true;
        }
    }
}
