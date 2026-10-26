namespace Pea.Configuration.Scenarios
{
    public class VehicleScheduling : IScenario
    {
        public int TripsCount { get; set; }

        public VehicleScheduling(int tripsCount)
        {
            TripsCount = tripsCount;
        }

        public SubProblemBuilder Apply(string key, SubProblemBuilder subProblemBuilder)
        {
            return subProblemBuilder
                .WithEncoding<Chromosome.SortedSubset>(key)
                .WithAlgorithm<Algorithm.SteadyState>()
                .SetParameter(Algorithm.ParameterNames.PopulationSize, TripsCount / 10)
                .SetParameter(Chromosome.ParameterNames.MutationProbability, 0.1)
                .SetParameter(Population.ParameterNames.TournamentSize, 2)
                .SetParameter(Algorithm.ParameterNames.FitnessLength, 2)
                .SetParameter("ProblemSize", TripsCount)
                .SetParameter(Engine.ParameterNames.IslandsCount, 1);// Math.Floor(Math.Sqrt(TripsCount)));


                //.WithConflictDetector<VSConflictDetector>()
                //.WithCreator<VSEntityCreator>()

                //.WithFitness<Pea.Fitness.ParetoMultiobjective>()
                //.AddSelection<Pea.Selection.TournamentSelection>()
                //.AddReinsertion<Pea.Reinsertion.ReplaceWorstParentWithBestChildrenReinsertion>()

            //.WithConflictDetector<VSConflictDetector>()
            //.WithCreator<VSEntityCreator>()
            //.WithEvaluation<VSEvaluation>()

            //.WithFitness<Pea.Fitness.ParetoMultiobjective>()
            //.AddSelection<Pea.Selection.TournamentSelection>()
            //.AddReinsertion<Pea.Reinsertion.ReplaceWorstParentWithBestChildrenReinsertion>()

            //.SetParameter(Algorithm.ParameterNames.MaxNumberOfEntities, 2500) //->ProblemType
            //.SetParameter(Algorithm.ParameterNames.MutationProbability, 0.5) //->ProblemType
            //.SetParameter(Pea.Selection.ParameterNames.TournamentSize, 2)  //->Algorithm
            //.SetParameter(Island.ParameterNames.ArchipelagosCount, 1)
            //.SetParameter(Island.ParameterNames.IslandsCount, 1)
            //.SetParameter(Island.ParameterNames.EvaluatorsCount, 2) //-> Algorithm
            //.SetParameter(Chromosome.ParameterNames.ConflictReducingProbability, 0.5) //->ChromosomeFactory
            //.SetParameter(Chromosome.ParameterNames.FailedCrossoverRetryCount, 20) //->ChromosomeFactory
            //.SetParameter(Chromosome.ParameterNames.FailedMutationRetryCount, 10); //->ChromosomeFactory

        }
    }
}
