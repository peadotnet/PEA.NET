using Pea.Configuration.Implementation;
using Pea.Fitness;

namespace Pea.Engine
{
    internal interface IFitnessFactory
    {
        IFitnessComparer CreateComparer(FitnessDescription description);
    }
}
