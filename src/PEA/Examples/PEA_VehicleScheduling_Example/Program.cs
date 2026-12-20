using Pea;
using Pea.Configuration.Scenarios;
using System;
using System.Diagnostics;

namespace PEA_VehicleScheduling_Example
{
    class Program
    {
        static void Main(string[] args)
        {
            var tripList = TripLoader.LoadTrips(@"Data/Trips_Szeged.csv");
            var distances = DistanceLoader.LoadDistances(@"Data/Distances_Szeged.csv");

            var initData = new VSInitData(tripList, distances);

            var optimizer = Optimizer.Create();
            optimizer.Settings.AddSubProblem("VehicleScheduling", new VehicleScheduling(tripList.Count))
                .AddConflictDetector<VSConflictDetector>();

            optimizer.Settings.WithEntityType<VehicleSchedulingEntity>()
                .WithEvaluation<VSEvaluation>();    //TODO: WithCreator

            optimizer.Settings.WithFitness(f => f.Pareto(p => p.Minimize(0).AndMinimize(1)));

            optimizer.Settings.StopWhen(s => s.TimeoutElapsed(120 * 1000));

            optimizer.SetParameter(Pea.Engine.ParameterNames.IslandsCount, 1);



            //system.Settings.Random = typeof(FastRandom);  //-> PeaSettings


            //Evaluation = new VSEvaluation();
            //Evaluation.Init(initData);

            //var creator = new VSEntityCreator();
            //creator.Init(initData);

            //var conflictDetector = new VSConflictDetector();
            //conflictDetector.Init(initData);

            //Chromosome.Implementation.SortedSubset.SortedSubsetChromosomeValidator.ConflictDetector = conflictDetector;

            //var islandEngine = Island.IslandEngineFactory.Create(system.Settings.Build());
            ////islandEngine.EntityCreators.Add(creator, 1);

            //var algorithmFactory = new Algorithm.SteadyState();
            //var algorithm = algorithmFactory.GetAlgorithm(islandEngine);
            //islandEngine.Algorithm = algorithm;


            Stopwatch sw = Stopwatch.StartNew();


            var result = optimizer.Run(initData).GetAwaiter().GetResult();

            foreach (var reason in result.StopReasons)
            {
                Console.WriteLine(reason);
            }

            //try
            //{
            //    initData.Build();
            //    islandEngine.InitConflictDetectors(initData);
            //    algorithm.InitPopulation();
            //    var c = 0;
            //    while (true)
            //    {
            //        algorithm.RunOnce();
            //        var stopDecision = islandEngine.StopCriteria.MakeDecision(islandEngine, algorithm.Population);
            //        if (stopDecision.MustStop)
            //        {
            //            Console.WriteLine(stopDecision.Reasons[0]);
            //            break;
            //        }

            //        c++;
            //    }
            //}
            //catch (ApplicationException ex)
            //{
            //    Console.WriteLine(ex.Message);
            //}

            sw.Stop();
            var elapsed = sw.ElapsedMilliseconds;
            var entities = result.EvaluatedEntityCount;
            var speed = entities / (double)elapsed;
            Console.WriteLine($"Elapsed: {elapsed} Entities: {entities} ({speed} ent./ms)");

            //ResultWriter.WriteResults("VehicleSchedulingResults", algorithm.Population.Bests);

            Console.ReadLine();


        }
    }
}
