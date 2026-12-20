using Pea.Archive;
using Pea.Fitness;
using Pea.Population;
using System.Diagnostics;

namespace Pea.StopCriteria.Implementation
{
    internal class AndStopCriteria : IStopCriteria
    {
        public IStopCriteria Criteria1 { get; }
        public IStopCriteria Criteria2 { get; }

        public AndStopCriteria(IStopCriteria criteria1, IStopCriteria criteria2)
        {
            Debug.Assert(criteria1 != null, "criteria1 is null");
            Debug.Assert(criteria2 != null, "criteria2 is null");

            Criteria1 = criteria1;
            Criteria2 = criteria2;
        }

        public StopDecision MakeDecision(IPopulation population, IArchive archive, IFitnessComparer fitnessComparer)
        {
            var decision1 = Criteria1.MakeDecision(population, archive, fitnessComparer);
            var decision2 = Criteria2.MakeDecision(population, archive, fitnessComparer);

            var decision = new StopDecision(decision1.MustStop && decision2.MustStop);
            decision.Reasons.AddRange(decision1.Reasons);
            decision.Reasons.AddRange(decision2.Reasons);

            return decision;
        }
    }
}
