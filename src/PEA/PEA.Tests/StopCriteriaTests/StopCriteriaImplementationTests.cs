using System;
using System.Linq;
using FluentAssertions;
using Pea.StopCriteria;
using Pea.StopCriteria.Implementation;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.StopCriteriaTests
{
    public class StopCriteriaImplementationTests
    {
        [Fact]
        public void GivenThePeaAssembly_WhenListingItsPublicTypes_ThenNoStopCriteriaImplementationIsPublic()
        {
            var assembly = typeof(IStopCriteria).Assembly;

            var publicImplementations = assembly.GetExportedTypes()
                .Where(type => type.Namespace == typeof(OrStopCriteria).Namespace)
                .Select(type => type.Name);

            publicImplementations.Should().BeEmpty();
        }

#if DEBUG
        [Fact]
        public void GivenZeroIterations_WhenConstructed_ThenDebugAssertFails()
        {
            Action create = () => new IterationsReachedStopCriteria(0);

            create.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenZeroMilliseconds_WhenConstructed_ThenDebugAssertFails()
        {
            Action create = () => new TimeOutStopCriteria(0);

            create.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenNullLimit_WhenConstructed_ThenDebugAssertFails()
        {
            Action create = () => new FitnessLimitExceededStopCriteria(null!);

            create.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenEmptyLimit_WhenConstructed_ThenDebugAssertFails()
        {
            Action create = () => new FitnessLimitExceededStopCriteria(Array.Empty<double>());

            create.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenALimitContainingNaN_WhenConstructed_ThenDebugAssertFails()
        {
            Action create = () => new FitnessLimitExceededStopCriteria(1.0, double.NaN);

            create.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenNullLeftCriterion_WhenOrIsConstructed_ThenDebugAssertFails()
        {
            Action create = () => new OrStopCriteria(null!, AnyCriterion());

            create.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenNullRightCriterion_WhenOrIsConstructed_ThenDebugAssertFails()
        {
            Action create = () => new OrStopCriteria(AnyCriterion(), null!);

            create.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenNullLeftCriterion_WhenAndIsConstructed_ThenDebugAssertFails()
        {
            Action create = () => new AndStopCriteria(null!, AnyCriterion());

            create.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenNullRightCriterion_WhenAndIsConstructed_ThenDebugAssertFails()
        {
            Action create = () => new AndStopCriteria(AnyCriterion(), null!);

            create.Should().Throw<DebugAssertException>();
        }

        private static IStopCriteria AnyCriterion() => new IterationsReachedStopCriteria(1);
#endif
    }
}
