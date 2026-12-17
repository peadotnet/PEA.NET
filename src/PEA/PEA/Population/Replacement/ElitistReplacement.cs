using Pea.Entity;
using Pea.Fitness;
using Pea.Rnd;

namespace Pea.Population.Replacement
{
    public class ElitistReplacement : ReplacementBase
    {
        public ElitistReplacement(IRandom random, IFitnessComparer fitnessComparer, ParameterSet parameters)
            : base(random, fitnessComparer, parameters)
        {
        }

        public override IEntityList Replace(IPopulation targetPopulation, IEntityList offspring, IEntityList parents, IPopulation sourcePopulation)
        {
            AddEntitiesToPopulation(targetPopulation, offspring);
            if (sourcePopulation.Count == 0) return offspring;

            var elite = FindBest(sourcePopulation);
            KeepElite(targetPopulation, elite);
            return offspring;
        }

        private EntityBase FindBest(IEntityList entities)
        {
            var best = entities[0];
            for (int i = 1; i < entities.Count; i++)
            {
                if (FitnessComparer.Compare(best, entities[i]) > 0) best = entities[i];
            }
            return best;
        }

        private int FindWorstIndex(IEntityList entities)
        {
            var worstIndex = 0;
            for (int i = 1; i < entities.Count; i++)
            {
                if (FitnessComparer.Compare(entities[i], entities[worstIndex]) > 0) worstIndex = i;
            }
            return worstIndex;
        }

        private void KeepElite(IPopulation population, EntityBase elite)
        {
            if (population.Count < population.MaxNumberOfEntities)
            {
                population.Add(elite);
                return;
            }

            var worstIndex = FindWorstIndex(population);
            var worst = population[worstIndex];
            if (FitnessComparer.Compare(worst, elite) > 0) population.Replace(worstIndex, elite);
        }
    }
}
