using Pea.Algorithm;
using Pea.Archive;
using Pea.Chromosome;
using Pea.Configuration.Implementation;
using Pea.Entity;
using Pea.Evaluation;
using Pea.Fitness;
using Pea.Migration;
using Pea.Population;
using Pea.Restart;
using Pea.Rnd;
using Pea.StopCriteria;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace Pea.Engine
{
    internal class IslandEngine : IEngine
    {
        private IAlgorithm? _algorithm;
        internal IAlgorithm Algorithm 
        { 
            get => _algorithm ?? throw new InvalidOperationException("The Algorithm is not set.");
            set => _algorithm = value;
        }

        private IArchive? _archive;
        internal IArchive Archive
        {
            get => _archive ?? throw new InvalidOperationException("The Archive is not set.");
            set => _archive = value;
        }

        private IDictionary<string, IList<IConflictDetector>>? _conflictDetectors;
        public IDictionary<string, IList<IConflictDetector>> ConflictDetectors
        {
            get => _conflictDetectors ?? throw new InvalidOperationException("The ConflictDetectors are not set.");
            set => _conflictDetectors = value;
        }

        private IReduction? _reduction;
        public IReduction Reduction
        {
            get => _reduction ?? throw new InvalidOperationException("The Reduction is not set.");
            set => _reduction = value;
        }

        private IStopCriteria? _stopCriteria;
        internal IStopCriteria StopCriteria
        {
            get => _stopCriteria ?? throw new InvalidOperationException("The StopCriteria is not set.");
            set => _stopCriteria = value;
        }

        public IRandom Random { get; }
        public PeaSettings Settings { get; }
        public ParameterSet Parameters { get; }

        internal IFitnessComparer FitnessComparer { get; }
        public int FitnessLength => FitnessComparer.FitnessLength;

        public IMigrationStrategy? MigrationStrategy { get; set; }

        private ReadOnlyCollection<EntityBase> _lastSnapshot = new ReadOnlyCollection<EntityBase>(new EntityBase[0]);

        public IRestartStrategy? RestartStrategy { get; set; }
        public LaunchTravelersDelegate? LaunchTravelers { get; set; }
        public int Iteration { get; set; } = 0;
        public long EvaluatedEntityCount { get; private set; }

        private bool _initialization = false;

        public event NewEntitiesMergedToBestDelegate? NewEntityMergedToBest;

        public IslandEngine(IRandom random, PeaSettings settings, ParameterSet parameters, IFitnessComparer fitnessComparer)
        {
            Random = random;
            Settings = settings;
            Parameters = parameters;
            FitnessComparer = fitnessComparer;
        }

        public void Init(IEvaluationInitData initData)
        {
            _initialization = true;
            initData.Build();
            InitConflictDetectors(initData);
            
            //TODO: Implement this in AlgorithmFactory
            InitEntityCreators(initData);
            Algorithm.InitPopulation();
            _initialization = false;
        }

        //TODO: Implement this in AlgorithmFactory
		private void InitEntityCreators(IEvaluationInitData initData)
		{
			foreach (var creator in Algorithm.EntityCreators)
			{
                creator.Init(initData);
			}
		}

		public void InitConflictDetectors(IEvaluationInitData initData)
        {
            foreach (var key in ConflictDetectors.Keys)
            {
                foreach (var detector in ConflictDetectors[key])
                {
                    detector.Init(initData);
                }
            }
        }

        public StopDecision RunOnce()
        {
            Iteration++;

            if (RestartStrategy != null && RestartStrategy.ShouldRestart(Iteration, Algorithm.Population, Archive))
            {
                _initialization = true;
                var remainingEntities = RestartStrategy.GetRemainingEntities(Algorithm.Population, Archive);
                Algorithm.InitPopulation(remainingEntities);
                _initialization = false;
            }

            if (Algorithm.Population.Count == 0) return new StopDecision(true, "The population is empty: creating the entities timed out or every entity was lethal.");

            return Algorithm.RunOnce();
        }

        internal StopDecision MakeStopDecision()
        {
            return StopCriteria.MakeDecision(Algorithm.Population, Archive, FitnessComparer);
        }

        public void Reduct()
		{
            Debug.WriteLine("Reduction of population...");
            Reduction.Reduct(Algorithm.Population);
            var timeString = DateTime.Now.ToString("HH:mm:ss.ffff");
            var stat = Algorithm.Population.FitnessStatistics.StatisticVariables[0];
            Debug.WriteLine($"{timeString} Mean: {stat.Mean}, Deviation: {stat.Deviation}");
        }

        internal void MergeToBests(IEntityList entities)
        {
            IEntityList travelers = new EntityList(entities.Count);
            bool anyMerged = false;
            for(int e = 0; e < entities.Count; e++)
            {
                bool merged = Archive.TryMerge(entities[e]);
                if (merged)
                {
                    travelers.Add(entities[e]);
                    var timeString = DateTime.Now.ToString("HH:mm:ss.ffff");
                    Debug.WriteLine(timeString + " " + entities[e].ToString());
                    var stat = Algorithm.Population.FitnessStatistics.StatisticVariables[0];
                    //Debug.WriteLine($"{timeString} Mean: {stat.Mean}, Deviation: {stat.Deviation}");
                    anyMerged = true;
                }
            }

            if (anyMerged) _lastSnapshot = Archive.Snapshot();

            if (!_initialization && anyMerged && NewEntityMergedToBest != null)
            {
                NewEntityMergedToBest(
                    new NewEntitiesMergedToBestEventArgs()
                    {
                        Iteration = Iteration,
                        EvaluatedEntityCount = EvaluatedEntityCount,
                        BestEntities = _lastSnapshot,
                        FitnessStatistics = Algorithm.Population.FitnessStatistics
                    });
            }

            if (LaunchTravelers != null && travelers.Count > 0)
            {
                LaunchTravelers(travelers, TravelerTypes.Best);
            }
        }

        public void TravelersArrived(IEntityList travelers)
        {
            //TODO: Migration replacement
            //foreach (var traveler in travelers)
            //{
            //    FitnessComparer.MergeToBests(Algorithm.Population.Bests, traveler);
            //}

            if (MigrationStrategy != null && MigrationStrategy.TravelerReceptionDecision(Algorithm.Population))
            {
                MigrationStrategy.InsertMigrants(Algorithm.Population, travelers);
            }
        }

        public IEvolutionStateReportData GetCurrentState()
        {
            return new NewEntitiesMergedToBestEventArgs()
            {
                Iteration = Iteration,
                EvaluatedEntityCount = EvaluatedEntityCount,
                BestEntities = _lastSnapshot,
                FitnessStatistics = Algorithm.Population.FitnessStatistics
            };
        }

        public void SetEvaluationCallback(EvaluationDelegate evaluationCallback)
        {
            if (evaluationCallback == null) throw new ArgumentNullException(nameof(evaluationCallback));

            Algorithm.SetEvaluationCallback(entities => EvaluateAndDropLethal(evaluationCallback, entities));
        }

        private IEntityList EvaluateAndDropLethal(EvaluationDelegate evaluationCallback, IEntityList entities)
        {
            EvaluatedEntityCount += entities.Count;
            var evaluated = evaluationCallback(entities);
            return DropLethal(evaluated);
        }

        private static IEntityList DropLethal(IEntityList entities)
        {
            for (int i = entities.Count - 1; i >= 0; i--)
            {
                if (entities[i].IsLethal) entities.RemoveAt(i);
            }

            return entities;
        }
    }
}
