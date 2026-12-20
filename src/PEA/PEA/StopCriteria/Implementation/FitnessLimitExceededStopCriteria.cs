using Pea.Archive;
using Pea.Fitness;
using Pea.Population;
using System;
using System.Diagnostics;
using System.Linq;

namespace Pea.StopCriteria.Implementation
{
    internal class FitnessLimitExceededStopCriteria : IStopCriteria
    {
        private readonly double[] _fitnessLimit;

        public ReadOnlySpan<double> FitnessLimit => _fitnessLimit;

        public FitnessLimitExceededStopCriteria(params double[] fitnessLimit)
        {
            Debug.Assert(fitnessLimit != null, "fitnessLimit is null");
            Debug.Assert(fitnessLimit.Length > 0, "fitnessLimit is empty");
            Debug.Assert(!fitnessLimit.Any(double.IsNaN), "fitnessLimit contains NaN");

            _fitnessLimit = fitnessLimit;
        }

        public StopDecision MakeDecision(IPopulation population, IArchive archive, IFitnessComparer fitnessComparer)
        {
            for (int i = 0; i < archive.Count; i++)
            {
                var bestEntity = archive[i];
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
