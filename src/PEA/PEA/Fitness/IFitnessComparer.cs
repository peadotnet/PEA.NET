using Pea.Entity;
using System;
using System.Collections.Generic;

namespace Pea.Fitness
{
    public interface IFitnessComparer
    {
        /// <summary>
        /// Compare two fitness value
        /// </summary>
        /// <returns>1 if y is strictly better than x, -1 if x strictly better than y, 0 otherwise (equal or non-dominated)</returns>
        int Compare(ReadOnlySpan<double> x, ReadOnlySpan<double> y);

        /// <summary>
        /// Compare two entity based on their Fitness
        /// </summary>
        /// <returns>1 if y is strictly better than x, -1 if x strictly better than y, 0 otherwise (equal or non-dominated)</returns>
        int Compare(EntityBase x, EntityBase y);

        bool IsMultiObjective { get; }

        int FitnessLength { get; }

        bool MergeToBests(IList<EntityBase> bests, EntityBase entity);
    }
}
