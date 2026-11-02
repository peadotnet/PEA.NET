using System;
using System.Collections.Generic;
using Pea;
using Pea.Chromosome.Implementation.Permutation;
using Pea.Entity;
using Pea.Evaluation;
using Pea.Fitness.Implementation.MultiObjective;

namespace PEA_TSP_Example
{
    public class TSPEvaluation : EvaluationBase
    {
        public static readonly MultiKey Key = new MultiKey("TSP");

        public object counterLock = new object();
        public static int EntityCount = 0;

        List<SpatialPoint> TSPPoints;

        public TSPEvaluation(ParameterSet parameterSet) : base(parameterSet) { }

        public override void Init(IEvaluationInitData initData)
        {
            TSPPoints = ((TSPInitData) initData).TSPPoints;
        }

        protected override bool TryEvaluate(EntityBase entity, Span<double> fitness)
        {
            double totalDistance = 0.0;
            var tspEntity = (TSPEntity)entity;
            var chromosome = tspEntity.Chromosomes[Key[0]] as PermutationChromosome;
            var firstPoint = TSPPoints[chromosome.Genes[0]];
            var previousPoint = firstPoint;

            for (int i = 1; i < chromosome.Genes.Length; i++)
            {
                var point = TSPPoints[chromosome.Genes[i]];
                totalDistance += GetDistance(previousPoint, point);
                tspEntity.Phenotype.Add(previousPoint);
                previousPoint = point;
            }

            totalDistance += GetDistance(previousPoint, firstPoint);
            tspEntity.Phenotype.Add(previousPoint);

            fitness[0] = -1 * totalDistance; 
            tspEntity.TotalDistance = totalDistance;

            EntityCount++;

            return true;
        }

        public double GetDistance(SpatialPoint point1, SpatialPoint point2)
        {
            var latitudeDifference = point2.Latitude - point1.Latitude;
            var longitudeDifference = point2.Longitude - point1.Longitude;
            return Math.Sqrt(latitudeDifference * latitudeDifference + longitudeDifference * longitudeDifference);
        }
    }
}

