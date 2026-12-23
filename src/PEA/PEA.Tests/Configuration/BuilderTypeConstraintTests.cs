using System;
using System.Linq;
using System.Reflection;
using FluentAssertions;
using Pea.Algorithm;
using Pea.Chromosome;
using Pea.Configuration;
using Pea.Entity;
using Xunit;

namespace Pea.Tests.Configuration
{
    public class BuilderTypeConstraintTests
    {
        [Theory]
        [InlineData(typeof(SubProblemBuilder), nameof(SubProblemBuilder.WithEncoding), typeof(IChromosomeFactory))]
        [InlineData(typeof(SubProblemBuilder), nameof(SubProblemBuilder.AddConflictDetector), typeof(IConflictDetector))]
        [InlineData(typeof(EncodingBuilder), nameof(EncodingBuilder.WithAlgorithm), typeof(AlgorithmFactory))]
        [InlineData(typeof(PeaSettingsBuilder), nameof(PeaSettingsBuilder.WithEntityType), typeof(EntityBase))]
        public void GivenBuilderMethod_WhenInspected_ThenItAcceptsOnlyTheExpectedType(Type builder, string methodName, Type expected)
        {
            var typeParameter = TypeParameterOf(builder.GetMethod(methodName)!);

            typeParameter.GetGenericParameterConstraints().Should().Equal(expected);
        }

        [Theory]
        [InlineData(typeof(SubProblemBuilder), nameof(SubProblemBuilder.AddConflictDetector))]
        [InlineData(typeof(PeaSettingsBuilder), nameof(PeaSettingsBuilder.WithEntityType))]
        public void GivenTypeCreatedWithoutArguments_WhenInspected_ThenTheBuilderRequiresAParameterlessConstructor(Type builder, string methodName)
        {
            var typeParameter = TypeParameterOf(builder.GetMethod(methodName)!);

            typeParameter.GenericParameterAttributes.Should().HaveFlag(GenericParameterAttributes.DefaultConstructorConstraint);
        }

        [Fact]
        public void GivenEveryGenericBuilderMethod_WhenInspected_ThenItsTypeParameterIsConstrained()
        {
            var genericMethods = typeof(PeaSettingsBuilder).Assembly.GetExportedTypes()
                .Where(type => type.Namespace == typeof(PeaSettingsBuilder).Namespace)
                .SelectMany(type => type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly))
                .Where(method => method.IsGenericMethodDefinition)
                .ToList();

            var unconstrained = genericMethods
                .Where(method => TypeParameterOf(method).GetGenericParameterConstraints().Length == 0)
                .Select(method => $"{method.DeclaringType!.Name}.{method.Name}");

            genericMethods.Should().NotBeEmpty();
            unconstrained.Should().BeEmpty();
        }

        private static Type TypeParameterOf(MethodInfo method) => method.GetGenericArguments().Single();
    }
}
