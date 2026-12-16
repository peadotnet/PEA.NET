using Pea.Algorithm.Implementation;
using Pea.Configuration.Implementation;
using Pea.Entity;
using Pea.Fitness;
using Pea.Population;
using Pea.Population.Replacement;
using Pea.Rnd;
using Pea.StopCriteria;
using System;
using System.Collections.Generic;

namespace Pea.Algorithm
{
	public class GenerationalGenetic : AlgorithmFactory
	{
        public GenerationalGenetic(IFitnessComparer fitnessComparer, ParameterSet parameters) : base(fitnessComparer, parameters)
        {
        }

        protected override IAlgorithm CreateAlgorithmCore(IProvider<IEntityCreator> entityCreators, IPopulation population, Action<IEntityList> mergeToBests, Func<StopDecision> makeStopDecision)
        {
            return new GenerationalGeneticAlgorithm(Parameters, entityCreators, population, mergeToBests, makeStopDecision);
        }

        protected override IEnumerable<PeaSettingsNamedValue> GetParametersCore()
		{
			return new List<PeaSettingsNamedValue>(3)
			{
				new PeaSettingsNamedValue(Engine.ParameterNames.EvaluatorsCount, 8),
				new PeaSettingsNamedValue(ParameterNames.SelectionRate, 0.2)
			};
		}

		public override IList<Type> GetReinsertions()
		{
			return new List<Type>(1)
			{
				typeof(ReinsertAll)
			};
		}
	}
}
