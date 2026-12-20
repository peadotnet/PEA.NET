using System;
using FluentAssertions;
using Pea.Algorithm;
using Pea.Engine;
using Pea.Entity;
using Pea.Fitness;
using Pea.Population;
using Pea.Rnd;
using Pea.StopCriteria;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.EngineTests
{
    public class IslandEngineEvaluationTests
    {
        [Fact]
        public void GivenLethalEntities_WhenTheAlgorithmEvaluates_ThenOnlyTheViableOnesComeBack()
        {
            var first = new PlainEntity();
            var second = new PlainEntity();
            var third = new PlainEntity();
            var lethal = LethalEntity();
            var evaluate = CallbackGivenToTheAlgorithm(entities => entities);

            var viable = evaluate(ListOf(first, lethal, second, third));

            viable.Members().Should().HaveCount(3).And.Contain(new[] { first, second, third });
        }

        [Fact]
        public void GivenLethalEntity_WhenTheAlgorithmEvaluates_ThenTheEvaluatedListItselfComesBack()
        {
            var evaluated = ListOf(new PlainEntity(), LethalEntity());
            var evaluate = CallbackGivenToTheAlgorithm(entities => evaluated);

            var viable = evaluate(ListOf(new PlainEntity()));

            viable.Should().BeSameAs(evaluated);
        }

        [Fact]
        public void GivenOnlyLethalEntities_WhenTheAlgorithmEvaluates_ThenNothingComesBack()
        {
            var evaluate = CallbackGivenToTheAlgorithm(entities => entities);

            var viable = evaluate(ListOf(LethalEntity(), LethalEntity()));

            viable.Count.Should().Be(0);
        }

        [Fact]
        public void GivenEvaluatorReturningAnotherList_WhenTheAlgorithmEvaluates_ThenThatListIsFiltered()
        {
            var evaluatedCopy = new PlainEntity();
            var evaluate = CallbackGivenToTheAlgorithm(entities => ListOf(evaluatedCopy, LethalEntity()));

            var viable = evaluate(ListOf(new PlainEntity(), new PlainEntity()));

            viable.Members().Should().Equal(evaluatedCopy);
        }

        [Fact]
        public void GivenEntityLethalFromAnEarlierEvaluation_WhenItBecomesViable_ThenItComesBack()
        {
            var entity = LethalEntity();
            var evaluate = CallbackGivenToTheAlgorithm(entities =>
            {
                entities[0].IsLethal = false;
                return entities;
            });

            var viable = evaluate(ListOf(entity));

            viable.Members().Should().Equal(entity);
        }

        [Fact]
        public void GivenNoEvaluator_WhenSettingTheCallback_ThenArgumentNullExceptionIsThrown()
        {
            var engine = EngineWith(new CapturingAlgorithm());

            Action set = () => engine.SetEvaluationCallback(null!);

            set.Should().Throw<ArgumentNullException>();
        }

        [Fact]
        public void GivenTwoBatches_WhenTheAlgorithmEvaluates_ThenTheEngineCountsEveryEntity()
        {
            var algorithm = new CapturingAlgorithm();
            var engine = EngineWith(algorithm);
            engine.SetEvaluationCallback(entities => entities);

            algorithm.Callback(ListOf(new PlainEntity(), new PlainEntity(), new PlainEntity()));
            algorithm.Callback(ListOf(new PlainEntity(), new PlainEntity()));

            engine.EvaluatedEntityCount.Should().Be(5);
        }

        [Fact]
        public void GivenLethalEntity_WhenTheAlgorithmEvaluates_ThenItIsCountedToo()
        {
            var algorithm = new CapturingAlgorithm();
            var engine = EngineWith(algorithm);
            engine.SetEvaluationCallback(entities => entities);

            algorithm.Callback(ListOf(new PlainEntity(), LethalEntity()));

            engine.EvaluatedEntityCount.Should().Be(2);
        }

        [Fact]
        public void GivenEvaluatorReturningAShorterList_WhenTheAlgorithmEvaluates_ThenTheBatchSentIsCounted()
        {
            var algorithm = new CapturingAlgorithm();
            var engine = EngineWith(algorithm);
            engine.SetEvaluationCallback(entities => ListOf(new PlainEntity()));

            algorithm.Callback(ListOf(new PlainEntity(), new PlainEntity(), new PlainEntity()));

            engine.EvaluatedEntityCount.Should().Be(3);
        }

        private static EvaluationDelegate CallbackGivenToTheAlgorithm(EvaluationDelegate evaluator)
        {
            var algorithm = new CapturingAlgorithm();
            EngineWith(algorithm).SetEvaluationCallback(evaluator);
            return algorithm.Callback;
        }

        private static IslandEngine EngineWith(IAlgorithm algorithm) =>
            new IslandEngine(null!, null!, new ParameterSet()) { Algorithm = algorithm };

        [Fact]
        public void GivenALethalEntityInEveryBatch_WhenTheAlgorithmEvaluatesRepeatedly_ThenTheFilterAllocatesNothing()
        {
            var lethal = LethalEntity();
            var batch = ListOf(new PlainEntity(), new PlainEntity());
            var evaluate = CallbackGivenToTheAlgorithm(entities => entities);
            EvaluateBatchesWithOneLethal(evaluate, batch, lethal, WarmUpBatches);

            var before = GC.GetAllocatedBytesForCurrentThread();
            EvaluateBatchesWithOneLethal(evaluate, batch, lethal, MeasuredBatches);
            var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

            allocated.Should().Be(0);
        }

        private const int WarmUpBatches = 1000;
        private const int MeasuredBatches = 100;

        private static void EvaluateBatchesWithOneLethal(EvaluationDelegate evaluate, EntityList batch, EntityBase lethal, int count)
        {
            for (int i = 0; i < count; i++)
            {
                batch.Add(lethal);
                evaluate(batch);
            }
        }

        private static EntityList ListOf(params EntityBase[] entities) => new EntityList(entities);

        private static PlainEntity LethalEntity() => new PlainEntity { IsLethal = true };

        private sealed class CapturingAlgorithm : IAlgorithm
        {
            public EvaluationDelegate Callback { get; private set; } = null!;

            public IPopulation Population => throw new NotSupportedException();
            public IProvider<IEntityCreator> EntityCreators => throw new NotSupportedException();
            public IProvider<ISelection> Selections { get; set; } = null!;
            public IEntityCrossover EntityCrossover { get; set; } = null!;
            public IEntityMutation EntityMutation { get; set; } = null!;
            public IFitnessComparer FitnessComparer { get; set; } = null!;
            public IProvider<IReplacement> Replacements { get; set; } = null!;

            public void SetEvaluationCallback(EvaluationDelegate evaluationCallback) => Callback = evaluationCallback;
            public void InitPopulation(EntityList? entityList = null) => throw new NotSupportedException();
            public StopDecision RunOnce() => throw new NotSupportedException();
        }
    }
}
