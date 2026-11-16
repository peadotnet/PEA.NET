using Pea.Configuration.Implementation;
using Pea.Entity;
using Pea.Evaluation;
using Pea.StopCriteria;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Pea.Engine
{
	public class IslandLocalRunner
	{
		EvaluationBase Evaluator;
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
				FitnessLength = Engine.Parameters.GetInt(Algorithm.ParameterNames.FitnessLength);

				AddCallbackEvents(Engine, settings.NewEntityMergedToBest);
				if (launchTravelers != null) Engine.LaunchTravelers += launchTravelers;

				Evaluator = (EvaluationBase)TypeLoader.CreateInstance(settings.Evaluation, Engine.Parameters);
				Evaluator.Init(initData);

				Engine.SetEvaluationCallback(Evaluate);

				Engine.Init(initData);

				var c = 0;
				StopDecision stopDecision;
				while (true)
				{
					stopDecision = Engine.RunOnce();
					if (stopDecision.MustStop)
					{
						Debug.WriteLine(stopDecision.Reasons[0]);
						break;
					}
					c++;
				}

				return new PeaResult(stopDecision.Reasons, Engine.Algorithm.Population.Bests);
			});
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
            for (int i = 0; i < entityList.Count; i++)
            {
                Evaluator.Evaluate(entityList[i], FitnessLength);
            }

            return entityList;
        }

		public IEvolutionStateReportData GetCurrentState()
		{
			return Engine?.GetCurrentState();
		}
	}
}
