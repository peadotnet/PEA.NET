using Pea.Entity;
using Pea.Population;
using Pea.Rnd;
using Pea.StopCriteria;
using System;

namespace Pea.Algorithm.Implementation
{
	public class GenerationalGeneticAlgorithm : GeneticAlgorithmBase
	{
		public GenerationalGeneticAlgorithm(ParameterSet parameters, IProvider<IEntityCreator> entityCreators, IPopulation population,
			Action<IEntityList> mergeToBests, Func<StopDecision> makeStopDecision) : base(parameters, entityCreators, population, mergeToBests, makeStopDecision)
		{
		}

		public override StopDecision RunOnce()
		{
			var populationSize = Parameters.GetInt(ParameterNames.PopulationSize);
			var selectionRate = Parameters.GetValue(ParameterNames.SelectionRate);
			var minEntityCount = Convert.ToInt32(selectionRate * populationSize);

			var nextGeneration = Population.CloneEmpty();
			var parents = SelectParents(Population, minEntityCount);
			var offspring = Crossover(parents, populationSize);
			var mutated = Mutate(offspring);
			var evaluated = Evaluate(mutated);
			var inserted = Reinsert(nextGeneration, evaluated, parents, Population);
			MergeToBests(inserted);
			return MakeStopDecision();
		}
	}
}
