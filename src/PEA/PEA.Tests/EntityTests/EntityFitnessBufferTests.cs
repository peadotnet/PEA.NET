using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using FluentAssertions;
using Pea.Fitness.Implementation.MultiObjective;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.EntityTests
{
    public class EntityFitnessBufferTests
    {
        [Fact]
        public void GivenNewEntity_WhenReadingFitnessValues_ThenTheyAreEmpty()
        {
            new PlainEntity().FitnessValues.IsEmpty.Should().BeTrue();
        }

        [Fact]
        public void GivenLength_WhenPreparingFitness_ThenEveryElementIsNaN()
        {
            var fitness = new PlainEntity().PrepareFitness(3);

            fitness.ToArray().Should().Equal(double.NaN, double.NaN, double.NaN);
        }

        [Fact]
        public void GivenPreparedFitness_WhenPreparedAgain_ThenTheSameMemoryIsRefilledWithNaN()
        {
            var entity = new PlainEntity();
            var first = entity.PrepareFitness(2);
            first[0] = 1.0;

            var second = entity.PrepareFitness(2);

            Unsafe.AreSame(ref MemoryMarshal.GetReference(first), ref MemoryMarshal.GetReference(second)).Should().BeTrue();
            double.IsNaN(second[0]).Should().BeTrue();
        }

        [Fact]
        public void GivenValuesWrittenIntoPreparedFitness_WhenReadingFitnessValues_ThenTheyAppear()
        {
            var entity = new PlainEntity();
            var fitness = entity.PrepareFitness(2);
            fitness[0] = 1.5;
            fitness[1] = -2.0;

            entity.FitnessValues.ToArray().Should().Equal(1.5, -2.0);
        }

        [Fact]
        public void GivenFitnessObject_WhenFitnessIsSet_ThenItsValuesAreCopiedIntoTheBuffer()
        {
            var entity = new PlainEntity();

            entity.SetFitness(new MultiObjectiveFitness(new[] { 3.0, 4.0 }));

            entity.FitnessValues.ToArray().Should().Equal(3.0, 4.0);
        }

        [Fact]
        public void GivenEntityWithFitness_WhenCloned_ThenTheCloneHasNoFitnessValues()
        {
            var entity = TestEntities.WithFitness(1.0);

            var clone = entity.Clone(false);

            clone.FitnessValues.IsEmpty.Should().BeTrue();
        }

#if DEBUG
        [Fact]
        public void GivenZeroLength_WhenPreparingFitness_ThenDebugAssertFails()
        {
            Action prepare = () => new PlainEntity().PrepareFitness(0);

            prepare.Should().Throw<DebugAssertException>();
        }

        [Fact]
        public void GivenPreparedFitness_WhenPreparedWithAnotherLength_ThenDebugAssertFails()
        {
            var entity = new PlainEntity();
            entity.PrepareFitness(2);

            Action prepare = () => entity.PrepareFitness(3);

            prepare.Should().Throw<DebugAssertException>();
        }
#endif
    }
}
