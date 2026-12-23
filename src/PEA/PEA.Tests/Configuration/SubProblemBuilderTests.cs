using FluentAssertions;
using Pea.Chromosome;
using Pea.Configuration;
using Xunit;

namespace Pea.Tests.Configuration
{
    public class SubProblemBuilderTests
    {
        [Fact]
        public void GivenTheEncodingMethod_WhenInspected_ThenItAcceptsOnlyChromosomeFactories()
        {
            var method = typeof(SubProblemBuilder).GetMethod(nameof(SubProblemBuilder.WithEncoding))!;

            var constraints = method.GetGenericArguments()[0].GetGenericParameterConstraints();

            constraints.Should().Equal(typeof(IChromosomeFactory));
        }
    }
}
