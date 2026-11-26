using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.BattleDomain.Command
{
    /// <summary>
    /// A player command that chooses what a pawn awaiting promotion becomes; the pawn's owner sends it, even in the opponent's turn.
    /// </summary>
    public sealed record PromoteCommand(int PawnId, PieceType Type) : BattleCommand;
}
