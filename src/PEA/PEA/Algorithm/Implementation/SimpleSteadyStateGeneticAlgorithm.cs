using Pea.Entity;
using Pea.Population;
using Pea.Rnd;
using Pea.StopCriteria;
using System;

namespace Pea.Algorithm.Implementation
{
    public class SimpleSteadyStateGeneticAlgorithm : GeneticAlgorithmBase
    {
        public SimpleSteadyStateGeneticAlgorithm(ParameterSet parameters, IProvider<IEntityCreator> entityCreators, IPopulation population, Action<IEntityList> mergeToBests, Func<StopDecision> makeStopDecision) 
            : base(parameters, entityCreators, population, mergeToBests, makeStopDecision)
        {
        }

        public override StopDecision RunOnce()
        {
            var parents = SelectParents(Population, 2);
            var offspring = Crossover(parents, 2);
            var mutated = Mutate(offspring);
            var evaluated = Evaluate(mutated);
            var inserted = Reinsert(Population, evaluated, parents, Population);
            MergeToBests(inserted);
            return MakeStopDecision();
        }
    }
}
