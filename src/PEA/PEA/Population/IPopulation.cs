using Pea.Entity;
using Pea.Util.Statistics;
using System.Collections.Generic;

namespace Pea.Population
{
    public interface IPopulation : IEntityList
    {
        IList<EntityBase> Bests { get; set; }
        int MaxNumberOfEntities { get; set; }
        int MinNumberOfEntities { get; set; }
        IStatisticsArray FitnessStatistics { get; }
        void AddRange(IEntityList entityList);
        void Remove(EntityBase entity);
        void Replace(EntityBase entity);
        void Sort(IComparer<EntityBase> comparer);
        IPopulation CloneEmpty();
    }
}
