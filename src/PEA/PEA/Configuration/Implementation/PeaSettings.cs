using Pea.Engine;
using Pea.Entity;
using Pea.Migration;
using Pea.Restart;
using Pea.Rnd;
using Pea.StopCriteria;
using System;
using System.Collections.Generic;

namespace Pea.Configuration.Implementation
{
    public class PeaSettings
    {
        private Type? _evaluation;
        public Type Evaluation
        {
            get => _evaluation ?? throw new InvalidOperationException("The Evaluation is not set. Call WithEvaluation.");
            set => _evaluation = value;
        }

        private IStopCriteria? _stopCriteria;
        public IStopCriteria StopCriteria
        {
            get => _stopCriteria ?? throw new InvalidOperationException("The StopCriteria is not set.");
            set => _stopCriteria = value;
        }

        public List<SubProblem> SubProblemList { get; set; } = new List<SubProblem>();
        internal FitnessDescription? Fitness { get; set; }
        public List<PeaSettingsNamedValue> ParameterSet { get; set; } = new List<PeaSettingsNamedValue>();
        public IMigrationStrategy? MigrationStrategy { get; set; }
        public Type EntityType { get; set; } = typeof(EntityBase);
        public Type Random { get; set; } = typeof(FastRandom);
        public int Seed { get; set; } = 0;

        public List<NewEntitiesMergedToBestDelegate> NewEntityMergedToBest { get; set; } = new List<NewEntitiesMergedToBestDelegate>();

        public IRestartStrategy? RestartStrategy { get; set; }

        public PeaSettings()
        {
            ParameterSet.Add(new PeaSettingsNamedValue(Engine.ParameterNames.ArchipelagosCount, 1));
            ParameterSet.Add(new PeaSettingsNamedValue(Engine.ParameterNames.IslandsCount, 1));
        }

        public PeaSettings GetIslandSettings(MultiKey key)
        {
            var islandSettings = new PeaSettings()
            {
                _evaluation = this._evaluation,
                _stopCriteria = this._stopCriteria,
                Fitness = this.Fitness,
                MigrationStrategy = this.MigrationStrategy,
                EntityType = this.EntityType,
                Random = this.Random,
                RestartStrategy = this.RestartStrategy,
                ParameterSet = this.ParameterSet
            };

            foreach (var subProblem in SubProblemList)
            {
                if (key.Contains(subProblem.Encoding.Key))
                {
                    islandSettings.SubProblemList.Add(subProblem);
                }
            }

            return islandSettings;
        }
    }
}
