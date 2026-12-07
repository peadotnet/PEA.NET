using Pea.Configuration.Implementation;
using Pea.Fitness;
using System;

namespace Pea.Configuration.Fitness
{
    /// <summary>
    /// Starts the members of a Pareto comparison. The library passes an instance to the configure function of
    /// <see cref="FitnessBuilder.Pareto"/> and <see cref="FitnessLevels.ThenPareto"/>.
    /// </summary>
    public sealed class ParetoBuilder
    {
        internal ParetoBuilder()
        {
        }

        /// <summary>
        /// Starts the first member with an objective that prefers smaller values.
        /// </summary>
        /// <param name="index">The element of the fitness buffer that this objective compares.</param>
        /// <returns>
        /// The members built so far. Continue with <see cref="ParetoMembers.ThenMinimize(int)"/> or <see cref="ParetoMembers.ThenMaximize(int)"/>
        /// to refine this member, or with <see cref="ParetoMembers.AndMinimize(int)"/> or <see cref="ParetoMembers.AndMaximize(int)"/> to add another one.
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is less than 0.</exception>
        public ParetoMembers Minimize(int index) => FirstMember(index, Goal.Minimize, null);

        /// <summary>
        /// Starts the first member with an objective that prefers smaller values.
        /// </summary>
        /// <param name="index">The element of the fitness buffer that this objective compares.</param>
        /// <param name="precision">
        /// The step below which differences do not count: values are rounded to the nearest multiple of
        /// <paramref name="precision"/>, and values that round to the same multiple are equal for this objective.
        /// </param>
        /// <returns>
        /// The members built so far. Continue with <see cref="ParetoMembers.ThenMinimize(int)"/> or <see cref="ParetoMembers.ThenMaximize(int)"/>
        /// to refine this member, or with <see cref="ParetoMembers.AndMinimize(int)"/> or <see cref="ParetoMembers.AndMaximize(int)"/> to add another one.
        /// </returns>
        /// <remarks>
        /// Two values closer than <paramref name="precision"/> can still differ when the halfway point between two
        /// multiples lies between them: with a precision of 1, 1.49 and 1.51 differ, while 0.51 and 1.49 are equal.
        /// A value exactly halfway belongs to the upper multiple. The stored fitness values are not rounded.
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="index"/> is less than 0, or <paramref name="precision"/> is not a positive finite number.
        /// </exception>
        public ParetoMembers Minimize(int index, double precision) => FirstMember(index, Goal.Minimize, precision);

        /// <summary>
        /// Starts the first member with an objective that prefers larger values.
        /// </summary>
        /// <param name="index">The element of the fitness buffer that this objective compares.</param>
        /// <returns>
        /// The members built so far. Continue with <see cref="ParetoMembers.ThenMinimize(int)"/> or <see cref="ParetoMembers.ThenMaximize(int)"/>
        /// to refine this member, or with <see cref="ParetoMembers.AndMinimize(int)"/> or <see cref="ParetoMembers.AndMaximize(int)"/> to add another one.
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is less than 0.</exception>
        public ParetoMembers Maximize(int index) => FirstMember(index, Goal.Maximize, null);

        /// <summary>
        /// Starts the first member with an objective that prefers larger values.
        /// </summary>
        /// <param name="index">The element of the fitness buffer that this objective compares.</param>
        /// <param name="precision">
        /// The step below which differences do not count: values are rounded to the nearest multiple of
        /// <paramref name="precision"/>, and values that round to the same multiple are equal for this objective.
        /// </param>
        /// <returns>
        /// The members built so far. Continue with <see cref="ParetoMembers.ThenMinimize(int)"/> or <see cref="ParetoMembers.ThenMaximize(int)"/>
        /// to refine this member, or with <see cref="ParetoMembers.AndMinimize(int)"/> or <see cref="ParetoMembers.AndMaximize(int)"/> to add another one.
        /// </returns>
        /// <remarks>
        /// Two values closer than <paramref name="precision"/> can still differ when the halfway point between two
        /// multiples lies between them: with a precision of 1, 1.49 and 1.51 differ, while 0.51 and 1.49 are equal.
        /// A value exactly halfway belongs to the upper multiple. The stored fitness values are not rounded.
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="index"/> is less than 0, or <paramref name="precision"/> is not a positive finite number.
        /// </exception>
        public ParetoMembers Maximize(int index, double precision) => FirstMember(index, Goal.Maximize, precision);

        private ParetoMembers FirstMember(int index, Goal goal, double? precision)
        {
            FitnessBuilder.ValidateIndex(index);
            FitnessBuilder.ValidatePrecision(precision);

            var levels = new ObjectiveDescription[]
            {
                new ObjectiveDescription(index, goal, precision)
            };
            var members = new ParetoMemberDescription[]
            {
                new ParetoMemberDescription(levels)
            };
            return new ParetoMembers(members);
        }

        internal static ParetoMemberDescription[] BuildMembers(Func<ParetoBuilder, ParetoMembers> configure)
        {
            if (configure == null)
            {
                throw new ArgumentNullException(nameof(configure));
            }
            var members = configure(new ParetoBuilder());
            if (members == null)
            {
                throw new ArgumentException("The configure function returned null; return the members built on its ParetoBuilder argument.", nameof(configure));
            }
            return members.Members;
        }
    }
}
