using System;
using FluentAssertions;
using Pea.Configuration.Implementation;
using Pea.Fitness;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.Configuration
{
    public class FitnessDescriptionTests
    {
        [Fact]
        public void GivenLevelsOnly_WhenConstructed_ThenParetoMembersIsEmpty()
        {
            var description = new FitnessDescription(new[] { Objective(0) });

            description.ParetoMembers.Should().BeEmpty();
        }

        [Fact]
        public void GivenLevelsAndParetoMembers_WhenConstructed_ThenPropertiesReturnThem()
        {
            var levels = new[] { Objective(0) };
            var paretoMembers = new[] { Member(1, 2), Member(3) };

            var description = new FitnessDescription(levels, paretoMembers);

            description.Levels.Should().Equal(levels);
            description.ParetoMembers.Should().Equal(paretoMembers);
        }

        [Fact]
        public void GivenParetoMembersOnly_WhenConstructed_ThenLevelsIsEmpty()
        {
            var description = new FitnessDescription(Array.Empty<ObjectiveDescription>(), new[] { Member(0), Member(1) });

            description.Levels.Should().BeEmpty();
            description.ParetoMembers.Should().HaveCount(2);
        }

#if DEBUG
        [Fact]
        public void GivenNullLevels_WhenConstructed_ThenDebugAssertFails()
        {
            Action create = () => new FitnessDescription(null!, new[] { Member(0), Member(1) });

            create.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenEmptyLevelsAndNoParetoMembers_WhenConstructed_ThenDebugAssertFails()
        {
            Action create = () => new FitnessDescription(Array.Empty<ObjectiveDescription>());

            create.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenEmptyLevelsAndEmptyParetoMembers_WhenConstructed_ThenDebugAssertFails()
        {
            Action create = () => new FitnessDescription(Array.Empty<ObjectiveDescription>(), Array.Empty<ParetoMemberDescription>());

            create.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenOneParetoMember_WhenConstructed_ThenDebugAssertFails()
        {
            Action create = () => new FitnessDescription(new[] { Objective(0) }, new[] { Member(1) });

            create.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenNullLevelElement_WhenConstructed_ThenDebugAssertFails()
        {
            Action create = () => new FitnessDescription(new[] { Objective(0), null! });

            create.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenNullParetoMemberElement_WhenConstructed_ThenDebugAssertFails()
        {
            Action create = () => new FitnessDescription(new[] { Objective(0) }, new[] { Member(1), null! });

            create.Should().Throw<DebugAssertException>();
        }
#endif

        private static ObjectiveDescription Objective(int index) => new ObjectiveDescription(index, Goal.Minimize, null);

        private static ParetoMemberDescription Member(params int[] indexes) =>
            new ParetoMemberDescription(Array.ConvertAll(indexes, Objective));
    }
}
