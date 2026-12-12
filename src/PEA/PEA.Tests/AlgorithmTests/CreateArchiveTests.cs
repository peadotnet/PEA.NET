using System;
using FluentAssertions;
using Pea.Algorithm;
using Pea.Fitness;
using Pea.Fitness.Implementation;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.AlgorithmTests
{
    public class CreateArchiveTests
    {
        [Theory]
        [InlineData(typeof(SteadyState))]
        [InlineData(typeof(GenerationalGenetic))]
        public void GivenAlgorithmFactory_WhenCreatingTheArchive_ThenItIsEmpty(Type factoryType)
        {
            var factory = (IAlgorithmFactory)Activator.CreateInstance(factoryType)!;

            var archive = factory.CreateArchive(TestComparers.AllMaximized(1));

            archive.Should().BeEmpty();
        }

        [Theory]
        [InlineData(typeof(SteadyState))]
        [InlineData(typeof(GenerationalGenetic))]
        public void GivenMinimizingComparer_WhenTheCreatedArchiveMerges_ThenItKeepsTheLowerValue(Type factoryType)
        {
            var lower = TestEntities.WithFitness(1.0);
            var factory = (IAlgorithmFactory)Activator.CreateInstance(factoryType)!;
            var archive = factory.CreateArchive(new FitnessComparer(new Objective(0, Goal.Minimize)));
            archive.TryMerge(TestEntities.WithFitness(2.0));

            archive.TryMerge(lower);

            archive.Should().Equal(lower);
        }
    }
}
