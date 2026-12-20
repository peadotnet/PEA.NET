using Pea.Archive;
using Pea.Fitness;
using Pea.Population;
using System.Diagnostics;

namespace Pea.StopCriteria.Implementation
{
    internal class IterationsReachedStopCriteria : IStopCriteria
    {
        public int Counter { get; private set; }

        public IterationsReachedStopCriteria(int counter) 
        {
            Debug.Assert(counter > 0, "counter must be greater than 0");

            Counter = counter;
        }

        public StopDecision MakeDecision(IPopulation population, IArchive archive, IFitnessComparer fitnessComparer)
        {
            Counter--;
            if (Counter < 1) return new StopDecision(true, "Countdown is finished.");
            return new StopDecision(false);
        }
    }
}
