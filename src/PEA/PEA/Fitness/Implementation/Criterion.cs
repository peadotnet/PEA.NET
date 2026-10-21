using System;

namespace Pea.Fitness.Implementation
{
    internal abstract class Criterion
    {
        public abstract int Compare(ReadOnlySpan<double> x, ReadOnlySpan<double> y);

        internal abstract bool AreEquivalent(ReadOnlySpan<double> x, ReadOnlySpan<double> y);

        internal abstract int MaxIndex { get; }

        internal static bool AllAreEquivalent(ReadOnlySpan<double> x, ReadOnlySpan<double> y, Criterion[] members)
        {
            for (int i = 0; i < members.Length; i++)
            {
                if (!members[i].AreEquivalent(x, y)) return false;
            }

            return true;
        }
    }
}
