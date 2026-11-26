using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.BattleDomain.Engine
{
    /// <summary>
    /// A per-turn log holding the one card log of the turn, owned by the BattleEngine Aggregate.
    /// Each change makes a new log, which the battle history then holds.
    /// </summary>
    /// <remarks>
    /// Board state = initial state + the ops of every card, in order.
    /// A Reverse card's ops are the inverse of the previous card's ops, so reversing a reverse follows the same rule.
    /// </remarks>
    public sealed record TurnLog
    {
        internal TurnLog(int turnId, PlayerColor player)
        {
            TurnId = turnId;
            Player = player;
        }

        public int TurnId { get; }
        public PlayerColor Player { get; }

        /// <summary>
        /// The card drawn in this turn and the board ops it produced; null only while the turn is opening.
        /// </summary>
        public CardLog CardLog { get; internal init; }
    }
}
