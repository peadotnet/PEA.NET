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
    public class SteadyState : IAlgorithmFactory
    {
        public IAlgorithm GetAlgorithm(ParameterSet parameters, IProvider<IEntityCreator> entityCreators, Action<IEntityList> mergeToBests, Func<StopDecision> makeStopDecision)
        {
            return new SimpleSteadyStateGeneticAlgorithm(parameters, entityCreators, mergeToBests, makeStopDecision);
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
                new PeaSettingsNamedValue(Engine.ParameterNames.EvaluatorsCount, 2),
                new PeaSettingsNamedValue(ParameterNames.SubCycleRunCount, 100000),
                new PeaSettingsNamedValue(Population.ParameterNames.ReductionRate, 0.9),
                new PeaSettingsNamedValue(ParameterNames.SelectionRate, 0.95)
            };
        }

        public IList<Type> GetReinsertions()
        {
            return new List<Type>(1)
            {
				typeof(ReplaceParentsOnlyWithBetter),
				//typeof(ReplaceWorstParentWithBestChildrenReinsertion)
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
