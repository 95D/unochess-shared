using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.BattleDomain.Engine
{
    /// <summary>
    /// A processor that advances turns on the session: it begins and ends them, draws and resolves their cards and grants their budgets.
    /// It never reads a player command apart from ending the turn.
    /// </summary>
    internal interface ITurnProcessor
    {
        /// <summary>
        /// Starting from the given player's turn, advances until a turn awaits an action, or stalls the session.
        /// </summary>
        void RunTurnsFrom(PlayerColor player);

        /// <summary>
        /// After an action, ends the turn when the budget is spent or nothing legal is left,
        /// unless the game ended or a promotion choice is pending.
        /// </summary>
        void ContinueAfterAction();

        void EndTurnAndContinue(TurnEndReason reason);

        /// <summary>
        /// Ends the turn on the player's request, or returns why the turn cannot end yet.
        /// </summary>
        CommandRejection EndTurnByCommand();
    }
}
