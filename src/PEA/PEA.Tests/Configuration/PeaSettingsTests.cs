using System;
using FluentAssertions;
using Pea.Configuration.Implementation;
using Pea.Fitness;
using Pea.StopCriteria;
using Pea.Tests.AlgorithmTests;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.Configuration
{
    public class PeaSettingsTests
    {
        [Fact]
        public void GivenFitnessDescription_WhenGetIslandSettings_ThenTheIslandSettingsCarryIt()
        {
            var fitness = new FitnessDescription(new[] { new ObjectiveDescription(0, Goal.Minimize, null) });
            var settings = new PeaSettings { Fitness = fitness };

            var islandSettings = settings.GetIslandSettings(new MultiKey("A"));

            islandSettings.Fitness.Should().BeSameAs(fitness);
        }

        [Fact]
        public void GivenEvaluationAndStopCriteria_WhenGetIslandSettings_ThenTheIslandSettingsCarryThem()
        {
            var criteria = new RecordingStopCriteria(new StopDecision(true));
            var settings = new PeaSettings { Evaluation = typeof(TestEvaluation), StopCriteria = criteria };

            var islandSettings = settings.GetIslandSettings(new MultiKey("A"));

            islandSettings.Evaluation.Should().Be(typeof(TestEvaluation));
            islandSettings.StopCriteria.Should().BeSameAs(criteria);
        }

        [Fact]
        public void GivenNoStopCriteria_WhenReadingThem_ThenTheExceptionNamesThem()
        {
            var settings = new PeaSettings();

            Action read = () => _ = settings.StopCriteria;

            read.Should().Throw<InvalidOperationException>().WithMessage("*StopCriteria*");
        }
    }
}
