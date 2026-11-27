using System;
using NUnit.Framework;
using UnoChessShared.BattleDomain.Effect;
using UnoChessShared.BattleDomain.Engine;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Rule;
using UnoChessShared.BattleDomain.Tests.Support;

namespace UnoChessShared.BattleDomain.Tests.Engine
{
    /// <summary>
    /// A unit test for <see cref="TurnContext"/>.
    /// </summary>
    [TestFixture]
    public sealed class TurnContextTests
    {
        private const long DecisionId = 4;
        private const long PromotionDecisionId = 5;
        private const int PawnId = 13;

        private static TurnContext TurnWithMoves(int count)
        {
            return new TurnContext(1, PlayerColor.White, EnPassantInfo.None)
                .GrantBudget(
                    BudgetKind.Move,
                    count,
                    new BudgetOptions(isUniquePerPiece: true, isBudgetOptional: true)
                )
                .AwaitAction(DecisionId);
        }

        [Test]
        [Category(TestCategory.Success)]
        public void SpendAction_CountsTheBudgetDown()
        {
            var turn = TurnWithMoves(2);

            var spent = turn.SpendAction();

            Assert.That(spent.RemainingBudget, Is.EqualTo(1));
            Assert.That(turn.RemainingBudget, Is.EqualTo(2));
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void SpendAction_WithNoActionLeft_Throws()
        {
            var turn = TurnWithMoves(1).SpendAction();

            Assert.Throws<InvalidOperationException>(() => turn.SpendAction());
        }

        [Test]
        [Category(TestCategory.Success)]
        public void PendingDecision_FollowsThePhase()
        {
            var turn = TurnWithMoves(1);
            Assert.That(turn.Phase, Is.EqualTo(TurnPhase.AwaitAction));
            Assert.That(
                turn.PendingDecision,
                Is.EqualTo(PendingDecision.ForAction(DecisionId, PlayerColor.White))
            );

            turn = turn.AwaitPromotion(PromotionDecisionId, PlayerColor.Black, PawnId);
            Assert.That(turn.Phase, Is.EqualTo(TurnPhase.AwaitPromotion));
            Assert.That(
                turn.PendingDecision,
                Is.EqualTo(
                    PendingDecision.ForPromotion(PromotionDecisionId, PlayerColor.Black, PawnId)
                )
            );

            turn = turn.AwaitAction(PromotionDecisionId + 1);
            Assert.That(turn.Phase, Is.EqualTo(TurnPhase.AwaitAction));
            Assert.That(
                turn.PendingDecision,
                Is.EqualTo(PendingDecision.ForAction(PromotionDecisionId + 1, PlayerColor.White))
            );

            turn = turn.End();
            Assert.That(turn.Phase, Is.EqualTo(TurnPhase.Ended));
            Assert.That(turn.PendingDecision, Is.Null);
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void AwaitPromotion_WhileResolving_Throws()
        {
            var turn = new TurnContext(1, PlayerColor.White, EnPassantInfo.None);

            Assert.Throws<InvalidOperationException>(() =>
                turn.AwaitPromotion(PromotionDecisionId, PlayerColor.White, PawnId)
            );
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void AwaitAction_AfterTurnEnded_Throws()
        {
            var turn = TurnWithMoves(1).End();

            Assert.Throws<InvalidOperationException>(() => turn.AwaitAction(DecisionId));
        }

        [Test]
        [Category(TestCategory.Exception)]
        public void GrantBudget_AfterActionWaitOpened_Throws()
        {
            var turn = TurnWithMoves(1);

            Assert.Throws<InvalidOperationException>(() =>
                turn.GrantBudget(
                    BudgetKind.Move,
                    1,
                    new BudgetOptions(isUniquePerPiece: true, isBudgetOptional: true)
                )
            );
        }
    }
}
