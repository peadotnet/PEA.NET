using System;

namespace Pea.Fitness.Implementation
{
    internal abstract class Criterion
    {
        public abstract int Compare(ReadOnlySpan<double> x, ReadOnlySpan<double> y);   // 1 = y jobb, −1 = x jobb

        internal abstract bool AreEquivalent(ReadOnlySpan<double> x, ReadOnlySpan<double> y);

        internal abstract int MaxIndex { get; }
    }
}
