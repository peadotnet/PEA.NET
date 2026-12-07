using Pea.Configuration.Implementation;
using Pea.Fitness;
using System;
using System.Linq;

namespace Pea.Configuration.Fitness
{
    /// <summary>
    /// The members of a Pareto comparison built so far.
    /// </summary>
    /// <remarks>
    /// Each member is compared on its own objectives in call order; the members are then compared by Pareto dominance.
    /// Every method returns a new instance and leaves this one unchanged, so a common start can be continued in several ways.
    /// </remarks>
    public sealed class ParetoMembers
    {
        internal readonly ParetoMemberDescription[] Members;

        internal ParetoMembers(ParetoMemberDescription[] members)
        {
            Members = members;
        }

        /// <summary>
        /// Adds an objective that prefers smaller values to the last member. Within that member it decides
        /// only when the member's earlier objectives are equal.
        /// </summary>
        /// <param name="index">The element of the fitness buffer that this objective compares.</param>
        /// <returns>A new instance whose last member has the added objective.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is less than 0.</exception>
        public ParetoMembers ThenMinimize(int index) => RefineLastMember(index, Goal.Minimize, null);

        /// <summary>
        /// Adds an objective that prefers smaller values to the last member. Within that member it decides
        /// only when the member's earlier objectives are equal.
        /// </summary>
        /// <param name="index">The element of the fitness buffer that this objective compares.</param>
        /// <param name="precision">
        /// The step below which differences do not count: values are rounded to the nearest multiple of
        /// <paramref name="precision"/>, and values that round to the same multiple are equal for this objective.
        /// </param>
        /// <returns>A new instance whose last member has the added objective.</returns>
        /// <remarks>
        /// Two values closer than <paramref name="precision"/> can still differ when the halfway point between two
        /// multiples lies between them: with a precision of 1, 1.49 and 1.51 differ, while 0.51 and 1.49 are equal.
        /// A value exactly halfway belongs to the upper multiple. The stored fitness values are not rounded.
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="index"/> is less than 0, or <paramref name="precision"/> is not a positive finite number.
        /// </exception>
        public ParetoMembers ThenMinimize(int index, double precision) => RefineLastMember(index, Goal.Minimize, precision);

        /// <summary>
        /// Adds an objective that prefers larger values to the last member. Within that member it decides
        /// only when the member's earlier objectives are equal.
        /// </summary>
        /// <param name="index">The element of the fitness buffer that this objective compares.</param>
        /// <returns>A new instance whose last member has the added objective.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is less than 0.</exception>
        public ParetoMembers ThenMaximize(int index) => RefineLastMember(index, Goal.Maximize, null);

        /// <summary>
        /// Adds an objective that prefers larger values to the last member. Within that member it decides
        /// only when the member's earlier objectives are equal.
        /// </summary>
        /// <param name="index">The element of the fitness buffer that this objective compares.</param>
        /// <param name="precision">
        /// The step below which differences do not count: values are rounded to the nearest multiple of
        /// <paramref name="precision"/>, and values that round to the same multiple are equal for this objective.
        /// </param>
        /// <returns>A new instance whose last member has the added objective.</returns>
        /// <remarks>
        /// Two values closer than <paramref name="precision"/> can still differ when the halfway point between two
        /// multiples lies between them: with a precision of 1, 1.49 and 1.51 differ, while 0.51 and 1.49 are equal.
        /// A value exactly halfway belongs to the upper multiple. The stored fitness values are not rounded.
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="index"/> is less than 0, or <paramref name="precision"/> is not a positive finite number.
        /// </exception>
        public ParetoMembers ThenMaximize(int index, double precision) => RefineLastMember(index, Goal.Maximize, precision);

        /// <summary>
        /// Adds a new member with one objective that prefers smaller values.
        /// </summary>
        /// <param name="index">The element of the fitness buffer that this objective compares.</param>
        /// <returns>A new instance with the added member.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is less than 0.</exception>
        public ParetoMembers AndMinimize(int index) => NextMember(index, Goal.Minimize, null);

        /// <summary>
        /// Adds a new member with one objective that prefers smaller values.
        /// </summary>
        /// <param name="index">The element of the fitness buffer that this objective compares.</param>
        /// <param name="precision">
        /// The step below which differences do not count: values are rounded to the nearest multiple of
        /// <paramref name="precision"/>, and values that round to the same multiple are equal for this objective.
        /// </param>
        /// <returns>A new instance with the added member.</returns>
        /// <remarks>
        /// Two values closer than <paramref name="precision"/> can still differ when the halfway point between two
        /// multiples lies between them: with a precision of 1, 1.49 and 1.51 differ, while 0.51 and 1.49 are equal.
        /// A value exactly halfway belongs to the upper multiple. The stored fitness values are not rounded.
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="index"/> is less than 0, or <paramref name="precision"/> is not a positive finite number.
        /// </exception>
        public ParetoMembers AndMinimize(int index, double precision) => NextMember(index, Goal.Minimize, precision);

        /// <summary>
        /// Adds a new member with one objective that prefers larger values.
        /// </summary>
        /// <param name="index">The element of the fitness buffer that this objective compares.</param>
        /// <returns>A new instance with the added member.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is less than 0.</exception>
        public ParetoMembers AndMaximize(int index) => NextMember(index, Goal.Maximize, null);

        /// <summary>
        /// Adds a new member with one objective that prefers larger values.
        /// </summary>
        /// <param name="index">The element of the fitness buffer that this objective compares.</param>
        /// <param name="precision">
        /// The step below which differences do not count: values are rounded to the nearest multiple of
        /// <paramref name="precision"/>, and values that round to the same multiple are equal for this objective.
        /// </param>
        /// <returns>A new instance with the added member.</returns>
        /// <remarks>
        /// Two values closer than <paramref name="precision"/> can still differ when the halfway point between two
        /// multiples lies between them: with a precision of 1, 1.49 and 1.51 differ, while 0.51 and 1.49 are equal.
        /// A value exactly halfway belongs to the upper multiple. The stored fitness values are not rounded.
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="index"/> is less than 0, or <paramref name="precision"/> is not a positive finite number.
        /// </exception>
        public ParetoMembers AndMaximize(int index, double precision) => NextMember(index, Goal.Maximize, precision);

        private ParetoMembers NextMember(int index, Goal goal, double? precision)
        {
            FitnessBuilder.ValidateIndex(index);
            FitnessBuilder.ValidatePrecision(precision);
            var member = new ParetoMemberDescription(new[] { new ObjectiveDescription(index, goal, precision) });
            return new ParetoMembers(Members.Append(member).ToArray());
        }

        private ParetoMembers RefineLastMember(int index, Goal goal, double? precision)
        {
            FitnessBuilder.ValidateIndex(index);
            FitnessBuilder.ValidatePrecision(precision);
            var last = Members[Members.Length - 1];
            var refined = new ParetoMemberDescription(last.Levels.Append(new ObjectiveDescription(index, goal, precision)).ToArray());
            return new ParetoMembers(Members.Take(Members.Length - 1).Append(refined).ToArray());
        }
    }
}
