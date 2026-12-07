using FluentAssertions;
using Pea.Configuration;
using Pea.Configuration.Implementation;
using Pea.Configuration.StopCriteria;
using Xunit;
using static Pea.Tests.TestInfrastructure.StopCriteriaDescriptions;

namespace Pea.Tests.Configuration
{
    public class StopCriteriaDefinitionTests
    {
        [Fact]
        public void GivenADefinition_WhenOrAnotherCriterion_ThenEitherCriterionStopsTheRun()
        {
            var settings = BuildWithStop(s => s.TimeoutElapsed(1000).Or().IterationsReached(2));

            Describe(settings.StopCriteria).Should().Be("Or(Timeout(1000), Iterations(2))");
        }

        [Fact]
        public void GivenADefinition_WhenAndAnotherCriterion_ThenBothCriteriaMustStopTheRun()
        {
            var settings = BuildWithStop(s => s.TimeoutElapsed(1000).And().IterationsReached(2));

            Describe(settings.StopCriteria).Should().Be("And(Timeout(1000), Iterations(2))");
        }

        [Fact]
        public void GivenAnOrDefinition_WhenAndAnotherCriterion_ThenTheOrDefinitionIsTheLeftOperand()
        {
            var settings = BuildWithStop(s => s.IterationsReached(1).Or().IterationsReached(2).And().IterationsReached(3));

            Describe(settings.StopCriteria).Should().Be("And(Or(Iterations(1), Iterations(2)), Iterations(3))");
        }

        [Fact]
        public void GivenADefinition_WhenOrConfiguredCriteria_ThenTheConfiguredCriteriaFormTheRightOperand()
        {
            var settings = BuildWithStop(s => s.TimeoutElapsed(600000).Or(n => n.TimeoutElapsed(100000).And().FitnessLimitExceeded(1.0)));

            Describe(settings.StopCriteria).Should().Be("Or(Timeout(600000), And(Timeout(100000), FitnessLimit(1)))");
        }

        [Fact]
        public void GivenADefinition_WhenAndConfiguredCriteria_ThenTheConfiguredCriteriaFormTheRightOperand()
        {
            var settings = BuildWithStop(s => s.IterationsReached(1).And(n => n.IterationsReached(2).Or().IterationsReached(3)));

            Describe(settings.StopCriteria).Should().Be("And(Iterations(1), Or(Iterations(2), Iterations(3)))");
        }

        [Fact]
        public void GivenNullConfigure_WhenOr_ThenThrowsArgumentNull()
        {
            var builder = new PeaSettingsBuilder();

            Action stopWhen = () => builder.StopWhen(s => s.TimeoutElapsed(1000).Or(null!));

            stopWhen.Should().Throw<ArgumentNullException>().WithParameterName("configure");
        }

        [Fact]
        public void GivenConfigureReturningNull_WhenOr_ThenThrowsArgument()
        {
            var builder = new PeaSettingsBuilder();

            Action stopWhen = () => builder.StopWhen(s => s.TimeoutElapsed(1000).Or(n => null!));

            stopWhen.Should().ThrowExactly<ArgumentException>().WithParameterName("configure");
        }

        [Fact]
        public void GivenNullConfigure_WhenAnd_ThenThrowsArgumentNull()
        {
            var builder = new PeaSettingsBuilder();

            Action stopWhen = () => builder.StopWhen(s => s.TimeoutElapsed(1000).And(null!));

            stopWhen.Should().Throw<ArgumentNullException>().WithParameterName("configure");
        }

        [Fact]
        public void GivenConfigureReturningNull_WhenAnd_ThenThrowsArgument()
        {
            var builder = new PeaSettingsBuilder();

            Action stopWhen = () => builder.StopWhen(s => s.TimeoutElapsed(1000).And(n => null!));

            stopWhen.Should().ThrowExactly<ArgumentException>().WithParameterName("configure");
        }

        [Fact]
        public void GivenADefinition_WhenOrAnotherCriterion_ThenTheOriginalDefinitionIsUnchanged()
        {
            var settings = BuildWithStop(s =>
            {
                var timeout = s.TimeoutElapsed(1000);
                timeout.Or().IterationsReached(5);
                return timeout;
            });

            Describe(settings.StopCriteria).Should().Be("Timeout(1000)");
        }

        [Fact]
        public void GivenTheBuilderReturnedByOr_WhenCompletedTwice_ThenTheFirstCompletionDoesNotAffectTheSecond()
        {
            var settings = BuildWithStop(s =>
            {
                var orBuilder = s.TimeoutElapsed(1000).Or();
                orBuilder.IterationsReached(5);
                return orBuilder.TimeoutElapsed(2000);
            });

            Describe(settings.StopCriteria).Should().Be("Or(Timeout(1000), Timeout(2000))");
        }

        [Fact]
        public void GivenACombinedDefinition_WhenCreatedTwice_ThenTheCreationsShareNoCriterion()
        {
            var builder = new PeaSettingsBuilder().StopWhen(s => s.TimeoutElapsed(1000).Or().IterationsReached(5));
            var first = Leaves(builder.Build().StopCriteria);

            var second = Leaves(builder.Build().StopCriteria);

            second.Should().NotIntersectWith(first);
        }

        private static PeaSettings BuildWithStop(Func<StopCriteriaBuilder, StopCriteriaDefinition> configure)
        {
            return new PeaSettingsBuilder().StopWhen(configure).Build();
        }
    }
}
