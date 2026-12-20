using Pea.Archive;
using Pea.Entity;
using Pea.Population;

namespace Pea.Restart
{
    public interface IRestartStrategy
    {
        bool ShouldRestart(int iteration, IPopulation population, IArchive archive);

        EntityList GetRemainingEntities(IPopulation population, IArchive archive);
    }
}
