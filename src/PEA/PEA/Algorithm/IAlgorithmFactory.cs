using Pea.Archive;
using Pea.Configuration.Implementation;
using Pea.Entity;
using Pea.Fitness;
using Pea.Rnd;
using Pea.StopCriteria;
using System;
using System.Collections.Generic;

namespace Pea.Algorithm
{
    public interface IAlgorithmFactory
    {
        IAlgorithm GetAlgorithm(ParameterSet parameters, IProvider<IEntityCreator> entityCreators, Action<IEntityList> mergeToBests, Func<StopDecision> makeStopDecision);
        IArchive CreateArchive(IFitnessComparer fitnessComparer);
        IList<Type> GetSelections();
        IList<Type> GetReinsertions();
        IEnumerable<PeaSettingsNamedValue> GetParameters();
    }
}
