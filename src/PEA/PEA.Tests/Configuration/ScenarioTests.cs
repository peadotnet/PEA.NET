using Pea.Chromosome;
using Pea.Configuration;
using Pea.Configuration.Scenarios;
using Xunit;

namespace Pea.Tests.Configuration
{
    public class ScenarioTests
    {
        [Fact]
        public void TravelingSalesmanProblem_Apply_ShouldCreateSettings()
        {
            var settings = new PeaSettingsBuilder();
            settings.AddSubProblem("Berlin52", new TravelingSalesman(52))
                .AddConflictDetector<AllRightConflictDetector>();
            settings.StopWhen(s => s.TimeoutElapsed(10000));
        }

        [Fact]
        public void VehicleSchedulingProblem_Apply_ShouldCreateSettings()
        {
            var settings = new PeaSettingsBuilder();
            settings.AddSubProblem("Scheduling", new VehicleScheduling(2200))
                .AddConflictDetector<AllRightConflictDetector>();
        }


    }
}
