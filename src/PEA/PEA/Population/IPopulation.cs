using Pea.Entity;
using Pea.Util.Statistics;
using System.Collections.Generic;

namespace Pea.Population
{
    public interface IPopulation : IEntityList
    {
        int MaxNumberOfEntities { get; set; }
        int MinNumberOfEntities { get; set; }
        IStatisticsArray FitnessStatistics { get; }
        void AddRange(IEntityList entityList);
        void Remove(EntityBase entity);
        void Clear();
        void Replace(EntityBase entity);
        void Sort(IComparer<EntityBase> comparer);
        IPopulation CloneEmpty();
    }
}
