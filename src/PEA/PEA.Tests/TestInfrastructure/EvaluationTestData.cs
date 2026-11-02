using System;
using Pea.Entity;
using Pea.Evaluation;

namespace Pea.Tests.TestInfrastructure
{
    internal delegate bool FitnessWriter(EntityBase entity, Span<double> fitness);

    internal sealed class ScriptedEvaluation : EvaluationBase
    {
        private readonly FitnessWriter _writer;

        internal ScriptedEvaluation(FitnessWriter writer) : base(new ParameterSet())
        {
            _writer = writer;
        }

        internal static ScriptedEvaluation Writing(params double[] values) => new ScriptedEvaluation((entity, fitness) =>
        {
            values.CopyTo(fitness);
            return true;
        });

        internal static ScriptedEvaluation Rejecting() => new ScriptedEvaluation((entity, fitness) => false);

        public override void Init(IEvaluationInitData initData)
        {
        }

        protected override bool TryEvaluate(EntityBase entity, Span<double> fitness) => _writer(entity, fitness);
    }
}
