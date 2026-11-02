using System;
using FluentAssertions;
using Pea.Entity;
using Pea.Tests.TestInfrastructure;
using Xunit;

namespace Pea.Tests.EvaluationTests
{
    public class EvaluationTemplateTests
    {
        [Fact]
        public void GivenEvaluationWritingEveryElement_WhenEvaluated_ThenTheEntityHoldsTheValues()
        {
            var entity = new PlainEntity();

            ScriptedEvaluation.Writing(1.5, -2.0).Evaluate(entity, 2);

            entity.FitnessValues.ToArray().Should().Equal(1.5, -2.0);
            entity.IsLethal.Should().BeFalse();
        }

        [Fact]
        public void GivenEvaluationRejectingTheEntity_WhenEvaluated_ThenTheEntityIsLethal()
        {
            var entity = new PlainEntity();

            ScriptedEvaluation.Rejecting().Evaluate(entity, 1);

            entity.IsLethal.Should().BeTrue();
        }

        [Fact]
        public void GivenLethalEntity_WhenEvaluatedSuccessfully_ThenItIsNoLongerLethal()
        {
            var entity = new PlainEntity();
            ScriptedEvaluation.Rejecting().Evaluate(entity, 1);

            ScriptedEvaluation.Writing(1.0).Evaluate(entity, 1);

            entity.IsLethal.Should().BeFalse();
        }

        [Fact]
        public void GivenLethalEntity_WhenElementsAreLeftUnwritten_ThenNothingIsThrown()
        {
            var entity = new PlainEntity();

            var act = () => ScriptedEvaluation.Rejecting().Evaluate(entity, 2);

            act.Should().NotThrow();
        }

        [Fact]
        public void GivenTournamentHistory_WhenEvaluated_ThenTheCountersAreReset()
        {
            var entity = new PlainEntity { TournamentWinner = 3, TournamentLoser = 2 };

            ScriptedEvaluation.Writing(1.0).Evaluate(entity, 1);

            entity.TournamentWinner.Should().Be(0);
            entity.TournamentLoser.Should().Be(0);
        }

        [Fact]
        public void GivenFitnessLength_WhenEvaluated_ThenTryEvaluateGetsABufferOfThatLength()
        {
            var length = 0;
            var evaluation = new ScriptedEvaluation((entity, fitness) =>
            {
                length = fitness.Length;
                fitness.Fill(0.0);
                return true;
            });

            evaluation.Evaluate(new PlainEntity(), 3);

            length.Should().Be(3);
        }

        [Fact]
        public void GivenEntity_WhenEvaluated_ThenTryEvaluateGetsThatEntity()
        {
            var entity = new PlainEntity();
            EntityBase? evaluated = null;
            var evaluation = new ScriptedEvaluation((candidate, fitness) =>
            {
                evaluated = candidate;
                fitness.Fill(0.0);
                return true;
            });

            evaluation.Evaluate(entity, 1);

            evaluated.Should().BeSameAs(entity);
        }

        [Fact]
        public void GivenElementLeftUnwritten_WhenEvaluated_ThenTheExceptionNamesTheEvaluationAndTheElement()
        {
            var act = () => ScriptedEvaluation.Writing(1.0, 3.0).Evaluate(new PlainEntity(), 3);

            act.Should().Throw<InvalidOperationException>()
                .Which.Message.Should().Contain(nameof(ScriptedEvaluation)).And.Contain("2");
        }

        [Theory]
        [InlineData(double.PositiveInfinity)]
        [InlineData(double.NegativeInfinity)]
        public void GivenNonFiniteElement_WhenEvaluated_ThenTheExceptionNamesTheEvaluationAndTheElement(double value)
        {
            var act = () => ScriptedEvaluation.Writing(1.0, 3.0, value).Evaluate(new PlainEntity(), 3);

            act.Should().Throw<InvalidOperationException>()
                .Which.Message.Should().Contain(nameof(ScriptedEvaluation)).And.Contain("2");
        }

        [Fact]
        public void GivenUnwrittenAndNonFiniteElements_WhenEvaluated_ThenTheMessagesDiffer()
        {
            var unwritten = () => ScriptedEvaluation.Writing(1.0, 3.0).Evaluate(new PlainEntity(), 3);
            var nonFinite = () => ScriptedEvaluation.Writing(1.0, 3.0, double.PositiveInfinity).Evaluate(new PlainEntity(), 3);

            var unwrittenMessage = unwritten.Should().Throw<InvalidOperationException>().Which.Message;
            var nonFiniteMessage = nonFinite.Should().Throw<InvalidOperationException>().Which.Message;

            unwrittenMessage.Should().NotBe(nonFiniteMessage);
        }

        [Fact]
        public void GivenPreviouslyEvaluatedEntity_WhenAnElementIsLeftUnwritten_ThenTheOldValueDoesNotPass()
        {
            var entity = new PlainEntity();
            ScriptedEvaluation.Writing(1.0, 2.0).Evaluate(entity, 2);

            var act = () => ScriptedEvaluation.Writing(5.0).Evaluate(entity, 2);

            act.Should().Throw<InvalidOperationException>();
        }
    }
}
