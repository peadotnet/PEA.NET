using System;
using Pea.Algorithm;
using Pea.Archive;
using Pea.Entity;
using Pea.Evaluation;
using Pea.Fitness;
using Pea.Population;
using Pea.Restart;
using Pea.Rnd;
using Pea.StopCriteria;

namespace Pea.Tests.TestInfrastructure
{
    internal sealed class StubAlgorithm : IAlgorithm
    {
        public IPopulation Population { get; set; } = TestPopulations.Of(TestEntities.WithFitness(1.0));
        public IProvider<IEntityCreator> EntityCreators { get; } = new SimpleProvider<IEntityCreator>().Add(new NoEntityCreator(), 1.0);
        public IProvider<ISelection> Selections { get; set; } = null!;
        public IEntityCrossover EntityCrossover { get; set; } = null!;
        public IEntityMutation EntityMutation { get; set; } = null!;
        public IFitnessComparer FitnessComparer { get; set; } = TestComparers.AllMaximized(1);
        public IProvider<IReplacement> Replacements { get; set; } = null!;

        public Action OnInitPopulation { get; set; } = () => { };

        public void SetEvaluationCallback(EvaluationDelegate evaluationCallback)
        {
        }

        public void InitPopulation(EntityList? entityList = null) => OnInitPopulation();

        public StopDecision RunOnce() => new StopDecision(false);
    }

    internal sealed class NoEntityCreator : IEntityCreator
    {
        public EntityBase CreateEntity() => null!;

        public void Init(IEvaluationInitData initData)
        {
        }
    }

    internal sealed class RecordingStopCriteria : IStopCriteria
    {
        private readonly StopDecision _decision;

        public RecordingStopCriteria(StopDecision decision)
        {
            _decision = decision;
        }

        public IPopulation? SeenPopulation { get; private set; }
        public IArchive? SeenArchive { get; private set; }
        public IFitnessComparer? SeenComparer { get; private set; }

        public StopDecision MakeDecision(IPopulation population, IArchive archive, IFitnessComparer fitnessComparer)
        {
            SeenPopulation = population;
            SeenArchive = archive;
            SeenComparer = fitnessComparer;
            return _decision;
        }
    }

    internal sealed class AlwaysRestartingStrategy : IRestartStrategy
    {
        public IArchive? ArchiveSeenByTheDecision { get; private set; }
        public IArchive? ArchiveSeenByTheSurvivorChoice { get; private set; }

        public bool ShouldRestart(int iteration, IPopulation population, IArchive archive)
        {
            ArchiveSeenByTheDecision = archive;
            return true;
        }

        public EntityList GetRemainingEntities(IPopulation population, IArchive archive)
        {
            ArchiveSeenByTheSurvivorChoice = archive;
            return new EntityList(0);
        }
    }
}
