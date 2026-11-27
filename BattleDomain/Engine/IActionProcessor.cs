using UnoChessShared.BattleDomain.Command;
using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.BattleDomain.Engine
{
    /// <summary>
    /// A processor that validates and applies one player action on the session without advancing the turn.
    /// A rejected action leaves the session and its events untouched.
    /// </summary>
    internal interface IActionProcessor
    {
        CommandRejection Move(MoveCommand command);

        CommandRejection Summon(SummonCommand command);

        CommandRejection Swap(SwapCommand command);

        /// <summary>
        /// Promotes the pawn the turn waits for and reopens the action wait; the caller has checked the choice.
        /// </summary>
        void Promote(PieceType type);
    }
}
