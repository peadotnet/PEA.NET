using Pea.Configuration.Implementation;
using Pea.Fitness;
using System;
using System.Linq;

namespace Pea.Configuration.Fitness
{
    public sealed class FitnessLevels : FitnessDefinition
    {
        internal FitnessLevels(ObjectiveDescription[] levels) : base(levels, null)
        {
        }

        public FitnessLevels ThenSatisfyConstraints(int index) => NextLevel(index, Goal.Minimize, null);

        public FitnessLevels ThenMinimize(int index) => NextLevel(index, Goal.Minimize, null);

        public FitnessLevels ThenMinimize(int index, double precision) => NextLevel(index, Goal.Minimize, precision);

        public FitnessLevels ThenMaximize(int index) => NextLevel(index, Goal.Maximize, null);

        public FitnessLevels ThenMaximize(int index, double precision) => NextLevel(index, Goal.Maximize, precision);

        /// <summary>
        /// Ends the levels with a Pareto comparison over the members that <paramref name="configure"/> builds;
        /// it decides only when all earlier levels are equal.
        /// </summary>
        /// <param name="configure">
        /// Builds the members on the given <see cref="ParetoBuilder"/>, for example
        /// <c>p => p.Minimize(1).AndMinimize(2)</c>. <c>AndMinimize</c> and <c>AndMaximize</c> start a new member;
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
        /// With a single member there is nothing to trade off, so its objectives follow the earlier levels as ordinary levels:
        /// <c>f => f.SatisfyConstraints(0).ThenPareto(p => p.Minimize(1).ThenMaximize(2))</c> is the same as
        /// <c>f => f.SatisfyConstraints(0).ThenMinimize(1).ThenMaximize(2)</c>.
        /// </para>
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="configure"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><paramref name="configure"/> returns <see langword="null"/>.</exception>
        public FitnessDefinition ThenPareto(Func<ParetoBuilder, ParetoMembers> configure) =>
            new FitnessDefinition(Levels, ParetoBuilder.BuildMembers(configure));

        private FitnessLevels NextLevel(int index, Goal goal, double? precision)
        {
            FitnessBuilder.ValidateIndex(index);
            FitnessBuilder.ValidatePrecision(precision);

            return new FitnessLevels(Levels.Append(new ObjectiveDescription(index, goal, precision)).ToArray());
        }

    }
}
