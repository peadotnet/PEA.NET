using System;
using System.Threading.Tasks;
using FluentAssertions;
using Pea.Configuration.Scenarios;
using Pea.Rnd;
using Pea.Tests.AlgorithmTests;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.EngineTests
{
    public class OptimizerRunTests
    {
        [Fact]
        public async Task GivenFinishedRun_WhenRunningAgain_ThenTheSecondRunFinishesToo()
        {
            var optimizer = TravelingSalesmanOptimizer();
            await optimizer.Run(new TestInitData());

            var second = await optimizer.Run(new TestInitData());

            second.BestSolutions.Should().NotBeEmpty();
        }

        [Fact]
        public async Task GivenNoEvaluation_WhenRunning_ThenTheExceptionNamesTheMissingCall()
        {
            var optimizer = Optimizer.Create();
            optimizer.Settings.AddSubProblem("TSP", new TravelingSalesman(10));

            Func<Task> run = () => optimizer.Run(new TestInitData());

            await run.Should().ThrowAsync<InvalidOperationException>().WithMessage("*WithEvaluation*");
        }

        [Fact]
        public async Task GivenSubProblemWithoutEncoding_WhenRunning_ThenTheExceptionNamesTheMissingCall()
        {
            var optimizer = Optimizer.Create();
            optimizer.Settings.WithEvaluation<TestEvaluation>();
            optimizer.Settings.AddSubProblem();

            Func<Task> run = () => optimizer.Run(new TestInitData());

            await run.Should().ThrowAsync<InvalidOperationException>().WithMessage("*WithEncoding*");
        }

        [Fact]
        public async Task GivenMoreThanOneIsland_WhenRunning_ThenItThrowsInsteadOfRunningASingleOne()
        {
            var optimizer = TravelingSalesmanOptimizer();
            optimizer.SetParameter(Engine.ParameterNames.IslandsCount, 2);

            Func<Task> run = () => optimizer.Run(new TestInitData());

            await run.Should().ThrowAsync<NotImplementedException>();
        }

        private static Optimizer TravelingSalesmanOptimizer()
        {
            var optimizer = Optimizer.Create();
            optimizer.Settings.WithRandom<FastRandom>().WithSeed(20251128);
            optimizer.Settings.AddSubProblem("TSP", new TravelingSalesman(10));
            optimizer.Settings.WithEntityType<PlainEntity>().WithEvaluation<TestEvaluation>();
            optimizer.Settings.StopWhen(s => s.IterationsReached(10));
            return optimizer;
        }
    }
}
