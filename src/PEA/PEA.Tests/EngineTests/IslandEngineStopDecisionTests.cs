using FluentAssertions;
using Pea.Archive.Implementation;
using Pea.Engine;
using Pea.Fitness;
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
        public void GivenEngineComparer_WhenMakingStopDecision_ThenTheCriteriaCompareWithIt()
        {
            var comparer = TestComparers.AllMaximized(1);
            var criteria = new RecordingStopCriteria(new StopDecision(false));
            var engine = EngineWith(new StubAlgorithm(), criteria, comparer);

            engine.MakeStopDecision();

            criteria.SeenComparer.Should().BeSameAs(comparer);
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
            EngineWith(algorithm, criteria, TestComparers.AllMaximized(1));

        private static IslandEngine EngineWith(StubAlgorithm algorithm, IStopCriteria criteria, IFitnessComparer comparer) =>
            new IslandEngine(null!, null!, new ParameterSet(), comparer)
            {
                Algorithm = algorithm,
                Archive = new UnboundedArchive(comparer),
                StopCriteria = criteria,
            };
    }
}
