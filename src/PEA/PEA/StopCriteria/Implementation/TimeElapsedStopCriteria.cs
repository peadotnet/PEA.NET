using Pea.Archive;
using Pea.Fitness;
using Pea.Population;
using System.Diagnostics;

namespace Pea.StopCriteria.Implementation
{
    internal class TimeOutStopCriteria : IStopCriteria
    {
        public int TimeoutMilliseconds { get; }
        public Stopwatch? StopWatch { get; private set; } = null;

        public TimeOutStopCriteria(int timeoutMilliseconds)
        {
            Debug.Assert(timeoutMilliseconds > 0, "timeoutMilliseconds must be greater than 0");

            TimeoutMilliseconds = timeoutMilliseconds;
        }

        public StopDecision MakeDecision(IPopulation population, IArchive archive, IFitnessComparer fitnessComparer)
        {
            if (StopWatch == null)
            {
                StopWatch = Stopwatch.StartNew();
                return new StopDecision(false);
            }

            if (StopWatch.ElapsedMilliseconds < TimeoutMilliseconds)
            {
                return new StopDecision(false);
            }

            StopWatch.Stop();
            return new StopDecision(true, "Time frame elapsed.");
        }
    }
}
