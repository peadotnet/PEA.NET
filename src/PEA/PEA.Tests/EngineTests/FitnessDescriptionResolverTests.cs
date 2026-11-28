using System;
using FluentAssertions;
using Pea.Configuration.Implementation;
using Pea.Engine;
using Pea.Fitness;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.EngineTests
{
    public class FitnessDescriptionResolverTests
    {
        private static readonly MultiKey Scope = new MultiKey("A");

        [Fact]
        public void GivenGlobalDescription_WhenResolve_ThenReturnsIt()
        {
            var global = new FitnessDescription(new[] { new ObjectiveDescription(0, Goal.Minimize, 0.5) });
            var settings = new PeaSettings { Fitness = global };

            var resolved = FitnessDescriptionResolver.Resolve(settings, Scope);

            resolved.Should().BeSameAs(global);
        }

        [Fact]
        public void GivenNoDescription_WhenResolve_ThenOneMaximizedObjective()
        {
            var resolved = FitnessDescriptionResolver.Resolve(new PeaSettings(), Scope);

            resolved.Levels.Should().ContainSingle();
            resolved.Levels[0].Index.Should().Be(0);
            resolved.Levels[0].Goal.Should().Be(Goal.Maximize);
            resolved.Levels[0].Precision.Should().BeNull();
            resolved.ParetoMembers.Should().BeEmpty();
        }

#if DEBUG
        [Fact]
        public void GivenNullSettings_WhenResolve_ThenDebugAssertFails()
        {
            Action resolve = () => FitnessDescriptionResolver.Resolve(null!, Scope);

            resolve.Should().Throw<DebugAssertException>();
        }
#endif
    }
}
