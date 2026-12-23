using Pea.Entity;
using Pea.Population;
using Pea.Rnd;
using Pea.StopCriteria;

namespace Pea.Algorithm
{
	public delegate IEntityList EvaluationDelegate(IEntityList entityList);

    public interface IAlgorithm
    {
        IPopulation Population { get; }
        IProvider<IEntityCreator> EntityCreators { get; }
        IProvider<ISelection> Selections { get; set; }
        IEntityCrossover EntityCrossover { get; set; }
        IEntityMutation EntityMutation { get; set; }
        IProvider<IReplacement> Replacements { get; set; }

        void SetEvaluationCallback(EvaluationDelegate evaluationCallback);
        void InitPopulation(EntityList? entityList = null);
        StopDecision RunOnce();
    }
}
