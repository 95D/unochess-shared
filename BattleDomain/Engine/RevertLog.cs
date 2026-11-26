using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Event;

namespace UnoChessShared.BattleDomain.Engine
{
    /// <summary>
    /// A record of what a Reverse card inverted.
    /// </summary>
    public sealed record RevertLog
    {
        internal RevertLog(int targetTurnId, RevertDirection direction)
        {
            TargetTurnId = targetTurnId;
            Direction = direction;
        }

        /// <summary>
        /// The turn whose card was inverted, or <see cref="GameStartedEvent.BeforeFirstTurn"/> when no card came before.
        /// </summary>
        public int TargetTurnId { get; }

        public RevertDirection Direction { get; }
    }
}
