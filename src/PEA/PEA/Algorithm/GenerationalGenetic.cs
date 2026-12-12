using Pea.Algorithm.Implementation;
using Pea.Archive;
using Pea.Archive.Implementation;
using Pea.Configuration.Implementation;
using Pea.Entity;
using Pea.Fitness;
using Pea.Population.Replacement;
using Pea.Population.Selection;
using Pea.Rnd;
using Pea.StopCriteria;
using System;
using System.Collections.Generic;

namespace Pea.Algorithm
{
	public class GenerationalGenetic : IAlgorithmFactory
	{
		public IAlgorithm GetAlgorithm(ParameterSet parameters, IProvider<IEntityCreator> entityCreators, Action<IEntityList> mergeToBests, Func<StopDecision> makeStopDecision)
		{
			return new GenerationalGeneticAlgorithm(parameters, entityCreators, mergeToBests, makeStopDecision);
		}

        public IArchive CreateArchive(IFitnessComparer fitnessComparer)
        {
            return new UnboundedArchive(fitnessComparer);
        }

        public IEnumerable<PeaSettingsNamedValue> GetParameters()
		{
			return new List<PeaSettingsNamedValue>(3)
			{
				new PeaSettingsNamedValue(Population.ParameterNames.TournamentSize, 4),
				new PeaSettingsNamedValue(Engine.ParameterNames.EvaluatorsCount, 8),
				new PeaSettingsNamedValue(ParameterNames.SelectionRate, 0.2)
			};
		}

		public IList<Type> GetReinsertions()
		{
			return new List<Type>(1)
			{
				typeof(ReinsertAll)
			};
		}

		public IList<Type> GetSelections()
		{
			return new List<Type>(1)
			{
				typeof(TournamentSelection)
			};
		}
	}
}
