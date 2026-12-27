using Pea.Configuration.Fitness;
using Pea.Configuration.Implementation;
using Pea.Configuration.StopCriteria;
using Pea.Engine;
using Pea.Entity;
using Pea.Evaluation;
using Pea.Migration;
using Pea.Restart;
using Pea.Rnd;
using Pea.StopCriteria;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Pea.Configuration
{
    public class PeaSettingsBuilder
    {
        protected PeaSettings Settings = new PeaSettings();
        protected List<SubProblemBuilder> SubProblems = new List<SubProblemBuilder>();

        private StopCriteriaDefinition _stopCriteria = new StopCriteriaBuilder().TimeoutElapsed(10_000);

        protected MigrationStrategyBuilder? MigrationStrategyBuilder;

        public SubProblemBuilder AddSubProblem()
        {
            var problemBuilder = new SubProblemBuilder();
            SubProblems.Add(problemBuilder);
            return problemBuilder;
        }

        public SubProblemBuilder AddSubProblem(string key, IScenario scenario)
        {
            var problemBuilder = scenario.Apply(key, new SubProblemBuilder());
            SubProblems.Add(problemBuilder);
            return problemBuilder;
        }

        /// <summary>Sets when the optimization stops.</summary>
        /// <param name="configure">
        /// Builds the stop criteria on the given <see cref="StopCriteriaBuilder"/>, for example
        /// <c>s => s.FitnessLimitExceeded(-7545).Or().IterationsReached(4_500_000)</c>.
        /// </param>
        /// <returns>This builder.</returns>
        /// <remarks>
        /// <para>Without a call to this method the run stops after 10 seconds: long enough to try the
        /// configuration and see the errors that only show at run time.</para>
        /// <para><c>Or()</c> and <c>And()</c> combine from left to right, without precedence:
        /// <c>s => s.TimeoutElapsed(60_000).Or().IterationsReached(1_000).And().FitnessLimitExceeded(0)</c>
        /// stops when the time or the iteration count is reached and the fitness limit is exceeded.
        /// To combine a group first, nest it:
        /// <c>s => s.TimeoutElapsed(60_000).Or(n => n.IterationsReached(1_000).And().FitnessLimitExceeded(0))</c>.</para>
        /// <para>If this method is called more than once, the last successful call is used;
        /// a call that throws keeps the previous setting.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="configure"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><paramref name="configure"/> returns <see langword="null"/>,
        /// or calls <c>FitnessLimitExceeded</c> without values.</exception>
        public PeaSettingsBuilder StopWhen(Func<StopCriteriaBuilder, StopCriteriaDefinition> configure)
        {
            if (configure == null)  throw new ArgumentNullException(nameof(configure));

            var definition = configure(new StopCriteriaBuilder());
            if (definition == null)
            {
                throw new ArgumentException("The configure function returned null; return the definition built on its StopCriteriaBuilder argument.", nameof(configure));
            }

            _stopCriteria = definition;
            return this;
        }

        /// <summary>
        /// Sets how the fitness values written by the evaluation are compared.
        /// </summary>
        /// <param name="configure">
        /// Builds the comparison on the given <see cref="FitnessBuilder"/>, for example
        /// <c>f => f.SatisfyConstraints(0).ThenMinimize(1)</c>. The call order is the priority order:
        /// a later level only decides when all earlier levels are equal.
        /// </param>
        /// <returns>This builder.</returns>
        /// <remarks>
        /// <para>
        /// Each index names one element of the fitness buffer that the evaluation fills.
        /// The buffer length is the largest index used here plus one, so an evaluation that writes
        /// further elements throws <see cref="IndexOutOfRangeException"/>.
        /// </para>
        /// <para>
        /// An index may be left out, for example to ignore one value during a trial run. The evaluation
        /// must still write that element, because every element is checked for a finite value,
        /// but the element takes no part in the comparison.
        /// </para>
        /// <para>
        /// If this method is called more than once, the last successful call is used;
        /// a call that throws keeps the previous setting.
        /// </para>
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="configure"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><paramref name="configure"/> returns <see langword="null"/>, or uses an index more than once.</exception>
        public PeaSettingsBuilder WithFitness(Func<FitnessBuilder, FitnessDefinition> configure)
        {
            if (configure == null)
            {
                throw new ArgumentNullException(nameof(configure));
            }

            var definition = configure(new FitnessBuilder());

            if (definition == null)
            {
                throw new ArgumentException("The configure function returned null; return the definition built on its FitnessBuilder argument.", nameof(configure));
            }

            var description = definition.CreateDescription();
            ThrowIfIndicesAreUsedMoreThanOneTimes(description, nameof(configure));
            Settings.Fitness = description;

            return this;
        }

        private void ThrowIfIndicesAreUsedMoreThanOneTimes(FitnessDescription description, string paramName)
        {
            var indexCounters = new Dictionary<int, int>();

            for (int i = 0; i < description.Levels.Length; i++)
            {
                var level = description.Levels[i];
                indexCounters[level.Index] = indexCounters.GetValueOrDefault(level.Index, 0) + 1;
            }

            for (int i = 0; i < description.ParetoMembers.Length; i++)
            {
                var member = description.ParetoMembers[i];
                for (int j = 0; j < member.Levels.Length; j++)
                {
                    var level = member.Levels[j];
                    indexCounters[level.Index] = indexCounters.GetValueOrDefault(level.Index, 0) + 1;
                }
            }

            foreach (var index in indexCounters.Keys)
            {
                if (indexCounters[index] > 1)
                {
                    throw new ArgumentException($"The fitness description returned by the configure function has duplicate index {index}. Each index must be unique.", paramName);
                }
            }
        }

        public PeaSettingsBuilder WithRestartStrategy(IRestartStrategy restartStrategy)
        {
            Settings.RestartStrategy = restartStrategy;
            return this;
        }

        public PeaSettingsBuilder SetParameter(string parameterKey, double parameterValue)
        {
            Settings.ParameterSet.Add(new PeaSettingsNamedValue(parameterKey, parameterValue));
            return this;
        }

        public PeaSettingsBuilder WithEvaluation<TE>() where TE : EvaluationBase
        {
            Settings.Evaluation = typeof(TE);
            return this;
        }

        public PeaSettingsBuilder WithEntityType<NE>() where NE : EntityBase, new()
        {
            Settings.EntityType = typeof(NE);
            return this;
        }

        public MigrationStrategyBuilder WithMigrationStrategy<TM>() where TM : IMigrationStrategy
        {
            MigrationStrategyBuilder = new MigrationStrategyBuilder(typeof(TM));
            return MigrationStrategyBuilder;
        }

        public PeaSettingsBuilder WithRandom<TR>() where TR : IRandom
		{
            Settings.Random = typeof(TR);
            return this;
		}

        public PeaSettingsBuilder WithSeed(int seed)
		{
            Settings.Seed = seed;
            return this;
		}

        public PeaSettingsBuilder AddBestMergedCallback(NewEntitiesMergedToBestDelegate callback)
		{
            Settings.NewEntityMergedToBest.Add(callback);
            return this;
		}

        /// <summary>Creates the settings of a run from this builder.</summary>
        /// <returns>The settings of the run, with new stop criteria on each call.</returns>
        /// <exception cref="InvalidOperationException">A <c>FitnessLimitExceeded</c> limit has a different length
        /// than the fitness.</exception>
        public PeaSettings Build()
        {
            Settings.SubProblemList.Clear();
            foreach (var subProblem in SubProblems)
            {
                Settings.SubProblemList.Add(subProblem.Build());
            }

            var fitnessLength = FitnessLengthOf(Settings.Fitness);
            if (_stopCriteria.LimitLengths.Any(l => l != fitnessLength))
            {
                throw new InvalidOperationException($"The FitnessLimitExceeded limit length must equal the fitness length ({fitnessLength}), which is the largest fitness index + 1.");
            }

            Settings.StopCriteria = _stopCriteria.Create();

            return Settings;
        }

        private static int FitnessLengthOf(FitnessDescription? description)
        {
            if (description == null)
            {
                return 1;
            }

            var levelIndices = description.Levels.Select(level => level.Index);
            var memberIndices = description.ParetoMembers.SelectMany(member => member.Levels).Select(level => level.Index);
            return levelIndices.Concat(memberIndices).Max() + 1;
        }
    }
}
