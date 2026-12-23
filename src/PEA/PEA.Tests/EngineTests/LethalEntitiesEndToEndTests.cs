using System;
using System.Threading.Tasks;
using FluentAssertions;
using Pea.Archive;
using Pea.Chromosome.Implementation.Permutation;
using Pea.Configuration;
using Pea.Configuration.Implementation;
using Pea.Configuration.Scenarios;
using Pea.Engine;
using Pea.Entity;
using Pea.Evaluation;
using Pea.Population;
using Pea.Restart;
using Pea.Rnd;
using Pea.Tests.AlgorithmTests;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.EngineTests
{
    public class LethalEntitiesEndToEndTests
    {
        private const string SubProblemKey = "TSP";
        private const int CityCount = 10;
        private const int ScenarioPopulationSize = CityCount * 10;

        [Fact]
        public async Task GivenEvaluationRejectingSomeEntities_WhenRunning_ThenThePopulationHoldsNoLethalEntity()
        {
            var runner = new IslandLocalRunner();

            await runner.Run(SettingsEvaluatedBy<OddFirstGeneIsLethalEvaluation>(), new TestInitData());

            var engine = (IslandEngine)runner.Engine;
            engine.Algorithm.Population.Members().Should().NotBeEmpty().And.OnlyContain(entity => !entity.IsLethal);
        }

        [Fact]
        public async Task GivenEvaluationRejectingSomeEntities_WhenRunning_ThenTheBestsHoldNoLethalEntity()
        {
            var result = await new IslandLocalRunner().Run(SettingsEvaluatedBy<OddFirstGeneIsLethalEvaluation>(), new TestInitData());

            result.BestSolutions.Should().NotBeEmpty().And.OnlyContain(entity => !entity.IsLethal);
        }

        [Fact]
        public async Task GivenEvaluationRejectingEveryEntity_WhenRunning_ThenTheStopReasonMentionsLethalEntities()
        {
            var result = await new IslandLocalRunner().Run(SettingsEvaluatedBy<EveryEntityIsLethalEvaluation>(), new TestInitData());

            result.BestSolutions.Should().BeEmpty();
            result.StopReasons.Should().ContainSingle().Which.Should().Contain("lethal");
        }

        [Fact]
        public async Task GivenEveryEntityLethalWhenRestarting_WhenRunning_ThenTheStopReasonMentionsLethalEntities()
        {
            var settings = SettingsEvaluatedBy<LethalAfterInitializationEvaluation>(new RestartAtSecondIteration());

            var result = await new IslandLocalRunner().Run(settings, new TestInitData());

            result.StopReasons.Should().ContainSingle().Which.Should().Contain("lethal");
        }

        private static PeaSettings SettingsEvaluatedBy<TEvaluation>(IRestartStrategy? restartStrategy = null) where TEvaluation : EvaluationBase
        {
            var builder = new PeaSettingsBuilder();
            builder.WithRandom<FastRandom>().WithSeed(20250421);
            builder.AddSubProblem(SubProblemKey, new TravelingSalesman(CityCount));
            builder.WithEntityType<PlainEntity>().WithEvaluation<TEvaluation>();
            builder.SetParameter(Algorithm.ParameterNames.PopulationInitTimeout, 1000);
            if (restartStrategy != null) builder.WithRestartStrategy(restartStrategy);
            builder.StopWhen(s => s.IterationsReached(300));
            return builder.Build();
        }

        public class OddFirstGeneIsLethalEvaluation : EvaluationBase
        {
            private const double FitnessBeatingEveryViableEntity = 1000.0;

            public OddFirstGeneIsLethalEvaluation(ParameterSet parameters) : base(parameters)
            {
            }

            public override void Init(IEvaluationInitData initData)
            {
            }

            protected override bool TryEvaluate(EntityBase entity, Span<double> fitness)
            {
                var genes = ((PermutationChromosome)entity.Chromosomes[SubProblemKey]).Genes;
                var isLethal = genes[0] % 2 == 1;
                fitness[0] = isLethal ? FitnessBeatingEveryViableEntity : -Disorder(genes);
                return !isLethal;
            }

            private static double Disorder(int[] genes)
            {
                var disorder = 0.0;
                for (int i = 0; i < genes.Length; i++)
                {
                    disorder += Math.Abs(genes[i] - i);
                }
                return disorder;
            }
        }

        public class EveryEntityIsLethalEvaluation : EvaluationBase
        {
            public EveryEntityIsLethalEvaluation(ParameterSet parameters) : base(parameters)
            {
            }

            public override void Init(IEvaluationInitData initData)
            {
            }

            protected override bool TryEvaluate(EntityBase entity, Span<double> fitness) => false;
        }

        public class LethalAfterInitializationEvaluation : EvaluationBase
        {
            private int _evaluatedCount;

            public LethalAfterInitializationEvaluation(ParameterSet parameters) : base(parameters)
            {
            }

            public override void Init(IEvaluationInitData initData)
            {
            }

            protected override bool TryEvaluate(EntityBase entity, Span<double> fitness)
            {
                fitness[0] = 1.0;
                return ++_evaluatedCount <= ScenarioPopulationSize;
            }
        }

        private sealed class RestartAtSecondIteration : IRestartStrategy
        {
            public bool ShouldRestart(int iteration, IPopulation population, IArchive archive) => iteration == 2;

            public EntityList GetRemainingEntities(IPopulation population, IArchive archive) => new EntityList(population.Members());
        }
    }
}
