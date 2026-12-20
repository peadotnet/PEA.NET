using System;
using System.Collections.Generic;
using FluentAssertions;
using Pea.Algorithm;
using Pea.Configuration.Implementation;
using Pea.Entity;
using Pea.Fitness;
using Pea.Population;
using Pea.Rnd;
using Pea.StopCriteria;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.AlgorithmTests
{
    public class AlgorithmFactoryTests
    {
        [Fact]
        public void GivenNoComparer_WhenConstructing_ThenTheComparerIsReportedMissing()
        {
            Action construct = () => new TestFactory(null!, new ParameterSet());

            construct.Should().Throw<ArgumentNullException>().WithParameterName("fitnessComparer");
        }

        [Fact]
        public void GivenNoParameters_WhenConstructing_ThenTheParametersAreReportedMissing()
        {
            Action construct = () => new TestFactory(TestComparers.AllMaximized(1), null!);

            construct.Should().Throw<ArgumentNullException>().WithParameterName("parameters");
        }

        [Fact]
        public void GivenFactoryComparer_WhenCreatingTheAlgorithm_ThenTheAlgorithmUsesThatComparer()
        {
            var comparer = TestComparers.AllMaximized(1);
            var factory = new TestFactory(comparer, new ParameterSet());

            var algorithm = CreateAlgorithm(factory);

            algorithm.FitnessComparer.Should().BeSameAs(comparer);
        }

        [Fact]
        public void GivenOverriddenPopulationCreation_WhenCreatingTheAlgorithm_ThenTheAlgorithmWorksOnThatPopulation()
        {
            var population = TestPopulations.Of(TestEntities.WithFitness(1.0));
            var factory = new TestFactory(TestComparers.AllMaximized(1), new ParameterSet(), population);

            var algorithm = CreateAlgorithm(factory);

            algorithm.Population.Should().BeSameAs(population);
        }

        [Theory]
        [InlineData(typeof(SteadyState))]
        [InlineData(typeof(GenerationalGenetic))]
        public void GivenParametersWithoutTheAlgorithmDefaults_WhenConstructing_ThenNoParameterIsRead(Type factoryType)
        {
            Action construct = () => TestAlgorithmFactories.Create(factoryType, TestComparers.AllMaximized(1), new ParameterSet());

            construct.Should().NotThrow();
        }

        [Theory]
        [InlineData(typeof(SteadyState))]
        [InlineData(typeof(GenerationalGenetic))]
        public void GivenFamily_WhenApplyingTheParameters_ThenOneEvaluatorIsTheDefault(Type factoryType)
        {
            var parameters = new ParameterSet();
            var factory = TestAlgorithmFactories.Create(factoryType, TestComparers.AllMaximized(1), parameters);

            parameters.SetValueRange(factory.GetParameters(), ParameterSource.AlgorithmDefault);

            parameters.GetInt(Pea.Engine.ParameterNames.EvaluatorsCount).Should().Be(1);
        }

        [Theory]
        [InlineData(Algorithm.ParameterNames.PopulationSize, 100)]
        [InlineData(Pea.Population.ParameterNames.TournamentSize, 4)]
        [InlineData(Pea.Population.ParameterNames.ReductionRate, 0.9)]
        [InlineData(Pea.Engine.ParameterNames.EvaluatorsCount, 1)]
        public void GivenFamilyWithoutOwnDefaults_WhenApplyingTheParameters_ThenTheCommonDefaultIsSet(string parameterName, double expected)
        {
            var parameters = new ParameterSet();
            var factory = new TestFactory(TestComparers.AllMaximized(1), parameters);

            parameters.SetValueRange(factory.GetParameters(), ParameterSource.AlgorithmDefault);

            parameters.GetValue(parameterName).Should().Be(expected);
        }

        [Theory]
        [InlineData(Algorithm.ParameterNames.PopulationSize)]
        [InlineData(Algorithm.ParameterNames.SelectionRate)]
        public void GivenFamilyDefault_WhenApplyingTheParameters_ThenTheFamilysValueIsSet(string parameterName)
        {
            var parameters = new ParameterSet();
            var factory = new TestFactory(TestComparers.AllMaximized(1), parameters);
            factory.FamilyDefaults.Add(new PeaSettingsNamedValue(parameterName, 7));

            parameters.SetValueRange(factory.GetParameters(), ParameterSource.AlgorithmDefault);

            parameters.GetInt(parameterName).Should().Be(7);
        }

        private static IAlgorithm CreateAlgorithm(AlgorithmFactory factory) =>
            factory.CreateAlgorithm(new SimpleProvider<IEntityCreator>().Add(new NoEntityCreator(), 1.0), _ => { }, () => new StopDecision(false));

        private sealed class TestFactory : AlgorithmFactory
        {
            private readonly IPopulation? _population;

            public IList<PeaSettingsNamedValue> FamilyDefaults { get; } = new List<PeaSettingsNamedValue>();

            public TestFactory(IFitnessComparer fitnessComparer, ParameterSet parameters, IPopulation? population = null)
                : base(fitnessComparer, parameters)
            {
                _population = population;
            }

            protected override IAlgorithm CreateAlgorithmCore(IProvider<IEntityCreator> entityCreators, IPopulation population, Action<IEntityList> mergeToBests, Func<StopDecision> makeStopDecision) =>
                new StubAlgorithm { Population = population };

            protected override IPopulation CreatePopulation() => _population ?? TestPopulations.Of();

            public override IList<Type> GetReinsertions() => new List<Type>();

            protected override IEnumerable<PeaSettingsNamedValue> GetParametersCore() => FamilyDefaults;
        }
    }
}
