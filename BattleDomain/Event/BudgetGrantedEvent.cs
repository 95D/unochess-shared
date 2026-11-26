using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.BattleDomain.Rule;

namespace UnoChessShared.BattleDomain.Event
{
    /// <summary>
    /// A battle event announcing the action budget granted for the current turn.
    /// </summary>
    /// <param name="IsUniquePerPiece">See <see cref="Engine.TurnContext.IsUniquePerPiece"/>.</param>
    /// <param name="IsBudgetOptional">See <see cref="Engine.TurnContext.IsBudgetOptional"/>.</param>
    /// <param name="EnPassant">
    /// The en passant target the opponent's last double step left, which ChessRules ignores when the rule set disables en passant;
    /// with the locked pieces (ActionRules.LockedPieceIds) it lets a client compute the same legal moves.
    /// </param>
    public sealed record BudgetGrantedEvent(
        long Seq,
        int TurnId,
        PlayerColor Player,
        BudgetKind Kind,
        int Count,
        bool IsUniquePerPiece,
        bool IsBudgetOptional,
        EnPassantInfo EnPassant
    ) : GameEvent(Seq, TurnId)
    {
        public override string ToString() =>
            $"[{Seq}] T{TurnId} BudgetGranted {Player} {Kind} x{Count}";
    }
}
