using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using Pea.Chromosome;
using Pea.Chromosome.Implementation.SortedSubset;
using Pea.Configuration.Implementation;
using Pea.Rnd;
using Xunit;

namespace Pea.Tests.ChromosomeTests.SortedSubsetTests
{
    public class SortedSubsetFactoryTests
    {
        [Fact]
        public void GivenNeighborhoodDetectorsInAConflictDetectorList_WhenCreate_ThenEveryOperatorGetsThem()
        {
            var first = new DifferentParityConflictDetector();
            var second = new DifferentParityConflictDetector();
            var conflictDetectors = new List<IConflictDetector> { first, second };

            var factory = new SortedSubset(new FastRandom(1), ParameterSet(), conflictDetectors);

            DetectorListsOf(factory).Should().NotBeEmpty()
                .And.OnlyContain(detectors => detectors.SequenceEqual(new INeighborhoodConflictDetector[] { first, second }));
        }

        private static IEnumerable<IList<INeighborhoodConflictDetector>> DetectorListsOf(SortedSubset factory)
        {
            var creators = factory.GetCreators().Cast<SortedSubsetLeftToRightCreator>().Select(creator => creator.ConflictDetectors);
            var operators = factory.GetCrossovers().Concat<object>(factory.GetMutations())
                .Cast<SortedSubsetOperatorBase>().Select(op => op.ConflictDetectors);
            return creators.Concat(operators).ToList();
        }

        private static ParameterSet ParameterSet()
        {
            var parameterSet = new ParameterSet();
            parameterSet.SetValue(ParameterNames.ProblemSize, 20, ParameterSource.UserSetting);
            return parameterSet;
        }
    }
}
