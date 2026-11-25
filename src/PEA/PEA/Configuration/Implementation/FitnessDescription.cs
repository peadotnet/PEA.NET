using System;
using System.Diagnostics;
using System.Linq;

namespace Pea.Configuration.Implementation
{
    internal sealed class FitnessDescription
    {
        public ObjectiveDescription[] Levels { get; }

        public ParetoMemberDescription[] ParetoMembers { get; }

        public FitnessDescription(ObjectiveDescription[] levels, ParetoMemberDescription[]? paretoMembers = null)
        {
            var members = paretoMembers ?? Array.Empty<ParetoMemberDescription>();

            Debug.Assert(levels != null);
            Debug.Assert(levels.Length + members.Length > 0);
            Debug.Assert(!levels.Any(l => l == null));
            Debug.Assert(!members.Any(m => m == null));
            Debug.Assert(members.Length != 1);

            Levels = levels;
            ParetoMembers = members;
        }
    }
}
