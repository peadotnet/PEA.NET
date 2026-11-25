using System;
using FluentAssertions;
using Pea.Configuration.Implementation;
using Pea.Fitness;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.Configuration
{
    public class ParetoMemberDescriptionTests
    {
        [Fact]
        public void GivenLevels_WhenConstructed_ThenLevelsReturnsThem()
        {
            var levels = new[] { Objective(1), Objective(2) };

            var member = new ParetoMemberDescription(levels);

            member.Levels.Should().Equal(levels);
        }

#if DEBUG
        [Fact]
        public void GivenNullLevels_WhenConstructed_ThenDebugAssertFails()
        {
            Action create = () => new ParetoMemberDescription(null!);

            create.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenEmptyLevels_WhenConstructed_ThenDebugAssertFails()
        {
            Action create = () => new ParetoMemberDescription(Array.Empty<ObjectiveDescription>());

            create.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenNullLevelElement_WhenConstructed_ThenDebugAssertFails()
        {
            Action create = () => new ParetoMemberDescription(new[] { Objective(0), null! });

            create.Should().Throw<DebugAssertException>();
        }
#endif

        private static ObjectiveDescription Objective(int index) => new ObjectiveDescription(index, Goal.Minimize, null);
    }
}
