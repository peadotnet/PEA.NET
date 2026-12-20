using Pea.Entity;
using System.Collections.Generic;

namespace Pea
{
    public class PeaResult
    {
        public IList<string> StopReasons { get; }
        public IList<EntityBase> BestSolutions { get; }
        public long EvaluatedEntityCount { get; }

        public PeaResult(IList<string> stopReasons, IList<EntityBase> bestSolutions, long evaluatedEntityCount)
        {
            StopReasons = stopReasons;
            BestSolutions = bestSolutions;
            EvaluatedEntityCount = evaluatedEntityCount;
        }
    }
}
