using System;
using System.Diagnostics;
using System.Linq;

namespace Pea.Fitness.Implementation
{
    internal sealed class Lex : TotalCriterion
    {
        internal override int MaxIndex { get; }

        private TotalCriterion[] _levels;

        internal Lex(params TotalCriterion[] levels)
        {
            Debug.Assert(levels != null);
            Debug.Assert(levels.Length > 0);
            Debug.Assert(!levels.Any(l => l == null));

            _levels = levels;
            MaxIndex = levels.Max(l => l.MaxIndex);
        }

        public override int Compare(ReadOnlySpan<double> x, ReadOnlySpan<double> y)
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

        internal override bool AreEquivalent(ReadOnlySpan<double> x, ReadOnlySpan<double> y)
        {
            for (int i = 0; i < _levels.Length; i++)
            {
                if (!_levels[i].AreEquivalent(x, y)) return false;
            }

            return true;
        }
    }
}
