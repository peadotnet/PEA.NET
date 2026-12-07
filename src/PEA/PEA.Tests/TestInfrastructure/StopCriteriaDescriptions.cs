using System;
using System.Globalization;
using System.Linq;
using Pea.StopCriteria;
using Pea.StopCriteria.Implementation;

namespace Pea.Tests.TestInfrastructure
{
    internal static class StopCriteriaDescriptions
    {
        internal static string Describe(IStopCriteria criteria) => criteria switch
        {
            null => "null",
            OrStopCriteria or => $"Or({Describe(or.Criteria1)}, {Describe(or.Criteria2)})",
            AndStopCriteria and => $"And({Describe(and.Criteria1)}, {Describe(and.Criteria2)})",
            IterationsReachedStopCriteria iterations => $"Iterations({iterations.Counter})",
            TimeOutStopCriteria timeout => $"Timeout({timeout.TimeoutMilliseconds})",
            FitnessLimitExceededStopCriteria limit => $"FitnessLimit({DescribeValues(limit.FitnessLimit.ToArray())})",
            _ => throw new ArgumentException($"No description for {criteria.GetType().Name}.", nameof(criteria))
        };

        internal static IStopCriteria[] Leaves(IStopCriteria criteria) => criteria switch
        {
            OrStopCriteria or => Leaves(or.Criteria1).Concat(Leaves(or.Criteria2)).ToArray(),
            AndStopCriteria and => Leaves(and.Criteria1).Concat(Leaves(and.Criteria2)).ToArray(),
            _ => new[] { criteria }
        };

        private static string DescribeValues(double[] values) =>
            string.Join(", ", values.Select(value => value.ToString(CultureInfo.InvariantCulture)));
    }
}
