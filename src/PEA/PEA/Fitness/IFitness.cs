using Pea.Entity;
using System.Collections.Generic;

namespace Pea.Fitness
{
	public interface IFitness
    {
        EntityBase Entity { get; set; }
        bool IsEquivalent(IFitness other);
        bool IsLethal();
        IReadOnlyList<double> Value { get; }
        double ConstraintViolation { get; }
    }
}
