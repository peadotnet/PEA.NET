using Pea.Entity;
using Pea.Population;
using Pea.Rnd;
using Pea.StopCriteria;
using System;

namespace Pea.Algorithm.Implementation
{
    public class GenerationalGeneticAlgorithm : GeneticAlgorithmBase
    {
        private const int MinParentCount = 2;

        public GenerationalGeneticAlgorithm(ParameterSet parameters, IProvider<IEntityCreator> entityCreators, IPopulation population,
            Action<IEntityList> mergeToBests, Func<StopDecision> makeStopDecision) : base(parameters, entityCreators, population, mergeToBests, makeStopDecision)
        {
        }

        public override StopDecision RunOnce()
        {
            var parentCount = Math.Max(MinParentCount, Population.MinNumberOfEntities);
            var offspringCount = Population.MaxNumberOfEntities;

            var nextGeneration = Population.CloneEmpty();
            var parents = SelectParents(Population, parentCount);
            var offspring = Crossover(parents, offspringCount);
            var mutated = Mutate(offspring);
            var evaluated = Evaluate(mutated);
            var inserted = Reinsert(nextGeneration, evaluated, parents, Population);
            Population = nextGeneration;
            MergeToBests(inserted);
            return MakeStopDecision();
        }
    }
}
