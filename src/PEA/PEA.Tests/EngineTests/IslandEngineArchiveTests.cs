using System.Collections.Generic;
using FluentAssertions;
using Pea.Archive.Implementation;
using Pea.Chromosome;
using Pea.Engine;
using Pea.Entity;
using Pea.Tests.AlgorithmTests;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.EngineTests
{
    public class IslandEngineArchiveTests
    {
        [Fact]
        public void GivenNewEntity_WhenMerging_ThenTheArchiveHoldsIt()
        {
            var entity = TestEntities.WithFitness(2.0);
            var engine = EngineWith(new StubAlgorithm());

            engine.MergeToBests(ListOf(entity));

            engine.Archive.Should().Equal(entity);
        }

        [Fact]
        public void GivenNewEntity_WhenMerging_ThenTheEventCarriesTheArchiveContent()
        {
            var entity = TestEntities.WithFitness(2.0);
            var engine = EngineWith(new StubAlgorithm());
            var events = RecordedEvents(engine);

            engine.MergeToBests(ListOf(entity));

            events.Should().ContainSingle().Which.BestEntities.Should().Equal(entity);
        }

        [Fact]
        public void GivenEarlierEvent_WhenADominatingEntityIsMergedLater_ThenTheEarlierEventKeepsItsBests()
        {
            var first = TestEntities.WithFitness(1.0);
            var engine = EngineWith(new StubAlgorithm());
            var events = RecordedEvents(engine);
            engine.MergeToBests(ListOf(first));

            engine.MergeToBests(ListOf(TestEntities.WithFitness(2.0)));

            events[0].BestEntities.Should().Equal(first);
        }

        [Fact]
        public void GivenDominatedEntity_WhenMerging_ThenNoEventIsRaised()
        {
            var engine = EngineWith(new StubAlgorithm());
            engine.MergeToBests(ListOf(TestEntities.WithFitness(2.0)));
            var events = RecordedEvents(engine);

            engine.MergeToBests(ListOf(TestEntities.WithFitness(1.0)));

            events.Should().BeEmpty();
        }

        [Fact]
        public void GivenMergedAndRejectedEntities_WhenMerging_ThenOnlyTheMergedOnesAreLaunched()
        {
            var better = TestEntities.WithFitness(3.0);
            var engine = EngineWith(new StubAlgorithm());
            engine.MergeToBests(ListOf(TestEntities.WithFitness(2.0)));
            var launched = new List<EntityBase>();
            engine.LaunchTravelers = (travelers, _) => launched.AddRange(travelers.Members());

            engine.MergeToBests(ListOf(TestEntities.WithFitness(1.0), better));

            launched.Should().Equal(better);
        }

        [Fact]
        public void GivenNoMergeYet_WhenQueryingTheState_ThenTheBestsAreEmpty()
        {
            var engine = EngineWith(new StubAlgorithm());

            var state = engine.GetCurrentState();

            state.BestEntities.Should().NotBeNull().And.BeEmpty();
        }

        [Fact]
        public void GivenMergedEntity_WhenQueryingTheState_ThenItReportsTheBestsOfTheLastEvent()
        {
            var engine = EngineWith(new StubAlgorithm());
            var events = RecordedEvents(engine);
            engine.MergeToBests(ListOf(TestEntities.WithFitness(2.0)));

            var state = engine.GetCurrentState();

            state.BestEntities.Should().BeSameAs(events[0].BestEntities);
        }

        [Fact]
        public void GivenRunningEngine_WhenQueryingTheState_ThenItReportsTheCurrentIterationAndTheLiveStatistics()
        {
            var algorithm = new StubAlgorithm();
            var engine = EngineWith(algorithm);
            engine.Iteration = 7;

            var state = engine.GetCurrentState();

            state.Iteration.Should().Be(7);
            state.FitnessStatistics.Should().BeSameAs(algorithm.Population.FitnessStatistics);
        }

        [Fact]
        public void GivenInitialization_WhenEntitiesAreMerged_ThenNoEventIsRaised()
        {
            var algorithm = new StubAlgorithm();
            var engine = EngineWith(algorithm);
            algorithm.OnInitPopulation = () => engine.MergeToBests(ListOf(TestEntities.WithFitness(1.0)));
            var events = RecordedEvents(engine);

            engine.Init(new TestInitData());

            events.Should().BeEmpty();
        }

        [Fact]
        public void GivenInitialization_WhenEntitiesAreMerged_ThenTheStateReportsThem()
        {
            var entity = TestEntities.WithFitness(1.0);
            var algorithm = new StubAlgorithm();
            var engine = EngineWith(algorithm);
            algorithm.OnInitPopulation = () => engine.MergeToBests(ListOf(entity));

            engine.Init(new TestInitData());

            engine.GetCurrentState().BestEntities.Should().Equal(entity);
        }

        [Fact]
        public void GivenRestartStrategy_WhenTheEngineRunsOnce_ThenTheRestartDecisionSeesTheArchive()
        {
            var restart = new AlwaysRestartingStrategy();
            var engine = EngineWith(new StubAlgorithm());
            engine.RestartStrategy = restart;

            engine.RunOnce();

            restart.ArchiveSeenByTheDecision.Should().BeSameAs(engine.Archive);
        }

        [Fact]
        public void GivenRestartStrategy_WhenTheEngineRestarts_ThenTheSurvivorsAreChosenFromTheArchive()
        {
            var restart = new AlwaysRestartingStrategy();
            var engine = EngineWith(new StubAlgorithm());
            engine.RestartStrategy = restart;

            engine.RunOnce();

            restart.ArchiveSeenByTheSurvivorChoice.Should().BeSameAs(engine.Archive);
        }

        [Fact]
        public void GivenArchiveMember_WhenTheEngineRestarts_ThenTheArchiveKeepsIt()
        {
            var member = TestEntities.WithFitness(1.0);
            var engine = EngineWith(new StubAlgorithm());
            engine.MergeToBests(ListOf(member));
            engine.RestartStrategy = new AlwaysRestartingStrategy();

            engine.RunOnce();

            engine.Archive.Should().Equal(member);
        }

        private static IslandEngine EngineWith(StubAlgorithm algorithm)
        {
            var comparer = TestComparers.AllMaximized(1);
            return new IslandEngine(null!, null!, new ParameterSet(), comparer)
            {
                Algorithm = algorithm,
                Archive = new UnboundedArchive(comparer),
                ConflictDetectors = new Dictionary<string, IList<IConflictDetector>>(),
            };
        }

        private static List<NewEntitiesMergedToBestEventArgs> RecordedEvents(IslandEngine engine)
        {
            var events = new List<NewEntitiesMergedToBestEventArgs>();
            engine.NewEntityMergedToBest += e => events.Add(e);
            return events;
        }

        private static EntityList ListOf(params EntityBase[] entities) => new EntityList(entities);
    }
}
