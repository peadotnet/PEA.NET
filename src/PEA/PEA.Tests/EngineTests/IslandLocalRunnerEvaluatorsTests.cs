using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Pea.Chromosome.Implementation.Permutation;
using Pea.Configuration;
using Pea.Configuration.Implementation;
using Pea.Configuration.Scenarios;
using Pea.Engine;
using Pea.Entity;
using Pea.Evaluation;
using Pea.Rnd;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.EngineTests
{
    public class IslandLocalRunnerEvaluatorsTests
    {
        [Fact]
        public async Task GivenNoEvaluatorsCount_WhenRunning_ThenOneEvaluatorIsInitialised()
        {
            var data = new RecordingInitData();

            await new IslandLocalRunner().Run(Settings<CountingEvaluation>(), data);

            data.InitCount.Should().Be(1);
        }

        [Fact]
        public async Task GivenFourEvaluators_WhenRunning_ThenFourEvaluatorsAreInitialised()
        {
            var data = new RecordingInitData();

            await new IslandLocalRunner().Run(Settings<CountingEvaluation>(evaluatorsCount: 4), data);

            data.InitCount.Should().Be(4);
        }

        [Fact]
        public async Task GivenFourEvaluators_WhenRunning_ThenTheBestsEqualTheSingleEvaluatorRun()
        {
            var single = await new IslandLocalRunner().Run(Settings<CountingEvaluation>(evaluatorsCount: 1), new RecordingInitData());

            var parallel = await new IslandLocalRunner().Run(Settings<CountingEvaluation>(evaluatorsCount: 4), new RecordingInitData());

            Fingerprint(parallel.BestSolutions).Should().Equal(Fingerprint(single.BestSolutions));
        }

        [Fact]
        public async Task GivenFourEvaluators_WhenRunning_ThenEachEvaluatorRunsOnItsOwnThread()
        {
            var data = new RecordingInitData();

            await new IslandLocalRunner().Run(Settings<CountingEvaluation>(evaluatorsCount: 4), data);

            var threadsPerEvaluator = data.Usages.GroupBy(usage => usage.Evaluator).ToDictionary(group => group.Key, group => group.Select(usage => usage.Thread).Distinct().Count());
            threadsPerEvaluator.Keys.Should().BeEquivalentTo(new[] { 0, 1, 2, 3 });
            threadsPerEvaluator.Values.Should().OnlyContain(threads => threads == 1);
            data.Usages.Select(usage => usage.Thread).Distinct().Should().HaveCount(4);
        }

        [Fact]
        public async Task GivenZeroEvaluators_WhenRunning_ThenTheSettingsAreReportedOutOfRange()
        {
            Func<Task> run = () => new IslandLocalRunner().Run(Settings<CountingEvaluation>(evaluatorsCount: 0), new RecordingInitData());

            await run.Should().ThrowAsync<ArgumentOutOfRangeException>().WithParameterName("settings");
        }

        [Fact]
        public async Task GivenFourEvaluators_WhenTheRunEnds_ThenNoWorkerThreadIsAlive()
        {
            var data = new RecordingInitData();

            await new IslandLocalRunner().Run(Settings<CountingEvaluation>(evaluatorsCount: 4), data);

            var workers = data.Usages.Select(usage => usage.Thread).Where(thread => !thread.IsThreadPoolThread).Distinct().ToList();
            workers.Should().HaveCount(3).And.OnlyContain(thread => !thread.IsAlive);
        }

        [Fact]
        public async Task GivenEvaluatorThrowingOnAWorker_WhenRunning_ThenRunThrowsTheOriginalException()
        {
            Func<Task> run = () => new IslandLocalRunner().Run(Settings<SecondEvaluatorThrowsEvaluation>(evaluatorsCount: 2), new RecordingInitData());

            await run.Should().ThrowExactlyAsync<InvalidTimeZoneException>().WithMessage("second evaluator");
        }

        [Theory]
        [InlineData(1)]
        [InlineData(4)]
        public async Task GivenEvaluators_WhenTheRunEnds_ThenTheResultCountsEveryEvaluation(int evaluatorsCount)
        {
            var data = new RecordingInitData();

            var result = await new IslandLocalRunner().Run(Settings<CountingEvaluation>(evaluatorsCount), data);

            result.EvaluatedEntityCount.Should().BePositive().And.Be(data.Evaluations);
        }

        [Fact]
        public async Task GivenFinishedRun_WhenReadingTheState_ThenItHoldsTheCountOfTheResult()
        {
            var runner = new IslandLocalRunner();

            var result = await runner.Run(Settings<CountingEvaluation>(), new RecordingInitData());

            runner.GetCurrentState().EvaluatedEntityCount.Should().Be(result.EvaluatedEntityCount);
        }

        [Fact]
        public async Task GivenRun_WhenNewBestsAreReported_ThenEachReportCarriesTheCountSoFar()
        {
            var reported = new List<long>();
            var settings = Settings<CountingEvaluation>();
            settings.NewEntityMergedToBest.Add(report => reported.Add(report.EvaluatedEntityCount));

            var result = await new IslandLocalRunner().Run(settings, new RecordingInitData());

            reported.Should().NotBeEmpty().And.OnlyContain(count => count > 0 && count <= result.EvaluatedEntityCount);
        }

        private const int Iterations = 200;

        private static PeaSettings Settings<TEvaluation>(int? evaluatorsCount = null) where TEvaluation : EvaluationBase
        {
            var builder = new PeaSettingsBuilder();
            builder.WithRandom<FastRandom>().WithSeed(20251218);
            builder.AddSubProblem("TSP", new TravelingSalesman(10));
            builder.WithEntityType<PlainEntity>().WithEvaluation<TEvaluation>();
            builder.SetParameter(Algorithm.ParameterNames.PopulationInitTimeout, 1000);
            if (evaluatorsCount.HasValue) builder.SetParameter(Pea.Engine.ParameterNames.EvaluatorsCount, evaluatorsCount.Value);
            builder.StopWhen(s => s.IterationsReached(Iterations));
            return builder.Build();
        }

        private static List<string> Fingerprint(IEnumerable<EntityBase> entities)
        {
            return entities.Select(entity => string.Join(",", Genes(entity)) + " | " + entity.FitnessValues[0].ToString("R")).ToList();
        }

        private static int[] Genes(EntityBase entity) => ((PermutationChromosome)entity.Chromosomes["TSP"]).Genes;

        private static double WeightedGeneSum(EntityBase entity)
        {
            var genes = Genes(entity);
            double sum = 0;
            for (int i = 0; i < genes.Length; i++)
            {
                sum += (i + 1) * genes[i];
            }
            return sum;
        }

        public sealed class RecordingInitData : IEvaluationInitData
        {
            private int _initCount;
            private long _evaluations;

            public int InitCount => Volatile.Read(ref _initCount);
            public long Evaluations => Interlocked.Read(ref _evaluations);
            public ConcurrentQueue<(int Evaluator, Thread Thread)> Usages { get; } = new ConcurrentQueue<(int Evaluator, Thread Thread)>();

            public void Build()
            {
            }

            public int RegisterEvaluator() => Interlocked.Increment(ref _initCount) - 1;

            public void RecordEvaluation(int evaluator)
            {
                Interlocked.Increment(ref _evaluations);
                Usages.Enqueue((evaluator, Thread.CurrentThread));
            }
        }

        public class CountingEvaluation : EvaluationBase
        {
            public CountingEvaluation(ParameterSet parameters) : base(parameters)
            {
            }

            protected RecordingInitData Data { get; private set; } = null!;
            protected int Index { get; private set; }

            public override void Init(IEvaluationInitData initData)
            {
                Data = (RecordingInitData)initData;
                Index = Data.RegisterEvaluator();
            }

            protected override bool TryEvaluate(EntityBase entity, Span<double> fitness)
            {
                Data.RecordEvaluation(Index);
                fitness[0] = WeightedGeneSum(entity);
                return true;
            }
        }

        public sealed class SecondEvaluatorThrowsEvaluation : CountingEvaluation
        {
            public SecondEvaluatorThrowsEvaluation(ParameterSet parameters) : base(parameters)
            {
            }

            protected override bool TryEvaluate(EntityBase entity, Span<double> fitness)
            {
                if (Index == 1) throw new InvalidTimeZoneException("second evaluator");
                return base.TryEvaluate(entity, fitness);
            }
        }
    }
}
