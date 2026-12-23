using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FluentAssertions;
using Pea.Algorithm;
using Pea.Chromosome;
using Pea.Engine;
using Xunit;

namespace Pea.Tests.EngineTests
{
    public class EngineApiSurfaceTests
    {
        [Fact]
        public void GivenTheEngineInterface_WhenInspected_ThenItOffersNoAlgorithm()
        {
            var algorithm = typeof(IEngine).GetProperty("Algorithm");

            algorithm.Should().BeNull();
        }

        [Fact]
        public void GivenTheIslandEngine_WhenInspected_ThenItIsNotPublic()
        {
            var isPublic = typeof(IslandEngine).IsPublic;

            isPublic.Should().BeFalse();
        }

        [Fact]
        public void GivenTheAlgorithmInterface_WhenInspected_ThenItOffersNoFitnessComparer()
        {
            var fitnessComparer = typeof(IAlgorithm).GetProperty("FitnessComparer");

            fitnessComparer.Should().BeNull();
        }

        [Fact]
        public void GivenTheChromosomeTypes_WhenInspected_ThenNoneOfThemRefersToTheEngine()
        {
            var chromosomeTypes = typeof(IChromosomeFactory).Assembly.GetTypes()
                .Where(type => IsInNamespace(type, "Pea.Chromosome"));

            var referringTypes = chromosomeTypes
                .Where(type => TypesInTheDeclarationOf(type).Any(used => IsInNamespace(used, "Pea.Engine")));

            referringTypes.Should().BeEmpty();
        }

        [Fact]
        public void GivenTheIslandEngineFactory_WhenInspected_ThenAnEngineIsCreatedOnlyByIslandKey()
        {
            var createMethods = typeof(IslandEngineFactory).GetMethods()
                .Where(method => method.Name == nameof(IslandEngineFactory.Create));

            var firstParameterTypes = createMethods.Select(method => method.GetParameters()[0].ParameterType);

            firstParameterTypes.Should().Equal(typeof(MultiKey));
        }

        private static IEnumerable<Type> TypesInTheDeclarationOf(Type type)
        {
            const BindingFlags declaredMembers = BindingFlags.DeclaredOnly | BindingFlags.Public
                | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
            var methods = type.GetMethods(declaredMembers);
            var constructors = type.GetConstructors(declaredMembers);

            return type.GetInterfaces()
                .Append(type.BaseType)
                .Concat(type.GetFields(declaredMembers).Select(field => field.FieldType))
                .Concat(methods.Select(method => method.ReturnType))
                .Concat(methods.Concat<MethodBase>(constructors)
                    .SelectMany(method => method.GetParameters())
                    .Select(parameter => parameter.ParameterType))
                .OfType<Type>();
        }

        private static bool IsInNamespace(Type type, string name) =>
            type.Namespace == name || (type.Namespace ?? "").StartsWith(name + ".");
    }
}
