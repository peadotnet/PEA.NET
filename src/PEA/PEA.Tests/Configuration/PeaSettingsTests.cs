using FluentAssertions;
using Pea.Configuration.Implementation;
using Pea.Fitness;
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
    }
}
