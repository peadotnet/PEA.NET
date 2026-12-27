using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FluentAssertions;
using Pea.Algorithm;
using Pea.Chromosome;
using Pea.Configuration;
using Pea.Configuration.Implementation;
using Pea.Engine;
using Pea.Entity;
using Pea.Rnd;
using Pea.StopCriteria;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.EngineTests
{
    public class ChromosomeParameterReachTests
    {
        private const string SubProblemKey = "A";
        private const int Seed = 20251223;

        public static IEnumerable<object[]> EveryDefaultParameterOfEveryChromosome() =>
            DefaultParametersOf<BitVector>()
                .Concat(DefaultParametersOf<DoubleVector>())
                .Concat(DefaultParametersOf<Permutation>())
                .Concat(DefaultParametersOf<SortedSubset>());

        [Theory]
        [MemberData(nameof(EveryDefaultParameterOfEveryChromosome))]
        public void GivenUserSetting_WhenCreate_ThenEveryOperatorHoldsIt(Type chromosomeType, string name, double defaultValue)
        {
            var userValue = defaultValue + 1;
            var settings = SettingsOf(chromosomeType, new PeaSettingsNamedValue(name, userValue));

            var engine = CreateIslandEngine(settings);

            ValuesInOperatorsOf(engine, name).Should().NotBeEmpty().And.OnlyContain(value => value == userValue);
        }

        [Theory]
        [MemberData(nameof(EveryDefaultParameterOfEveryChromosome))]
        public void GivenNoUserSetting_WhenCreate_ThenEveryOperatorHoldsTheDefault(Type chromosomeType, string name, double defaultValue)
        {
            var settings = SettingsOf(chromosomeType);

            var engine = CreateIslandEngine(settings);

            ValuesInOperatorsOf(engine, name).Should().NotBeEmpty().And.OnlyContain(value => value == defaultValue);
        }

        private static IEnumerable<object[]> DefaultParametersOf<TC>() where TC : IChromosomeFactory
        {
            var parameterSet = new ParameterSet();
            parameterSet.SetValue(Chromosome.ParameterNames.ProblemSize, 10, ParameterSource.UserSetting);
            var factory = (IChromosomeFactory)Activator.CreateInstance(typeof(TC), new FastRandom(Seed), parameterSet, new List<IConflictDetector>())!;

            return factory.GetParameters().Select(parameter => new object[] { typeof(TC), parameter.Name, parameter.Value });
        }

        private static PeaSettings SettingsOf(Type chromosomeType, params PeaSettingsNamedValue[] userParameters)
        {
            var subProblem = new SubProblem
            {
                Encoding = new Encoding(SubProblemKey, chromosomeType)
            };
            subProblem.ParameterSet.Add(new PeaSettingsNamedValue(Chromosome.ParameterNames.ProblemSize, 10));
            subProblem.ParameterSet.AddRange(userParameters);

            var settings = new PeaSettings { Random = typeof(FastRandom), StopCriteria = new RecordingStopCriteria(new StopDecision(true)) };
            settings.SubProblemList.Add(subProblem);
            return settings;
        }

        private static IslandEngine CreateIslandEngine(PeaSettings settings) =>
            (IslandEngine)IslandEngineFactory.Create(new MultiKey(SubProblemKey), settings, Seed);

        private static IList<double> ValuesInOperatorsOf(IslandEngine engine, string name)
        {
            var crossovers = ((EntityCrossover)engine.Algorithm.EntityCrossover).CrossoverProviders[SubProblemKey];
            var mutations = ((EntityMutation)engine.Algorithm.EntityMutation).MutationProviders[SubProblemKey];

            return crossovers.Concat<object>(mutations)
                .Select(geneticOperator => ParametersOf(geneticOperator).GetValue(name))
                .ToList();
        }

        private static IParameterSet ParametersOf(object geneticOperator)
        {
            for (var type = geneticOperator.GetType(); type != null; type = type.BaseType)
            {
                var field = type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly)
                    .SingleOrDefault(candidate => typeof(IParameterSet).IsAssignableFrom(candidate.FieldType));
                if (field != null) return (IParameterSet)field.GetValue(geneticOperator)!;
            }

            throw new InvalidOperationException($"{geneticOperator.GetType().Name} holds no parameter set.");
        }
    }
}
