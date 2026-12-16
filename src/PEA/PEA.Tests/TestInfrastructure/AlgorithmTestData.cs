using System;
using Pea.Algorithm;
using Pea.Fitness;

namespace Pea.Tests.TestInfrastructure
{
    internal static class TestAlgorithmFactories
    {
        internal static AlgorithmFactory Create(Type factoryType, IFitnessComparer fitnessComparer, ParameterSet parameters) =>
            (AlgorithmFactory)Activator.CreateInstance(factoryType, fitnessComparer, parameters)!;
    }
}
