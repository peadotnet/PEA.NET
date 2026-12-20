using Pea.Entity;
using Pea.Util.Statistics;
using System;
using System.Collections.Generic;

namespace Pea.Engine
{
    public delegate void NewEntitiesMergedToBestDelegate(NewEntitiesMergedToBestEventArgs e);

    public class NewEntitiesMergedToBestEventArgs : EventArgs, IEvolutionStateReportData
    {    
        public int Iteration { get; set; }
        public long EvaluatedEntityCount { get; set; }
        public IList<EntityBase> BestEntities { get; set; }
        public IStatisticsArray FitnessStatistics { get; set; }
    }
}
