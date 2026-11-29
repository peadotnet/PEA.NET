using System;
using System.Text.Json;
using FluentAssertions;
using Pea.Configuration.Implementation;
using Pea.Fitness;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.Configuration
{
    public class FitnessDescriptionJsonTests
    {
        [Fact]
        public void GivenLevelsAndParetoMembers_WhenJsonRoundTripped_ThenTheDescriptionIsEquivalent()
        {
            var description = new FitnessDescription(
                new[] { new ObjectiveDescription(0, Goal.Minimize, 0.5) },
                new[]
                {
                    new ParetoMemberDescription(new[] { new ObjectiveDescription(1, Goal.Maximize, null), new ObjectiveDescription(2, Goal.Minimize, 0.01) }),
                    new ParetoMemberDescription(new[] { new ObjectiveDescription(3, Goal.Maximize, null) }),
                });

            var roundTripped = JsonSerializer.Deserialize<FitnessDescription>(JsonSerializer.Serialize(description));

            roundTripped.Should().BeEquivalentTo(description, options => options.WithStrictOrdering());
        }

#if DEBUG
        [Fact]
        public void GivenJsonWithNegativeIndex_WhenDeserialized_ThenDebugAssertFails()
        {
            var json = JsonSerializer.SerializeToNode(new FitnessDescription(new[] { new ObjectiveDescription(0, Goal.Maximize, null) }))!;
            json["Levels"]![0]!["Index"] = -1;

            Action deserialize = () => json.Deserialize<FitnessDescription>();

            deserialize.Should().Throw<DebugAssertException>();
        }
#endif
    }
}
