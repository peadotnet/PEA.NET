using Pea.Configuration.Implementation;

namespace Pea.Configuration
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
            return new FitnessDescription(Levels, ParetoMembers);
        }
    }
}
