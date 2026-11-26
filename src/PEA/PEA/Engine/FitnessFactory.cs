using Pea.Configuration.Implementation;
using Pea.Fitness;
using Pea.Fitness.Implementation;

namespace Pea.Engine
{
    internal sealed class FitnessFactory : IFitnessFactory
    {
        public IFitnessComparer CreateComparer(FitnessDescription description)
        {
            if (description.ParetoMembers.Length == 0)
            {
                return new FitnessComparer(CreateLevels(description.Levels));
            }
            else if (description.Levels.Length == 0)
            {
                return new FitnessComparer(CreatePareto(description.ParetoMembers));
            }
            else
            {
                return new FitnessComparer(
                    CreateLevels(description.Levels),
                    CreatePareto(description.ParetoMembers));
            }
        }

        private static Pareto CreatePareto(ParetoMemberDescription[] descriptions)
        {
            var members = new TotalCriterion[descriptions.Length];

            for (int i = 0; i < descriptions.Length; i++)
            {
                if (descriptions[i].Levels.Length == 1)
                {
                    members[i] = CreateObjective(descriptions[i].Levels[0]);
                }
                else
                {
                    var criterions = CreateLevels(descriptions[i].Levels);
                    members[i] = new Lex(criterions);
                }
            }

            return new Pareto(members);
        }

        private static TotalCriterion[] CreateLevels(ObjectiveDescription[] descriptions)
        {
            var levels = new TotalCriterion[descriptions.Length];

            for (int i = 0; i < descriptions.Length; i++)
            {
                levels[i] = CreateObjective(descriptions[i]);
            }

            return levels;
        }

        private static Objective CreateObjective(ObjectiveDescription description)
        {
            return new Objective(description.Index, description.Goal, description.Precision);
        }
    }
}
