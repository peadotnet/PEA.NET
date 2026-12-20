using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Pea.Configuration;
using Pea.Configuration.Implementation;
using Pea.Configuration.Scenarios;
using Pea.Engine;
using Pea.Entity;
using Pea.Evaluation;
using Pea.Fitness;
using Pea.Rnd;
using Pea.Tests.AlgorithmTests;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.EngineTests
{
    public class IslandLocalRunnerTests
    {
        [Fact]
        public async Task GivenDescriptionOfTwoValues_WhenRunning_ThenTheEvaluationFillsTwoValues()
        {
            var settings = SettingsEvaluatedBy<LethalUnlessTwoValuesEvaluation>();
            settings.Fitness = new FitnessDescription(new[]
            {
                new ObjectiveDescription(0, Goal.Maximize, null),
                new ObjectiveDescription(1, Goal.Maximize, null),
            });

            var result = await new IslandLocalRunner().Run(settings, new TestInitData());

            result.BestSolutions.Select(entity => entity.FitnessValues.Length).Should().NotBeEmpty().And.OnlyContain(length => length == 2);
        }

        [Fact]
        public async Task GivenFinishedRun_WhenReadingTheResult_ThenItHoldsTheLastReportedBests()
        {
            var runner = new IslandLocalRunner();

            var result = await runner.Run(SettingsEvaluatedBy<TestEvaluation>(), new TestInitData());

            result.BestSolutions.Should().NotBeEmpty().And.Equal(runner.GetCurrentState().BestEntities);
        }

        private static PeaSettings SettingsEvaluatedBy<TEvaluation>() where TEvaluation : EvaluationBase
        {
            var builder = new PeaSettingsBuilder();
            builder.WithRandom<FastRandom>().WithSeed(20251128);
            builder.AddSubProblem("TSP", new TravelingSalesman(10));
            builder.WithEntityType<PlainEntity>().WithEvaluation<TEvaluation>();
            builder.SetParameter(Algorithm.ParameterNames.PopulationInitTimeout, 1000);
            builder.StopWhen(s => s.IterationsReached(10));
            return builder.Build();
        }

        public class LethalUnlessTwoValuesEvaluation : EvaluationBase
        {
            public LethalUnlessTwoValuesEvaluation(ParameterSet parameters) : base(parameters)
            {
            }

            public override void Init(IEvaluationInitData initData)
            {
            }

            protected override bool TryEvaluate(EntityBase entity, Span<double> fitness)
            {
                fitness.Fill(1.0);
                return fitness.Length == 2;
            }
        }
    }
}
