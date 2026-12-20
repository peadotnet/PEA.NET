using Pea.Configuration.Implementation;
using Pea.Entity;
using Pea.Evaluation;
using Pea.StopCriteria;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Pea.Engine
{
    public class IslandLocalRunner
    {
        ParallelBatchEvaluator BatchEvaluator;
        MultiKey Key;
        int FitnessLength;
        public IEngine Engine;

        public event NewEntitiesMergedToBestDelegate NewEntitiesMergedToBest;

        public async Task<PeaResult> Run(PeaSettings settings, IEvaluationInitData initData, LaunchTravelersDelegate launchTravelers = null)
        {
            return await Task.Run(() =>
            {
                string[] keys = new string[settings.SubProblemList.Count];
                for (int i = 0; i < settings.SubProblemList.Count; i++)
                {
                    keys[i] = settings.SubProblemList[i].Encoding.Key;
                }
                Key = new MultiKey(keys);

                Engine = IslandEngineFactory.Create(Key, settings, settings.Seed);
                FitnessLength = Engine.Algorithm.FitnessComparer.FitnessLength;

                AddCallbackEvents(Engine, settings.NewEntityMergedToBest);
                if (launchTravelers != null) Engine.LaunchTravelers += launchTravelers;

                var evaluators = CreateEvaluators(settings, initData);
                BatchEvaluator = new ParallelBatchEvaluator(evaluators);
                try
                {
                    Engine.SetEvaluationCallback(Evaluate);
                    Engine.Init(initData);

                    StopDecision stopDecision;
                    while (true)
                    {
                        stopDecision = Engine.RunOnce();
                        if (stopDecision.MustStop)
                        {
                            Debug.WriteLine(stopDecision.Reasons[0]);
                            break;
                        }
                    }

                    var state = Engine.GetCurrentState();
                    return new PeaResult(stopDecision.Reasons, state.BestEntities, state.EvaluatedEntityCount);
                }
                finally
                {
                    BatchEvaluator.Dispose();
                }
            });
        }

        private EvaluationBase[] CreateEvaluators(PeaSettings settings, IEvaluationInitData initData)
        {
            var evaluatorsCount = Engine.Parameters.GetInt(ParameterNames.EvaluatorsCount);
            if (evaluatorsCount < 1) throw new ArgumentOutOfRangeException(nameof(settings), evaluatorsCount, "EvaluatorsCount must be at least 1.");

            var evaluators = new EvaluationBase[evaluatorsCount];
            for (int i = 0; i < evaluatorsCount; i++)
            {
                var evaluator = (EvaluationBase)TypeLoader.CreateInstance(settings.Evaluation, Engine.Parameters);
                evaluator.Init(initData);
                evaluators[i] = evaluator;
            }
            return evaluators;
        }

        private void AddCallbackEvents(IEngine engine, List<NewEntitiesMergedToBestDelegate> delegates)
        {
            if (delegates.Count > 0)
            {
                for (int d = 0; d < delegates.Count; d++)
                {
                    engine.NewEntityMergedToBest += delegates[d];
                }
            }
        }

        public IEntityList Evaluate(IEntityList entityList)
        {
            BatchEvaluator.Evaluate(entityList, FitnessLength);
            return entityList;
        }

        public IEvolutionStateReportData GetCurrentState()
        {
            return Engine?.GetCurrentState();
        }
    }
}
