using Pea.Entity;
using Pea.Evaluation;
using System;
using System.Runtime.ExceptionServices;
using System.Threading;

namespace Pea.Engine
{
    internal sealed class ParallelBatchEvaluator : IDisposable
    {
        private readonly EvaluationBase[] _evaluators;
        private readonly Thread[] _workers;
        private readonly ManualResetEventSlim[] _start;
        private readonly CountdownEvent _done = new CountdownEvent(1);
        private volatile bool _stop;
        private IEntityList _entities = new EntityList(0);
        private int _fitnessLength;
        private int _count;
        private int _slices;
        private Exception? _error;

        public ParallelBatchEvaluator(EvaluationBase[] evaluators)
        {
            _evaluators = evaluators;
            var workerCount = evaluators.Length - 1;
            _start = new ManualResetEventSlim[workerCount];
            _workers = new Thread[workerCount];
            for (int w = 0; w < workerCount; w++)
            {
                _start[w] = new ManualResetEventSlim(false);
                var slice = w + 1;
                _workers[w] = new Thread(() => WorkerLoop(slice)) { IsBackground = true, Name = "PEA evaluator " + slice };
                _workers[w].Start();
            }
        }

        public void Evaluate(IEntityList entities, int fitnessLength)
        {
            _entities = entities;
            _fitnessLength = fitnessLength;
            _count = entities.Count;
            _slices = Math.Min(_evaluators.Length, _count);
            if (_slices == 0) return;
            if (_slices == 1)
            {
                EvaluateSlice(0);
                return;
            }

            _error = null;
            _done.Reset(_slices - 1);
            for (int k = 1; k < _slices; k++) _start[k - 1].Set();
            try
            {
                EvaluateSlice(0);
            }
            finally
            {
                _done.Wait();
            }

            var error = _error;
            if (error != null) ExceptionDispatchInfo.Capture(error).Throw();
        }

        private void WorkerLoop(int slice)
        {
            var start = _start[slice - 1];
            while (true)
            {
                start.Wait();
                start.Reset();
                if (_stop) return;
                try
                {
                    EvaluateSlice(slice);
                }
                catch (Exception exception)
                {
                    Interlocked.CompareExchange(ref _error, exception, null);
                }
                finally
                {
                    _done.Signal();
                }
            }
        }

        private void EvaluateSlice(int slice)
        {
            var from = slice * _count / _slices;
            var to = (slice + 1) * _count / _slices;
            var evaluator = _evaluators[slice];
            for (int i = from; i < to; i++)
            {
                evaluator.Evaluate(_entities[i], _fitnessLength);
            }
        }

        public void Dispose()
        {
            _stop = true;
            foreach (var start in _start) start.Set();
            foreach (var worker in _workers) worker.Join();
        }
    }
}
