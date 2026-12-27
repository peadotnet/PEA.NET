using System;
using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using Pea.Chromosome;
using Pea.Chromosome.Implementation.Permutation;
using Pea.Rnd;
using Xunit;

namespace Pea.Tests.ChromosomeTests.PermutationTests
{
    public class PermutationProbabilisticModelTests
    {
        [Fact]
        public void GivenUntrainedUnivariateModel_WhenGetSample_ThenItThrowsInvalidOperation()
        {
            var model = new UnivariateModel();

            Action sample = () => model.GetSample();

            sample.Should().Throw<InvalidOperationException>();
        }

        [Fact]
        public void GivenUntrainedUnivariateModel_WhenRemove_ThenItThrowsInvalidOperation()
        {
            var model = new UnivariateModel();

            Action remove = () => model.Remove(PermutationTestData.CreateTestChromosome1());

            remove.Should().Throw<InvalidOperationException>();
        }

        [Fact]
        public void GivenUnivariateModelOfOnePermutation_WhenGetSample_ThenTheSampleIsThatPermutation()
        {
            var learned = PermutationTestData.CreateTestChromosome1();
            var model = new UnivariateModel();
            model.Learn(Copies(learned));

            var sample = model.GetSample();

            GenesOf(sample).Should().Equal(learned.Genes);
        }

        [Fact]
        public void GivenTrainedUnivariateModel_WhenLearningAgain_ThenOnlyTheNewPermutationsCount()
        {
            var relearned = PermutationTestData.CreateTestChromosome2();
            var model = new UnivariateModel();
            model.Learn(Copies(PermutationTestData.CreateTestChromosome1()));

            model.Learn(Copies(relearned));

            GenesOf(model.GetSample()).Should().Equal(relearned.Genes);
        }

        [Fact]
        public void GivenUntrainedPrecedenceMatrixModel_WhenGetSample_ThenItThrowsInvalidOperation()
        {
            var model = new PrecedenceMatrixModel(new FastRandom(1), new ParameterSet());

            Action sample = () => model.GetSample();

            sample.Should().Throw<InvalidOperationException>();
        }

        private static List<IChromosome> Copies(PermutationChromosome chromosome) => Enumerable.Repeat<IChromosome>(chromosome, 3).ToList();

        private static int[] GenesOf(IChromosome chromosome) => ((PermutationChromosome)chromosome).Genes;

        private sealed class UnivariateModel : PermutationUnivariateModel
        {
            public UnivariateModel() : base(new FastRandom(1), new ParameterSet())
            {
            }
        }
    }
}
