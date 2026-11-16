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
        public void GivenLethalEntities_WhenTheAlgorithmEvaluates_ThenOnlyTheViableOnesComeBackInOrder()
        {
            var first = new PlainEntity();
            var second = new PlainEntity();
            var third = new PlainEntity();
            var lethal = LethalEntity();
            var evaluate = CallbackGivenToTheAlgorithm(entities => entities);

            var viable = evaluate(ListOf(first, lethal, second, third));

            viable.Members().Should().Equal(first, second, third);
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

        private static EvaluationDelegate CallbackGivenToTheAlgorithm(EvaluationDelegate evaluator)
        {
            var algorithm = new CapturingAlgorithm();
            EngineWith(algorithm).SetEvaluationCallback(evaluator);
            return algorithm.Callback;
        }

        private static IslandEngine EngineWith(IAlgorithm algorithm) =>
            new IslandEngine(null!, null!, new ParameterSet()) { Algorithm = algorithm };

        private static EntityList ListOf(params EntityBase[] entities) => new EntityList(entities);

        private static PlainEntity LethalEntity() => new PlainEntity { IsLethal = true };

        private sealed class CapturingAlgorithm : IAlgorithm
        {
            public EvaluationDelegate Callback { get; private set; } = null!;

            public IPopulation Population => throw new NotSupportedException();
            public IStopCriteria StopCriteria { get; set; } = null!;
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
