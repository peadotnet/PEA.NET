using Pea.StopCriteria;
using System;

namespace Pea.Configuration.StopCriteria
{
    /// <summary>
    /// A complete stop condition. Each <see cref="PeaSettingsBuilder.Build"/> creates new criteria from it,
    /// so two runs never share a countdown or a stopwatch.
    /// </summary>
    public class StopCriteriaDefinition
    {
        private readonly Func<IStopCriteria> _create;

        internal int[] LimitLengths { get; }

        internal StopCriteriaDefinition(Func<IStopCriteria> create, int[] limitLengths)
        {
            _create = create;
            LimitLengths = limitLengths;
        }

        internal IStopCriteria Create() => _create();

        /// <summary>
        /// Continues the condition: the run stops when either this condition or the next criterion is met.
        /// </summary>
        /// <returns>The builder of the next criterion.</returns>
        /// <remarks>
        /// <c>Or()</c> and <c>And()</c> combine from left to right, without precedence:
        /// <c>a.Or().b.And().c</c> means <c>(a or b) and c</c>. To combine a group first, use
        /// <see cref="Or(Func{StopCriteriaBuilder, StopCriteriaDefinition})"/>.
        /// </remarks>
        public StopCriteriaBuilder Or()
        {
            return new StopCriteriaBuilder(this, StopCriteriaOperator.Or);
        }

        /// <summary>
        /// Continues the condition: the run stops when both this condition and the next criterion are met.
        /// </summary>
        /// <returns>The builder of the next criterion.</returns>
        /// <remarks>
        /// <c>Or()</c> and <c>And()</c> combine from left to right, without precedence:
        /// <c>a.Or().b.And().c</c> means <c>(a or b) and c</c>. To combine a group first, use
        /// <see cref="And(Func{StopCriteriaBuilder, StopCriteriaDefinition})"/>.
        /// </remarks>
        public StopCriteriaBuilder And()
        {
            return new StopCriteriaBuilder(this, StopCriteriaOperator.And);
        }

        /// <summary>
        /// Combines this condition with a group: the run stops when either this condition or the group is met.
        /// </summary>
        /// <param name="configure">
        /// Builds the group on the given <see cref="StopCriteriaBuilder"/>, for example
        /// <c>n => n.IterationsReached(1_000).And().FitnessLimitExceeded(0)</c>.
        /// </param>
        /// <returns>The combined condition.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="configure"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><paramref name="configure"/> returns <see langword="null"/>.</exception>
        public StopCriteriaDefinition Or(Func<StopCriteriaBuilder, StopCriteriaDefinition> configure)
        {
            var nested = BuildNested(configure);
            return Or().Complete(nested.Create, nested.LimitLengths);
        }

        /// <summary>
        /// Combines this condition with a group: the run stops when both this condition and the group are met.
        /// </summary>
        /// <param name="configure">
        /// Builds the group on the given <see cref="StopCriteriaBuilder"/>, for example
        /// <c>n => n.TimeoutElapsed(60_000).Or().FitnessLimitExceeded(0)</c>.
        /// </param>
        /// <returns>The combined condition.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="configure"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><paramref name="configure"/> returns <see langword="null"/>.</exception>
        public StopCriteriaDefinition And(Func<StopCriteriaBuilder, StopCriteriaDefinition> configure)
        {
            var nested = BuildNested(configure);
            return And().Complete(nested.Create, nested.LimitLengths);
        }

        private static StopCriteriaDefinition BuildNested(Func<StopCriteriaBuilder, StopCriteriaDefinition> configure)
        {
            if (configure == null) throw new ArgumentNullException(nameof(configure));

            var nested = configure(new StopCriteriaBuilder());
            if (nested == null)
            {
                throw new ArgumentException("The configure function returned null; return the definition built on its StopCriteriaBuilder argument.", nameof(configure));
            }

            return nested;
        }
    }
}
