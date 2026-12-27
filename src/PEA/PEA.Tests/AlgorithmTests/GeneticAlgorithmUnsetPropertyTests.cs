using System;
using FluentAssertions;
using Pea.Algorithm.Implementation;
using Pea.Entity;
using Pea.Rnd;
using Pea.StopCriteria;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.AlgorithmTests
{
    public class GeneticAlgorithmUnsetPropertyTests
    {
        [Theory]
        [InlineData(nameof(GeneticAlgorithmBase.Selections))]
        [InlineData(nameof(GeneticAlgorithmBase.Replacements))]
        [InlineData(nameof(GeneticAlgorithmBase.EntityCrossover))]
        [InlineData(nameof(GeneticAlgorithmBase.EntityMutation))]
        public void GivenPropertyNotSet_WhenReadingIt_ThenTheExceptionNamesIt(string propertyName)
        {
            var algorithm = NewAlgorithm();

            Action read = () => PropertyReading.Read(algorithm, propertyName);

            read.Should().Throw<InvalidOperationException>().WithMessage($"*{propertyName}*");
        }

        [Fact]
        public void GivenNoEvaluationCallback_WhenInitializingThePopulation_ThenItThrowsInvalidOperation()
        {
            var algorithm = NewAlgorithm();
            var entities = new EntityList(1);
            entities.Add(TestEntities.WithFitness(1.0));

            Action initialize = () => algorithm.InitPopulation(entities);

            initialize.Should().Throw<InvalidOperationException>();
        }

        private static SimpleSteadyStateGeneticAlgorithm NewAlgorithm()
        {
            var parameters = TestParameters.With(Algorithm.ParameterNames.PopulationInitTimeout, 1000);
            var population = TestPopulations.Of(TestEntities.WithFitness(1.0));

            return new SimpleSteadyStateGeneticAlgorithm(parameters, new SimpleProvider<IEntityCreator>(), population, _ => { }, () => new StopDecision(false));
        }
    }
}
