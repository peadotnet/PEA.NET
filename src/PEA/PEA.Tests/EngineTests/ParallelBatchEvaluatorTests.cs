using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using FluentAssertions;
using Pea.Engine;
using Pea.Entity;
using Pea.Evaluation;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.EngineTests
{
    public class ParallelBatchEvaluatorTests
    {
        private const int FitnessLength = 1;

        [Theory]
        [InlineData(0, 1)]
        [InlineData(1, 1)]
        [InlineData(100, 1)]
        [InlineData(0, 3)]
        [InlineData(1, 3)]
        [InlineData(2, 2)]
        [InlineData(2, 8)]
        [InlineData(7, 3)]
        [InlineData(100, 8)]
        public void GivenBatch_WhenEvaluating_ThenEveryEntityIsEvaluatedExactlyOnce(int entityCount, int evaluatorCount)
        {
            var recorder = new Recorder();
            var entities = Entities(entityCount);
            using (var batch = new ParallelBatchEvaluator(RecordingEvaluators(evaluatorCount, recorder)))
            {
                batch.Evaluate(entities, FitnessLength);
            }

            entities.Members().Select(entity => recorder.CallsOf(entity)).Should().Equal(Enumerable.Repeat(1, entityCount));
            recorder.TotalCalls.Should().Be(entityCount);
        }

        [Theory]
        [InlineData(7, 3, new[] { 0, 0, 1, 1, 2, 2, 2 })]
        [InlineData(5, 2, new[] { 0, 0, 1, 1, 1 })]
        [InlineData(2, 8, new[] { 0, 1 })]
        [InlineData(3, 1, new[] { 0, 0, 0 })]
        public void GivenBatch_WhenEvaluating_ThenEachEvaluatorGetsAFixedContiguousSlice(int entityCount, int evaluatorCount, int[] expectedEvaluators)
        {
            var entities = Entities(entityCount);
            using (var batch = new ParallelBatchEvaluator(RecordingEvaluators(evaluatorCount, new Recorder())))
            {
                batch.Evaluate(entities, FitnessLength);
            }

            entities.Members().Select(entity => (int)entity.FitnessValues[0]).Should().Equal(expectedEvaluators);
        }

        [Fact]
        public void GivenTwoEvaluators_WhenEvaluating_ThenTheFirstSliceRunsOnTheCallingThread()
        {
            var recorder = new Recorder();
            using (var batch = new ParallelBatchEvaluator(RecordingEvaluators(2, recorder)))
            {
                batch.Evaluate(Entities(2), FitnessLength);
            }

            recorder.ThreadsOf(0).Should().Equal(Thread.CurrentThread);
            recorder.ThreadsOf(1).Should().ContainSingle().Which.Should().NotBeSameAs(Thread.CurrentThread);
        }

        [Fact]
        public void GivenOneEvaluator_WhenEvaluating_ThenEverythingRunsOnTheCallingThread()
        {
            var recorder = new Recorder();
            using (var batch = new ParallelBatchEvaluator(RecordingEvaluators(1, recorder)))
            {
                batch.Evaluate(Entities(5), FitnessLength);
            }

            recorder.ThreadsOf(0).Should().OnlyContain(thread => thread == Thread.CurrentThread);
        }

        [Fact]
        public void GivenTwoEvaluators_WhenEvaluating_ThenBothSlicesRunAtTheSameTime()
        {
            var meeting = new Barrier(2);
            var evaluators = new EvaluationBase[] { new MeetingEvaluation(meeting), new MeetingEvaluation(meeting) };
            using (var batch = new ParallelBatchEvaluator(evaluators))
            {
                Action evaluate = () => batch.Evaluate(Entities(2), FitnessLength);

                evaluate.Should().NotThrow();
            }
        }

        [Fact]
        public void GivenWorkerThrows_WhenEvaluating_ThenTheOriginalExceptionReachesTheCaller()
        {
            var evaluators = new EvaluationBase[] { new RecordingEvaluation(0, new Recorder()), new ThrowingEvaluation("from the worker") };
            using (var batch = new ParallelBatchEvaluator(evaluators))
            {
                Action evaluate = () => batch.Evaluate(Entities(2), FitnessLength);

                evaluate.Should().ThrowExactly<InvalidTimeZoneException>().WithMessage("from the worker");
            }
        }

        [Fact]
        public void GivenCallerSliceThrows_WhenEvaluating_ThenTheWorkerFinishesBeforeTheExceptionArrives()
        {
            var slowWorker = new SlowEvaluation(TimeSpan.FromMilliseconds(200));
            var evaluators = new EvaluationBase[] { new ThrowingEvaluation("from the caller"), slowWorker };
            using (var batch = new ParallelBatchEvaluator(evaluators))
            {
                Action evaluate = () => batch.Evaluate(Entities(2), FitnessLength);

                evaluate.Should().Throw<InvalidTimeZoneException>();
                slowWorker.Finished.Should().BeTrue();
            }
        }

        [Fact]
        public void GivenWorkerThrewInThePreviousBatch_WhenEvaluatingAgain_ThenTheNextBatchIsEvaluated()
        {
            var recorder = new Recorder();
            var evaluators = new EvaluationBase[] { new RecordingEvaluation(0, recorder), new ThrowingOnceEvaluation(1, recorder) };
            var entities = Entities(4);
            using (var batch = new ParallelBatchEvaluator(evaluators))
            {
                Action first = () => batch.Evaluate(entities, FitnessLength);
                first.Should().Throw<InvalidTimeZoneException>();

                batch.Evaluate(entities, FitnessLength);
            }

            entities.Members().Select(entity => (int)entity.FitnessValues[0]).Should().Equal(0, 0, 1, 1);
        }

        [Fact]
        public void GivenWorkers_WhenDisposed_ThenNoWorkerThreadIsAlive()
        {
            var recorder = new Recorder();
            var batch = new ParallelBatchEvaluator(RecordingEvaluators(4, recorder));
            batch.Evaluate(Entities(8), FitnessLength);
            var workers = recorder.ThreadsOf(1).Concat(recorder.ThreadsOf(2)).Concat(recorder.ThreadsOf(3)).Distinct().ToArray();
            var aliveAfterDispose = new bool[workers.Length];

            batch.Dispose();
            for (int w = 0; w < workers.Length; w++)
            {
                aliveAfterDispose[w] = workers[w].IsAlive;
            }

            workers.Should().HaveCount(3);
            aliveAfterDispose.Should().OnlyContain(alive => !alive);
        }

        [Fact]
        public void GivenWarmBatch_WhenEvaluatingRepeatedly_ThenNoThreadAllocates()
        {
            const int warmUpBatches = 20;
            const int measuredBatches = 20;
            var meter = new AllocationMeter(warmUpBatches + measuredBatches);
            var evaluators = Enumerable.Range(0, 4).Select(index => (EvaluationBase)new MeteringEvaluation(meter, isWorker: index > 0)).ToArray();
            var entities = Entities(100);
            using (var batch = new ParallelBatchEvaluator(evaluators))
            {
                WarmUpWithEveryThreadWaitingOnce(batch, entities, meter);
                EvaluateBatches(batch, entities, meter, 1, warmUpBatches - 1);
                var before = GC.GetAllocatedBytesForCurrentThread();
                EvaluateBatches(batch, entities, meter, warmUpBatches, measuredBatches);
                var callerAllocated = GC.GetAllocatedBytesForCurrentThread() - before;

                callerAllocated.Should().Be(0);
            }

            meter.AllocatedPerThreadBetween(warmUpBatches - 1, warmUpBatches + measuredBatches - 1).Should().OnlyContain(bytes => bytes == 0);
        }

        private static void WarmUpWithEveryThreadWaitingOnce(ParallelBatchEvaluator batch, EntityList entities, AllocationMeter meter)
        {
            meter.SlowWorkers = true;
            EvaluateBatches(batch, entities, meter, 0, 1);
            meter.SlowWorkers = false;
            LetTheWorkersBlockOnTheirStartEvent();
        }

        private static void LetTheWorkersBlockOnTheirStartEvent() => Thread.Sleep(50);

        private static void EvaluateBatches(ParallelBatchEvaluator batch, EntityList entities, AllocationMeter meter, int first, int count)
        {
            for (int b = first; b < first + count; b++)
            {
                meter.Batch = b;
                batch.Evaluate(entities, FitnessLength);
            }
        }

        private static EntityList Entities(int count)
        {
            var entities = new EntityList(count);
            for (int i = 0; i < count; i++)
            {
                entities.Add(new PlainEntity());
            }
            return entities;
        }

        private static EvaluationBase[] RecordingEvaluators(int count, Recorder recorder)
        {
            return Enumerable.Range(0, count).Select(index => (EvaluationBase)new RecordingEvaluation(index, recorder)).ToArray();
        }

        private sealed class Recorder
        {
            private readonly ConcurrentDictionary<EntityBase, int> _calls = new ConcurrentDictionary<EntityBase, int>();
            private readonly ConcurrentDictionary<int, ConcurrentQueue<Thread>> _threads = new ConcurrentDictionary<int, ConcurrentQueue<Thread>>();

            public int TotalCalls => _calls.Values.Sum();

            public void Record(int evaluatorIndex, EntityBase entity)
            {
                _calls.AddOrUpdate(entity, 1, (_, calls) => calls + 1);
                _threads.GetOrAdd(evaluatorIndex, _ => new ConcurrentQueue<Thread>()).Enqueue(Thread.CurrentThread);
            }

            public int CallsOf(EntityBase entity) => _calls.TryGetValue(entity, out var calls) ? calls : 0;

            public IReadOnlyList<Thread> ThreadsOf(int evaluatorIndex) =>
                _threads.TryGetValue(evaluatorIndex, out var threads) ? threads.ToList() : new List<Thread>();
        }

        private sealed class AllocationMeter
        {
            private readonly ConcurrentDictionary<Thread, long[]> _readings = new ConcurrentDictionary<Thread, long[]>();
            private readonly int _batchCount;

            public AllocationMeter(int batchCount)
            {
                _batchCount = batchCount;
            }

            public volatile int Batch;
            public volatile bool SlowWorkers;

            public long[] ReadingsOf(Thread thread)
            {
                if (_readings.TryGetValue(thread, out var readings)) return readings;
                return _readings.GetOrAdd(thread, new long[_batchCount]);
            }

            public IEnumerable<long> AllocatedPerThreadBetween(int fromBatch, int toBatch) =>
                _readings.Where(pair => pair.Key != Thread.CurrentThread).Select(pair => pair.Value[toBatch] - pair.Value[fromBatch]).ToList();
        }

        private class RecordingEvaluation : EvaluationBase
        {
            private readonly int _index;
            private readonly Recorder _recorder;

            public RecordingEvaluation(int index, Recorder recorder) : base(new ParameterSet())
            {
                _index = index;
                _recorder = recorder;
            }

            public override void Init(IEvaluationInitData initData)
            {
            }

            protected override bool TryEvaluate(EntityBase entity, Span<double> fitness)
            {
                _recorder.Record(_index, entity);
                fitness[0] = _index;
                return true;
            }
        }

        private sealed class ThrowingOnceEvaluation : RecordingEvaluation
        {
            private bool _thrown;

            public ThrowingOnceEvaluation(int index, Recorder recorder) : base(index, recorder)
            {
            }

            protected override bool TryEvaluate(EntityBase entity, Span<double> fitness)
            {
                if (!_thrown)
                {
                    _thrown = true;
                    throw new InvalidTimeZoneException("first batch");
                }
                return base.TryEvaluate(entity, fitness);
            }
        }

        private sealed class ThrowingEvaluation : EvaluationBase
        {
            private readonly string _message;

            public ThrowingEvaluation(string message) : base(new ParameterSet())
            {
                _message = message;
            }

            public override void Init(IEvaluationInitData initData)
            {
            }

            protected override bool TryEvaluate(EntityBase entity, Span<double> fitness)
            {
                throw new InvalidTimeZoneException(_message);
            }
        }

        private sealed class SlowEvaluation : EvaluationBase
        {
            private readonly TimeSpan _delay;
            private volatile bool _finished;

            public SlowEvaluation(TimeSpan delay) : base(new ParameterSet())
            {
                _delay = delay;
            }

            public bool Finished => _finished;

            public override void Init(IEvaluationInitData initData)
            {
            }

            protected override bool TryEvaluate(EntityBase entity, Span<double> fitness)
            {
                Thread.Sleep(_delay);
                fitness[0] = 1;
                _finished = true;
                return true;
            }
        }

        private sealed class MeetingEvaluation : EvaluationBase
        {
            private readonly Barrier _meeting;

            public MeetingEvaluation(Barrier meeting) : base(new ParameterSet())
            {
                _meeting = meeting;
            }

            public override void Init(IEvaluationInitData initData)
            {
            }

            protected override bool TryEvaluate(EntityBase entity, Span<double> fitness)
            {
                var met = _meeting.SignalAndWait(TimeSpan.FromSeconds(5));
                if (!met) throw new TimeoutException("The other slice did not run at the same time.");
                fitness[0] = 1;
                return true;
            }
        }

        private sealed class MeteringEvaluation : EvaluationBase
        {
            private readonly AllocationMeter _meter;
            private readonly bool _isWorker;

            public MeteringEvaluation(AllocationMeter meter, bool isWorker) : base(new ParameterSet())
            {
                _meter = meter;
                _isWorker = isWorker;
            }

            public override void Init(IEvaluationInitData initData)
            {
            }

            protected override bool TryEvaluate(EntityBase entity, Span<double> fitness)
            {
                if (_isWorker && _meter.SlowWorkers) Thread.Sleep(1);
                var readings = _meter.ReadingsOf(Thread.CurrentThread);
                readings[_meter.Batch] = GC.GetAllocatedBytesForCurrentThread();
                fitness[0] = 1;
                return true;
            }
        }
    }
}
