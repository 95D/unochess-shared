using UnoChessShared.BattleDomain.BoardSquare;
using UnoChessShared.BattleDomain.Model;

namespace UnoChessShared.BattleDomain.Rule
{
    /// <summary>
    /// An en passant opportunity (the capturable square and the pawn that would be captured), where <see cref="None"/> means there is none.
    /// </summary>
    /// <param name="PawnId">The pawn that would be captured, or <see cref="PieceIds.None"/>.</param>
    public sealed record EnPassantInfo(
        int TargetSquare = SquareIndex.None,
        int PawnId = PieceIds.None
    )
    {
        public static EnPassantInfo None { get; } = new EnPassantInfo();

        public bool HasTarget => PawnId != PieceIds.None;
    }
}
