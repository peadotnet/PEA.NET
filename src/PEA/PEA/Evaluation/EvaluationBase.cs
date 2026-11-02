using Pea.Entity;
using System;

namespace Pea.Evaluation
{
	public abstract class EvaluationBase
	{
		public ParameterSet Parameters { get; set; }

		public EvaluationBase(ParameterSet parameters)
		{
			Parameters = parameters;
		}

		internal void Evaluate(EntityBase entity, int fitnessLength)
		{
			var fitnessValues = entity.PrepareFitness(fitnessLength);
            entity.TournamentLoser = 0;
            entity.TournamentWinner = 0;
			entity.IsLethal = !TryEvaluate(entity, fitnessValues);
            if (!entity.IsLethal) ThrowIfFitnessIsNotFinite(fitnessValues);
		}

		protected abstract bool TryEvaluate(EntityBase entity, Span<double> fitness);

        public abstract void Init(IEvaluationInitData initData);

		private void ThrowIfFitnessIsNotFinite(Span<double> fitness)
		{
			for (int i = 0; i < fitness.Length; i++)
			{
				if (double.IsNaN(fitness[i]))
				{
                    throw new InvalidOperationException($"{this.GetType().Name} should fill the fitness value[{i}]");
				}

				if (double.IsInfinity(fitness[i]))
				{
					throw new InvalidOperationException($"{this.GetType().Name} should fill the fitness [{i}] with finite value!");
                }
			}
        }

        //public abstract EntityBase Decode(MultiKey islandKey, Dictionary<MultiKey, EntityBase> entities);

        //public abstract IList<EntityBase> Combine(MultiKey islandKey, Dictionary<MultiKey, EntityBase> entities);
    }
}
