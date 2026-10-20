using System;
using System.Diagnostics;
using System.Linq;

namespace Pea.Fitness.Implementation
{
    internal sealed class Pareto : Criterion
    {
        internal override int MaxIndex { get; }

        private TotalCriterion[] _members;

        internal Pareto(params TotalCriterion[] members)
        {
            Debug.Assert(members != null);
            Debug.Assert(members.Length > 1);
            Debug.Assert(!members.Any(m => m == null));

            _members = members;
            MaxIndex = members.Max(l => l.MaxIndex);
        }

        public override int Compare(ReadOnlySpan<double> x, ReadOnlySpan<double> y)
        {
            int hasBetter = 0;
            int hasWorse = 0;

            for (int i = 0; i < _members.Length; i++)
            {
                var relation = _members[i].Compare(x, y);

                if (relation > 0) hasBetter = 1;
                if (relation < 0) hasWorse = -1;

                if (hasBetter == 1 && hasWorse == -1) break;
            }

            int result = hasBetter + hasWorse;
            return result;
        }

        internal override bool AreEquivalent(ReadOnlySpan<double> x, ReadOnlySpan<double> y)
        {
            for (int i = 0; i < _members.Length; i++)
            {
                if (!_members[i].AreEquivalent(x, y)) return false;
            }

            return true;
        }
    }
}
