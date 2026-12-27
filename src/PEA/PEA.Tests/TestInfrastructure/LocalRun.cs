using System.Threading.Tasks;
using Pea.Configuration.Implementation;
using Pea.Engine;
using Pea.Evaluation;

namespace Pea.Tests.TestInfrastructure
{
    internal static class LocalRun
    {
        internal static Task<PeaResult> Start(PeaSettings settings, IEvaluationInitData initData) => new IslandLocalRunner().Run(settings, initData);
    }
}
