using Pea.Configuration.Implementation;
using Pea.Fitness;
using System;
using System.Linq;

namespace Pea.Configuration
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
        /// Adds an objective that prefers larger values to the last member. Within that member it decides
        /// only when the member's earlier objectives are equal.
        /// </summary>
        /// <param name="index">The element of the fitness buffer that this objective compares.</param>
        /// <returns>A new instance whose last member has the added objective.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is less than 0.</exception>
        public ParetoMembers ThenMaximize(int index) => RefineLastMember(index, Goal.Maximize, null);

        /// <summary>
        /// Adds a new member with one objective that prefers smaller values.
        /// </summary>
        /// <param name="index">The element of the fitness buffer that this objective compares.</param>
        /// <returns>A new instance with the added member.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is less than 0.</exception>
        public ParetoMembers AndMinimize(int index) => NextMember(index, Goal.Minimize, null);

        /// <summary>
        /// Adds a new member with one objective that prefers larger values.
        /// </summary>
        /// <param name="index">The element of the fitness buffer that this objective compares.</param>
        /// <returns>A new instance with the added member.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is less than 0.</exception>
        public ParetoMembers AndMaximize(int index) => NextMember(index, Goal.Maximize, null);

        private ParetoMembers NextMember(int index, Goal goal, double? precision)
        {
            FitnessBuilder.ValidateIndex(index);
            var member = new ParetoMemberDescription(new[] { new ObjectiveDescription(index, goal, precision) });
            return new ParetoMembers(Members.Append(member).ToArray());
        }

        private ParetoMembers RefineLastMember(int index, Goal goal, double? precision)
        {
            FitnessBuilder.ValidateIndex(index);
            var last = Members[Members.Length - 1];
            var refined = new ParetoMemberDescription(last.Levels.Append(new ObjectiveDescription(index, goal, precision)).ToArray());
            return new ParetoMembers(Members.Take(Members.Length - 1).Append(refined).ToArray());
        }
    }
}
