using Pea.StopCriteria;
using Pea.StopCriteria.Implementation;
using System;
using System.Linq;

namespace Pea.Configuration.StopCriteria
{
    /// <summary>
    /// Creates the next criterion of a stop condition. The builder passed to a <c>configure</c> function
    /// starts the condition; the builder returned by <see cref="StopCriteriaDefinition.Or()"/> or
    /// <see cref="StopCriteriaDefinition.And()"/> combines its criterion with the condition built so far.
    /// </summary>
    public class StopCriteriaBuilder
    {
        private readonly StopCriteriaDefinition? _left;
        private readonly StopCriteriaOperator _operator;

        internal StopCriteriaBuilder() { }
        internal StopCriteriaBuilder(StopCriteriaDefinition left, StopCriteriaOperator op) { _left = left; _operator = op; }

        /// <summary>Stops the run after the given number of iterations.</summary>
        /// <param name="countdownInitValue">The number of iterations; at least 1.</param>
        /// <returns>The condition built so far; continue it with <c>Or()</c> or <c>And()</c>, or return it.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="countdownInitValue"/> is less than 1.</exception>
        public StopCriteriaDefinition IterationsReached(int countdownInitValue)
        {
            if (countdownInitValue < 1) throw new ArgumentOutOfRangeException(nameof(countdownInitValue));

            return Complete(() => new IterationsReachedStopCriteria(countdownInitValue), Array.Empty<int>());
        }

        /// <summary>Stops the run when the given time has elapsed.</summary>
        /// <param name="timeoutMilliseconds">The run time in milliseconds; at least 1.</param>
        /// <returns>The condition built so far; continue it with <c>Or()</c> or <c>And()</c>, or return it.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="timeoutMilliseconds"/> is less than 1.</exception>
        public StopCriteriaDefinition TimeoutElapsed(int timeoutMilliseconds)
        {
            if (timeoutMilliseconds < 1) throw new ArgumentOutOfRangeException(nameof(timeoutMilliseconds));

            return Complete(() => new TimeOutStopCriteria(timeoutMilliseconds), Array.Empty<int>());
        }

        /// <summary>
        /// Stops the run when a best entity is better than <paramref name="fitnessLimit"/>, compared as set by
        /// <see cref="PeaSettingsBuilder.WithFitness"/>. A best entity equal to the limit does not stop the run.
        /// </summary>
        /// <param name="fitnessLimit">The fitness values to exceed. They are copied, so changing the array later has no effect.</param>
        /// <returns>The condition built so far; continue it with <c>Or()</c> or <c>And()</c>, or return it.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="fitnessLimit"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><paramref name="fitnessLimit"/> is empty or contains <see cref="double.NaN"/>.</exception>
        public StopCriteriaDefinition FitnessLimitExceeded(params double[] fitnessLimit)
        {
            if (fitnessLimit == null) throw new ArgumentNullException(nameof(fitnessLimit));
            if (fitnessLimit.Length == 0) throw new ArgumentException($"The {nameof(fitnessLimit)} must contain at least one value.", nameof(fitnessLimit));
            if (fitnessLimit.Any(x => double.IsNaN(x))) throw new ArgumentException($"The {nameof(fitnessLimit)} must not contain NaN.", nameof(fitnessLimit));

            var limit = (double[])fitnessLimit.Clone();
            return Complete(() => new FitnessLimitExceededStopCriteria(limit), new int[] { limit.Length });
        }

        internal StopCriteriaDefinition Complete(Func<IStopCriteria> createRight, int[] limitLengths)
        {
            if (_left == null)
            {
                return new StopCriteriaDefinition(createRight, limitLengths);
            }

            var left = _left;
            var op = _operator;
            var combinedLimitLengths = left.LimitLengths.Concat(limitLengths).ToArray();

            return new StopCriteriaDefinition(() => Combine(op, left.Create(), createRight()), combinedLimitLengths);
        }

        private static IStopCriteria Combine(StopCriteriaOperator op, IStopCriteria left, IStopCriteria right)
        {
            if (op == StopCriteriaOperator.Or)
            {
                return new OrStopCriteria(left, right);
            }
            else
            {
                return new AndStopCriteria(left, right);
            }
        }
    }
}
