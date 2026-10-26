using Pea.Fitness;
using Pea.Population;
using System;

namespace Pea.StopCriteria.Implementation
{
    public class FitnessLimitExceededStopCriteria : IStopCriteria
    {
        private readonly double[] _fitnessLimit;

        public ReadOnlySpan<double> FitnessLimit => _fitnessLimit;

        public FitnessLimitExceededStopCriteria(params double[] fitnessLimit)
        {
            _fitnessLimit = fitnessLimit;
        }

        public StopDecision MakeDecision(IPopulation population, IFitnessComparer fitnessComparer)
        {
            foreach (var bestEntity in population.Bests)
            {
                var exceed = fitnessComparer.Compare(FitnessLimit, bestEntity.FitnessValues);

                if (exceed == 1)
                {
                    return new StopDecision(true, "Fitness limit exceeded");
                }
            }

            return new StopDecision(false);
        }
    }
}
