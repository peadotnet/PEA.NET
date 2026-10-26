using Pea.Entity;
using Pea.Fitness;
using Pea.Fitness.Implementation;
using Pea.Fitness.Implementation.MultiObjective;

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
            entity.SetFitness(new MultiObjectiveFitness(values));
            return entity;
        }
    }

    internal static class TestComparers
    {
        internal static IFitnessComparer AllMaximized(int objectiveCount) => FitnessComparer.CreateAllMaximized(objectiveCount);
    }
}
