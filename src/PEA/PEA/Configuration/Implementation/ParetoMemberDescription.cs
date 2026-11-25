using System.Diagnostics;
using System.Linq;

namespace Pea.Configuration.Implementation
{
    internal sealed class ParetoMemberDescription
    {
        public ObjectiveDescription[] Levels { get; }

        public ParetoMemberDescription(ObjectiveDescription[] levels)
        {
            Debug.Assert(levels != null);
            Debug.Assert(levels.Length > 0);
            Debug.Assert(!levels.Any(l => l == null));

            Levels = levels;
        }
    }
}
