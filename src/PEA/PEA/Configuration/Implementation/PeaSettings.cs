using Pea.Engine;
using Pea.Entity;
using Pea.Restart;
using Pea.Rnd;
using Pea.StopCriteria;
using System;
using System.Collections.Generic;

namespace Pea.Configuration.Implementation
{
    public class PeaSettings
    {
        public List<SubProblem> SubProblemList { get; set; } = new List<SubProblem>();
        internal FitnessDescription? Fitness { get; set; }
        public List<PeaSettingsNamedValue> ParameterSet { get; set; } = new List<PeaSettingsNamedValue>();
        public MigrationStrategy MigrationStrategy { get; set; }
        public Type EntityType { get; set; } = typeof(EntityBase);
        public Type Evaluation { get; set; }
        public Type Random { get; set; } = typeof(FastRandom);
        public int Seed { get; set; } = 0;

        public List<NewEntitiesMergedToBestDelegate> NewEntityMergedToBest { get; set; } = new List<NewEntitiesMergedToBestDelegate>();

        public IStopCriteria StopCriteria { get; set; }

        public IRestartStrategy RestartStrategy { get; set; }

        public PeaSettings()
        {
            ParameterSet.Add(new PeaSettingsNamedValue(Engine.ParameterNames.ArchipelagosCount, 1));
            ParameterSet.Add(new PeaSettingsNamedValue(Engine.ParameterNames.IslandsCount, 1));
        }

        public PeaSettings GetIslandSettings(MultiKey key)
        {
            var islandSettings = new PeaSettings()
            {
                Fitness = this.Fitness,
                MigrationStrategy = this.MigrationStrategy,
                EntityType = this.EntityType,
                Evaluation = this.Evaluation,
                Random = this.Random,
                StopCriteria = this.StopCriteria,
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
