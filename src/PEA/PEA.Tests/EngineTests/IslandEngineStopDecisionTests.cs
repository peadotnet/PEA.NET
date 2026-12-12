using FluentAssertions;
using Pea.Archive.Implementation;
using Pea.Engine;
using Pea.StopCriteria;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.EngineTests
{
    public class IslandEngineStopDecisionTests
    {
        [Fact]
        public void GivenStopCriteria_WhenMakingStopDecision_ThenTheirDecisionIsReturned()
        {
            var decision = new StopDecision(true, "limit reached");
            var engine = EngineWith(new StubAlgorithm(), new RecordingStopCriteria(decision));

            var result = engine.MakeStopDecision();

            result.Should().BeSameAs(decision);
        }

        [Fact]
        public void GivenAlgorithm_WhenMakingStopDecision_ThenTheCriteriaCompareWithItsComparer()
        {
            var algorithm = new StubAlgorithm();
            var criteria = new RecordingStopCriteria(new StopDecision(false));
            var engine = EngineWith(algorithm, criteria);

            engine.MakeStopDecision();

            criteria.SeenComparer.Should().BeSameAs(algorithm.FitnessComparer);
        }

        [Fact]
        public void GivenEngineArchive_WhenMakingStopDecision_ThenTheCriteriaJudgeIt()
        {
            var criteria = new RecordingStopCriteria(new StopDecision(false));
            var engine = EngineWith(new StubAlgorithm(), criteria);

            engine.MakeStopDecision();

            criteria.SeenArchive.Should().BeSameAs(engine.Archive);
        }

        [Fact]
        public void GivenPopulationReplacedAfterAnEarlierDecision_WhenMakingStopDecision_ThenTheCriteriaJudgeTheCurrentPopulation()
        {
            var algorithm = new StubAlgorithm();
            var criteria = new RecordingStopCriteria(new StopDecision(false));
            var engine = EngineWith(algorithm, criteria);
            engine.MakeStopDecision();
            var restarted = TestPopulations.Of(TestEntities.WithFitness(2.0));
            algorithm.Population = restarted;

            engine.MakeStopDecision();

            criteria.SeenPopulation.Should().BeSameAs(restarted);
        }

        private static IslandEngine EngineWith(StubAlgorithm algorithm, IStopCriteria criteria) =>
            new IslandEngine(null!, null!, new ParameterSet())
            {
                Algorithm = algorithm,
                Archive = new UnboundedArchive(algorithm.FitnessComparer),
                StopCriteria = criteria,
            };
    }
}
