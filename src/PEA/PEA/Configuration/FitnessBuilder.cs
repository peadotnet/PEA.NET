using Pea.Configuration.Implementation;
using Pea.Fitness;
using System;

namespace Pea.Configuration
{
    public sealed class FitnessBuilder
    {
        internal FitnessBuilder()
        {
        }

        public FitnessLevels SatisfyConstraints(int index) => FirstLevel(index, Goal.Minimize, null);

        public FitnessLevels Minimize(int index) => FirstLevel(index, Goal.Minimize, null);

        public FitnessLevels Maximize(int index) => FirstLevel(index, Goal.Maximize, null);

        private FitnessLevels FirstLevel(int index, Goal goal, double? precision)
        {
            ValidateIndex(index);
            var levels = new ObjectiveDescription[] { new ObjectiveDescription(index, goal, precision) };
            return new FitnessLevels(levels);
        }

        internal static void ValidateIndex(int index)
        {
            if (index < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Index must be greater than or equal to 0.");
            }
        }
    }
}
