using Pea.Fitness;
using System.Diagnostics;

namespace Pea.Configuration.Implementation
{
    internal sealed class ObjectiveDescription
    {
        public int Index { get; }

        public Goal Goal { get; }

        public double? Precision { get; }

        public ObjectiveDescription(int index, Goal goal, double? precision)
        {
            Debug.Assert(index >= 0);
            Debug.Assert(!precision.HasValue || (double.IsFinite(precision.Value) && precision.Value > 0));

            Index = index;
            Goal = goal;
            Precision = precision;
        }
    }
}
