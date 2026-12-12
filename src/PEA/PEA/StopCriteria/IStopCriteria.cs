using Pea.Archive;
using Pea.Fitness;
using Pea.Population;

namespace Pea.StopCriteria
{
    public interface IStopCriteria
    {
        StopDecision MakeDecision(IPopulation population, IArchive archive, IFitnessComparer fitnessComparer);
    }
}
