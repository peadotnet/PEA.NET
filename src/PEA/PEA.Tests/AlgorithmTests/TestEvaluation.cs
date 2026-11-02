using Pea.Entity;
using Pea.Evaluation;

namespace Pea.Tests.AlgorithmTests
{
    public class TestEvaluation : EvaluationBase
    {
        public TestEvaluation(ParameterSet parameters) : base(parameters)
        {
        }

        protected override bool TryEvaluate(EntityBase entity, Span<double> fitness)
        {
            fitness.Fill(0.0);
            return true;
        }

        public override void Init(IEvaluationInitData initData)
        {
        }
    }
}
