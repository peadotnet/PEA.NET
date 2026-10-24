using System.Collections.Generic;
using Pea.Entity;
using Pea.Population;

namespace Pea.Tests.TestInfrastructure
{
    internal static class TestPopulations
    {
        internal static FlatPopulation Of(params EntityBase[] entities)
        {
            var population = new FlatPopulation(1, 0, entities.Length);
            foreach (var entity in entities)
            {
                population.Add(entity);
            }
            return population;
        }

        internal static List<EntityBase> Members(this IEntityList entities)
        {
            var members = new List<EntityBase>(entities.Count);
            for (int i = 0; i < entities.Count; i++)
            {
                members.Add(entities[i]);
            }
            return members;
        }
    }

    internal static class TestParameters
    {
        internal static ParameterSet With(string key, double value)
        {
            var parameters = new ParameterSet();
            parameters.SetValue(key, value, ParameterSource.UserSetting);
            return parameters;
        }
    }
}
