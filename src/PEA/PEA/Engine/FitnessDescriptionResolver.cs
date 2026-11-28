using Pea.Configuration.Implementation;
using Pea.Fitness;
using System.Diagnostics;

namespace Pea.Engine
{
    internal static class FitnessDescriptionResolver
    {
        internal static FitnessDescription Resolve(PeaSettings settings, MultiKey populationScope)
        {
            Debug.Assert(settings != null);

            if (settings.Fitness != null) return settings.Fitness;

            return CreateDefaultDescription();
        }

        private static FitnessDescription CreateDefaultDescription()
        {
            var levels = new ObjectiveDescription[1];
            levels[0] = new ObjectiveDescription(0, Goal.Maximize, null);
            return new FitnessDescription(levels);
        }


    }
}
