using Pea.Archive;
using Pea.Archive.Implementation;
using Pea.Configuration.Implementation;
using Pea.Entity;
using Pea.Fitness;
using Pea.Population;
using Pea.Population.Selection;
using Pea.Rnd;
using Pea.StopCriteria;
using System;
using System.Collections.Generic;

namespace Pea.Algorithm
{
    /// <summary>Creates an algorithm family: the algorithm, its population and the engine's archive.</summary>
    public abstract class AlgorithmFactory
    {
        private const int DefaultPopulationSize = 100;
        private const int DefaultEvaluatorsCount = 1;
        private const int DefaultTournamentSize = 4;
        private const double DefaultReductionRate = 0.9;

        /// <summary>The comparer of the island.</summary>
        protected IFitnessComparer FitnessComparer { get; }

        /// <summary>The parameters of the island.</summary>
        protected ParameterSet Parameters { get; }

        /// <summary>Stores the dependencies; reads no parameter, because the algorithm defaults are applied after construction.</summary>
        protected AlgorithmFactory(IFitnessComparer fitnessComparer, ParameterSet parameters)
        {
            FitnessComparer = fitnessComparer ?? throw new ArgumentNullException(nameof(fitnessComparer));
            Parameters = parameters ?? throw new ArgumentNullException(nameof(parameters));
        }

        /// <summary>Creates the algorithm on a new population.</summary>
        public IAlgorithm CreateAlgorithm(IProvider<IEntityCreator> entityCreators, Action<IEntityList> mergeToBests, Func<StopDecision> makeStopDecision)
        {
            var population = CreatePopulation();
            var algorithm = CreateAlgorithmCore(entityCreators, population, mergeToBests, makeStopDecision);
            algorithm.FitnessComparer = FitnessComparer;
            return algorithm;
        }

        /// <summary>Creates the algorithm of the family on the given population.</summary>
        protected abstract IAlgorithm CreateAlgorithmCore(IProvider<IEntityCreator> entityCreators, IPopulation population, Action<IEntityList> mergeToBests, Func<StopDecision> makeStopDecision);

        /// <summary>Creates the population the algorithm works on.</summary>
        protected virtual IPopulation CreatePopulation()
        {
            var maxNumberOfEntities = Parameters.GetInt(ParameterNames.PopulationSize);
            var minNumberOfEntities = Convert.ToInt32(Parameters.GetValue(ParameterNames.SelectionRate) * maxNumberOfEntities);
            return new FlatPopulation(FitnessComparer.FitnessLength, minNumberOfEntities, maxNumberOfEntities);
        }

        /// <summary>Creates the archive the engine keeps the best entities in.</summary>
        public virtual IArchive CreateArchive()
        {
            return new UnboundedArchive(FitnessComparer);
        }

        /// <summary>Gets the selection types of the family.</summary>
        public virtual IList<Type> GetSelections()
        {
            return new List<Type>(1)
            {
                typeof(TournamentSelection)
            };
        }

        /// <summary>Gets the reinsertion types of the family.</summary>
        public abstract IList<Type> GetReinsertions();

        /// <summary>Gets the common parameter defaults, then the defaults of the family, which override them.</summary>
        public IEnumerable<PeaSettingsNamedValue> GetParameters()
        {
            var parameters = new List<PeaSettingsNamedValue>
            {
                new PeaSettingsNamedValue(ParameterNames.PopulationSize, DefaultPopulationSize),
                new PeaSettingsNamedValue(Population.ParameterNames.TournamentSize, DefaultTournamentSize),
                new PeaSettingsNamedValue(Population.ParameterNames.ReductionRate, DefaultReductionRate),
                new PeaSettingsNamedValue(Engine.ParameterNames.EvaluatorsCount, DefaultEvaluatorsCount)
            };

            parameters.AddRange(GetParametersCore());
            return parameters;
        }

        /// <summary>Gets the parameter defaults of the family.</summary>
        protected abstract IEnumerable<PeaSettingsNamedValue> GetParametersCore();
    }
}
