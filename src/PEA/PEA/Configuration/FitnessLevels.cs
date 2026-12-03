using Pea.Configuration.Implementation;
using Pea.Fitness;
using System.Linq;

namespace Pea.Configuration
{
    public sealed class FitnessLevels : FitnessDefinition
    {
        internal FitnessLevels(ObjectiveDescription[] levels) : base(levels, null)
        {
        }

        public FitnessLevels ThenSatisfyConstraints(int index) => NextLevel(index, Goal.Minimize, null);

        public FitnessLevels ThenMinimize(int index) => NextLevel(index, Goal.Minimize, null);

        public FitnessLevels ThenMaximize(int index) => NextLevel(index, Goal.Maximize, null);

        private FitnessLevels NextLevel(int index, Goal goal, double? precision)
        {
            FitnessBuilder.ValidateIndex(index);
            return new FitnessLevels(Levels.Append(new ObjectiveDescription(index, goal, precision)).ToArray());
        }

    }
}
