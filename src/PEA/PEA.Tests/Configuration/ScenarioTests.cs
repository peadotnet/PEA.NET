using FluentAssertions;
using Pea.Chromosome;
using Pea.Configuration;
using Pea.Configuration.Scenarios;
using Pea.Tests.ChromosomeTests.SortedSubsetTests;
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
                .AddConflictDetector<DifferentParityConflictDetector>();
            settings.StopWhen(s => s.TimeoutElapsed(10000));
        }

        [Fact]
        public void VehicleSchedulingProblem_Apply_ShouldCreateSettings()
        {
            var settings = new PeaSettingsBuilder();
            settings.AddSubProblem("Scheduling", new VehicleScheduling(2200))
                .AddConflictDetector<DifferentParityConflictDetector>();
        }

        [Fact]
        public void GivenTravelingSalesman_WhenApply_ThenTheProblemSizeIsTheNumberOfCities()
        {
            var builder = new TravelingSalesman(52).Apply("tour", new SubProblemBuilder());

            var parameters = ParametersOf(builder);

            parameters.GetInt(ParameterNames.ProblemSize).Should().Be(52);
        }

        [Fact]
        public void GivenVehicleScheduling_WhenApply_ThenTheProblemSizeIsTheNumberOfTrips()
        {
            var builder = new VehicleScheduling(2200).Apply("schedule", new SubProblemBuilder());

            var parameters = ParametersOf(builder);

            parameters.GetInt(ParameterNames.ProblemSize).Should().Be(2200);
        }

        private static ParameterSet ParametersOf(SubProblemBuilder builder) =>
            new ParameterSet(builder.Build().ParameterSet, ParameterSource.UserSetting);
    }
}
