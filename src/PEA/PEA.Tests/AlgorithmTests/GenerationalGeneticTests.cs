using System;
using FluentAssertions;
using Pea.Algorithm;
using Pea.Population.Replacement;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.AlgorithmTests
{
    public class GenerationalGeneticTests
    {
        [Fact]
        public void GivenFactory_WhenApplyingTheParameters_ThenElitismIsOn()
        {
            var parameters = new ParameterSet();
            var factory = new GenerationalGenetic(TestComparers.AllMaximized(1), parameters);

            parameters.SetValueRange(factory.GetParameters(), ParameterSource.AlgorithmDefault);

            parameters.GetInt(Algorithm.ParameterNames.Elitism).Should().Be(1);
        }

        [Theory]
        [InlineData(1, typeof(ElitistReplacement))]
        [InlineData(0, typeof(ReinsertAll))]
        public void GivenElitismSetting_WhenGettingTheReinsertions_ThenItMatchesTheSetting(int elitism, Type expected)
        {
            var parameters = TestParameters.With(Algorithm.ParameterNames.Elitism, elitism);
            var factory = new GenerationalGenetic(TestComparers.AllMaximized(1), parameters);

            var reinsertions = factory.GetReinsertions();

            reinsertions.Should().Equal(expected);
        }

        [Fact]
        public void GivenUserTurnedElitismOff_WhenApplyingTheDefaults_ThenTheReinsertionIsReinsertAll()
        {
            var parameters = TestParameters.With(Algorithm.ParameterNames.Elitism, 0);
            var factory = new GenerationalGenetic(TestComparers.AllMaximized(1), parameters);
            parameters.SetValueRange(factory.GetParameters(), ParameterSource.AlgorithmDefault);

            var reinsertions = factory.GetReinsertions();

            reinsertions.Should().Equal(typeof(ReinsertAll));
        }
    }
}
