using System.Linq;
using Pea.Entity;
using Pea.Fitness;
using Pea.Fitness.Implementation;

namespace Pea.Tests.TestInfrastructure
{
    internal sealed class PlainEntity : EntityBase
    {
        public PlainEntity() : base(1)
        {
        }
    }

    internal static class TestEntities
    {
        internal static PlainEntity WithFitness(params double[] values)
        {
            var entity = new PlainEntity();
            values.CopyTo(entity.PrepareFitness(values.Length));
            return entity;
        }
    }

    internal static class TestComparers
    {
        internal static IFitnessComparer AllMaximized(int objectiveCount)
        {
            if (objectiveCount == 1)
            {
                return new FitnessComparer(new Objective(0));
            }

            var members = Enumerable.Range(0, objectiveCount).Select(index => (TotalCriterion)new Objective(index)).ToArray();
            return new FitnessComparer(new Pareto(members));
        }
    }
}
