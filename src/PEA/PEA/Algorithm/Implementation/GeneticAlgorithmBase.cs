using Pea.Entity;
using Pea.Population;
using Pea.Rnd;
using Pea.StopCriteria;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Pea.Algorithm.Implementation
{
    public abstract class GeneticAlgorithmBase : IGeneticAlgorithm
    {
        private IEntityCrossover? _entityCrossover;
        public IEntityCrossover EntityCrossover
        {
            get => _entityCrossover ?? throw new InvalidOperationException("The EntityCrossover is not set.");
            set => _entityCrossover = value;
        }

        private IEntityMutation? _entityMutation;
        public IEntityMutation EntityMutation
        {
            get => _entityMutation ?? throw new InvalidOperationException("The EntityMutation is not set.");
            set => _entityMutation = value;
        }

        private IProvider<IReplacement>? _replacements;
        public IProvider<IReplacement> Replacements
        {
            get => _replacements ?? throw new InvalidOperationException("The Replacements is not set.");
            set => _replacements = value;
        }

        private IProvider<ISelection>? _selections;
        public IProvider<ISelection> Selections
        {
            get => _selections ?? throw new InvalidOperationException("The Selections is not set.");
            set => _selections = value;
        }

        public IPopulation Population { get; protected set; }
        protected ParameterSet Parameters { get; } = new ParameterSet();
        public IProvider<IEntityCreator> EntityCreators { get; }

        private Action<IEntityList> _mergeToBests;
        private readonly Func<StopDecision> _makeStopDecision;

        protected GeneticAlgorithmBase(ParameterSet parameters, IProvider<IEntityCreator> entityCreators,
            IPopulation population, Action<IEntityList> mergeToBests, Func<StopDecision> makeStopDecision)
        {
            Parameters = parameters;
            EntityCreators = entityCreators;
            Population = population;
            _mergeToBests = mergeToBests;
            _makeStopDecision = makeStopDecision;
        }

        public virtual void InitPopulation(EntityList? entityList = null)
        {
            var maxNumberOfEntities = Population.MaxNumberOfEntities;
            if (entityList == null) entityList = new EntityList(maxNumberOfEntities);

            Population.Clear();

            int timeOut = Parameters.GetInt(ParameterNames.PopulationInitTimeout);
            var cancellationSource = new CancellationTokenSource(timeOut);
            var ct = cancellationSource.Token;

            try
            {
                var task = new Task(() =>
                {
                    while (entityList.Count < maxNumberOfEntities)
                    {
                        var entity = CreateEntity();

                        if (entity != null) entityList.Add(entity);

                        if (ct.IsCancellationRequested) ct.ThrowIfCancellationRequested();
                    }
                });

                task.RunSynchronously();
            }
            catch (OperationCanceledException e)
            {
                System.Diagnostics.Debug.WriteLine($"{nameof(OperationCanceledException)} thrown with message: {e.Message}");
            }
            finally
            {
                cancellationSource.Dispose();
            }

            var evaluated = Evaluate(entityList);
            Population.AddRange(evaluated);

            MergeToBests(Population);
        }

        public abstract StopDecision RunOnce();

        private EvaluationDelegate? _evaluate;

        public void SetEvaluationCallback(EvaluationDelegate evaluationCallback)
        {
            _evaluate = evaluationCallback;
        }

        protected IEntityList Evaluate(IEntityList population)
        {
            if (population.Count == 0) return population;
            if (_evaluate == null) throw new InvalidOperationException("The evaluation callback is not set.");

            return _evaluate(population);
        }


        protected EntityBase CreateEntity()
        {
            var creator = EntityCreators.GetOne();
            var entity = creator.CreateEntity();
            return entity;
        }

        protected void MergeToBests(IEntityList entities)
        {
            if (_mergeToBests != null) _mergeToBests(entities);
        }

        protected StopDecision MakeStopDecision()
        {
            return _makeStopDecision();
        }

        protected IEntityList SelectParents(IEntityList entities, int count)
        {
            var selector = Selections.GetOne();
            var parents = selector.Select(entities, count);
            return parents;
        }

        protected IEntityList Crossover(IEntityList parents, int count)
        {
            var children = EntityCrossover.Cross(parents, count);
            return children;
        }

        protected IEntityList Mutate(IEntityList children)
        {
            EntityMutation.Mutate(children);
            return children;
        }

        protected IEntityList Reinsert(IPopulation targetPopulation, IEntityList offsprings, IEntityList parents, IPopulation sourcePopulation)
        {
            var replacement = Replacements.GetOne();
            return replacement.Replace(targetPopulation, offsprings, parents, sourcePopulation);
        }
    }
}