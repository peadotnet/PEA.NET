using Pea.Configuration.Implementation;
using Pea.Fitness;
using System;

namespace Pea.Configuration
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
        /// The members built so far. Continue with <see cref="ParetoMembers.ThenMinimize"/> or <see cref="ParetoMembers.ThenMaximize"/>
        /// to refine this member, or with <see cref="ParetoMembers.AndMinimize"/> or <see cref="ParetoMembers.AndMaximize"/> to add another one.
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is less than 0.</exception>
        public ParetoMembers Minimize(int index) => FirstMember(index, Goal.Minimize, null);

        /// <summary>
        /// Starts the first member with an objective that prefers larger values.
        /// </summary>
        /// <param name="index">The element of the fitness buffer that this objective compares.</param>
        /// <returns>
        /// The members built so far. Continue with <see cref="ParetoMembers.ThenMinimize"/> or <see cref="ParetoMembers.ThenMaximize"/>
        /// to refine this member, or with <see cref="ParetoMembers.AndMinimize"/> or <see cref="ParetoMembers.AndMaximize"/> to add another one.
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is less than 0.</exception>
        public ParetoMembers Maximize(int index) => FirstMember(index, Goal.Maximize, null);

        private ParetoMembers FirstMember(int index, Goal goal, double? precision)
        {
            FitnessBuilder.ValidateIndex(index);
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
