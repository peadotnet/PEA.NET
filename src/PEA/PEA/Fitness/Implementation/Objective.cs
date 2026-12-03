using System;
using System.Diagnostics;

namespace Pea.Fitness.Implementation
{
    internal sealed class Objective : TotalCriterion
    {
        internal override int MaxIndex { get; }

        private readonly int _index;

        private readonly Goal _goal;

        private readonly double? _inversePrecision;

        internal Objective(int index, Goal goal = Goal.Maximize, double? precision = null)
        { 
            Debug.Assert(index >= 0);
            Debug.Assert(!precision.HasValue || (precision > 0 && double.IsFinite(precision.Value)));

            _index = index;
            MaxIndex = index;
            _goal = goal;
            _inversePrecision = precision.HasValue ? 1 / precision : null;
        }

        public override int Compare(ReadOnlySpan<double> x, ReadOnlySpan<double> y)
        {
            var xvalue = Quantize(x[_index]);
            var yvalue = Quantize(y[_index]);

            var result = xvalue.CompareTo(yvalue);

            return _goal == Goal.Minimize ? result : -result;
        }

        internal override bool AreEquivalent(ReadOnlySpan<double> x, ReadOnlySpan<double> y)
        {
            var xvalue = Quantize(x[_index]);
            var yvalue = Quantize(y[_index]);

            return xvalue.Equals(yvalue);
        }

        private double Quantize(double num)
        {
            return _inversePrecision.HasValue ? Math.Floor(num * _inversePrecision.Value + 0.5) : num;
        }
    }
}
