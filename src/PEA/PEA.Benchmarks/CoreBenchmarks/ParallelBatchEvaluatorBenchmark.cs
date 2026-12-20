using BenchmarkDotNet.Attributes;
using Pea;
using Pea.Engine;
using Pea.Entity;
using Pea.Evaluation;
using System;
using System.Linq;

namespace PEA.Benchmarks.CoreBenchmarks
{
    [MemoryDiagnoser]
    [JsonExporterAttribute.Full]
    [MinColumn, MaxColumn]
    public class ParallelBatchEvaluatorBenchmark
    {
        [Params(0, 1500, 10000)]
        public int WorkLoopsPerEntity { get; set; }

        [Params(2, 100)]
        public int BatchSize { get; set; }

        [Params(1, 2, 8)]
        public int Evaluators { get; set; }

        private const int FitnessLength = 1;

        private ParallelBatchEvaluator _batch;
        private EntityList _entities;

        [GlobalSetup]
        public void Setup()
        {
            var evaluators = Enumerable.Range(0, Evaluators).Select(_ => (EvaluationBase)new SpinEvaluation(WorkLoopsPerEntity)).ToArray();
            _batch = new ParallelBatchEvaluator(evaluators);
            _entities = new EntityList(BatchSize);
            for (int i = 0; i < BatchSize; i++)
            {
                _entities.Add(new EntityBase(FitnessLength));
            }
        }

        [GlobalCleanup]
        public void Cleanup()
        {
            _batch.Dispose();
        }

        [Benchmark]
        public void Evaluate()
        {
            _batch.Evaluate(_entities, FitnessLength);
        }

        private sealed class SpinEvaluation : EvaluationBase
        {
            private readonly int _workLoops;

            public SpinEvaluation(int workLoops) : base(new ParameterSet())
            {
                _workLoops = workLoops;
            }

            public override void Init(IEvaluationInitData initData)
            {
            }

            protected override bool TryEvaluate(EntityBase entity, Span<double> fitness)
            {
                double value = 1;
                for (int i = 0; i < _workLoops; i++)
                {
                    value = value * 1.0000001 + 0.5;
                }
                fitness[0] = value;
                return true;
            }
        }
    }
}
