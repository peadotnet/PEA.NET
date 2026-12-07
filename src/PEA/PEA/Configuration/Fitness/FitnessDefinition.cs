using Pea.Configuration.Implementation;
using System.Linq;

namespace Pea.Configuration.Fitness
{
    public class FitnessDefinition
    {
        internal readonly ObjectiveDescription[] Levels;
        internal readonly ParetoMemberDescription[]? ParetoMembers;

        internal FitnessDefinition(ObjectiveDescription[] levels, ParetoMemberDescription[]? paretoMembers)
        {
            Levels = levels;
            ParetoMembers = paretoMembers;
        }

        internal FitnessDescription CreateDescription()
        {
            if (ParetoMembers != null && ParetoMembers.Length == 1)
            {
                return new FitnessDescription(Levels.Concat(ParetoMembers[0].Levels).ToArray());
            }
            return new FitnessDescription(Levels, ParetoMembers);
        }
    }
}
