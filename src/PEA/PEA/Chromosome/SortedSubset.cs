using System.Collections.Generic;
using System.Linq;
using Pea.Chromosome.Implementation.SortedSubset;
using Pea.Configuration.Implementation;
using Pea.Engine;
using Pea.Rnd;

namespace Pea.Chromosome
{
    public class SortedSubset : ChromosomeFactory, IChromosomeFactory<SortedSubsetChromosome>
    {
        private IList<INeighborhoodConflictDetector> ConflictDetectors { get; }

        private readonly List<IChromosomeCreator> _creators;
        private readonly List<ICrossover> _crossovers;
        private readonly List<IMutation> _mutations;

        public SortedSubset(IRandom random, IParameterSet parameterSet, IList<IConflictDetector> conflictDetectors)
        {
            var size = parameterSet.GetInt("ProblemSize");

            parameterSet.SetValueRange(GetParameters(), ParameterSource.ChromosomeOperationDefault);

            ConflictDetectors = conflictDetectors.Cast<INeighborhoodConflictDetector>().ToList();

            _creators = new List<IChromosomeCreator>()
            {
                new SortedSubsetLeftToRightCreator(size, random, ConflictDetectors)
            };

            _crossovers = new List<ICrossover>()
            {
                new TwoPointCrossover(random, parameterSet, ConflictDetectors),
                new OnePointCrossover(random, parameterSet, ConflictDetectors)
            };

            _mutations = new List<IMutation>()
            {
                //new CreateNewSectionMutation(random, parameterSet, conflictDetector),
                new EliminateSectionMutation(random, parameterSet, ConflictDetectors),
                new ReplaceOneGeneMutation(random, parameterSet, ConflictDetectors),
                new SwapThreeRangeMutation(random, parameterSet, ConflictDetectors),
                new SwapTwoRangeMutation(random, parameterSet, ConflictDetectors)
            };
        }

        public IChromosomeFactory<SortedSubsetChromosome> AddCrossovers(IEnumerable<ICrossover<SortedSubsetChromosome>> crossovers)
        {
            _crossovers.AddRange(crossovers);
            return this;
        }

        public IChromosomeFactory<SortedSubsetChromosome> AddCreators(IEnumerable<IChromosomeCreator<SortedSubsetChromosome>> creators)
        {
            throw new System.NotImplementedException();
        }

        public IChromosomeFactory<SortedSubsetChromosome> AddMutations(IEnumerable<IMutation<SortedSubsetChromosome>> mutations)
        {
            _mutations.AddRange(mutations);
            return this;
        }

        public IEnumerable<PeaSettingsNamedValue> GetParameters()
        {
            return new List<PeaSettingsNamedValue>()
            {
                new PeaSettingsNamedValue(ParameterNames.ConflictReducingProbability, 0.5),
                new PeaSettingsNamedValue(ParameterNames.FailedCrossoverRetryCount, 10),
                new PeaSettingsNamedValue(ParameterNames.FailedMutationRetryCount, 20),
                new PeaSettingsNamedValue(ParameterNames.MutationProbability, 0.1),
                new PeaSettingsNamedValue(ParameterNames.MutationIntensity, 0.1)
            };
        }

        public IList<IChromosomeCreator> GetCreators()
        {
            return _creators;
        }

        public IList<ICrossover> GetCrossovers()
        {
            return _crossovers;
        }

        public IList<IMutation> GetMutations()
        {
            return _mutations;
        }

        public override IEngine Apply(IEngine engine)
        {
            engine.Parameters.SetValueRange(GetParameters(), ParameterSource.ChromosomeOperationDefault);
            return engine;
        }
    }
}
