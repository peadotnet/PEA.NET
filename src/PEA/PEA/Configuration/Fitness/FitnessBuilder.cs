using Pea.Configuration.Implementation;
using Pea.Fitness;
using System;

namespace Pea.Configuration.Fitness
{
    public sealed class FitnessBuilder
    {
        internal FitnessBuilder()
        {
        }

        public FitnessLevels SatisfyConstraints(int index) => FirstLevel(index, Goal.Minimize, null);

        public FitnessLevels Minimize(int index) => FirstLevel(index, Goal.Minimize, null);

        public FitnessLevels Minimize(int index, double precision) => FirstLevel(index, Goal.Minimize, precision);

        public FitnessLevels Maximize(int index) => FirstLevel(index, Goal.Maximize, null);

        public FitnessLevels Maximize(int index, double precision) => FirstLevel(index, Goal.Maximize, precision);

        /// <summary>
        /// Compares the fitness by Pareto dominance over the members that <paramref name="configure"/> builds.
        /// </summary>
        /// <param name="configure">
        /// Builds the members on the given <see cref="ParetoBuilder"/>, for example
        /// <c>p => p.Minimize(0).AndMinimize(1)</c>. <c>AndMinimize</c> and <c>AndMaximize</c> start a new member;
        /// <c>ThenMinimize</c> and <c>ThenMaximize</c> add a lower-priority objective to the last member,
        /// whose objectives are then compared in call order.
        /// </param>
        /// <returns>The complete fitness definition; no further levels can follow a Pareto comparison.</returns>
        /// <remarks>
        /// <para>
        /// One fitness is better than another when it is at least as good in every member and better in at least one.
        /// When the two are equal in every member, or each is better in a different member, neither is better.
        /// </para>
        /// <para>
        /// With a single member there is nothing to trade off, so its objectives become ordinary levels:
        /// <c>f => f.Pareto(p => p.Minimize(0).ThenMaximize(1))</c> is the same as <c>f => f.Minimize(0).ThenMaximize(1)</c>.
        /// </para>
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="configure"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><paramref name="configure"/> returns <see langword="null"/>.</exception>
        public FitnessDefinition Pareto(Func<ParetoBuilder, ParetoMembers> configure)
        {
            var members = ParetoBuilder.BuildMembers(configure);
            return new FitnessDefinition(Array.Empty<ObjectiveDescription>(), members);
        }

        private FitnessLevels FirstLevel(int index, Goal goal, double? precision)
        {
            ValidateIndex(index);
            ValidatePrecision(precision);

            var levels = new ObjectiveDescription[] { new ObjectiveDescription(index, goal, precision) };
            return new FitnessLevels(levels);
        }

        internal static void ValidateIndex(int index)
        {
            if (index < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Index must be greater than or equal to 0.");
            }
        }

        internal static void ValidatePrecision(double? precision)
        {
            if (precision.HasValue && (precision.Value <= 0 || !double.IsFinite(precision.Value)))
            {
                throw new ArgumentOutOfRangeException(nameof(precision), "Precision must be a positive finite number.");
            }
        }
    }
}
