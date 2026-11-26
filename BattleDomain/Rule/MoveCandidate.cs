using UnoChessShared.BattleDomain.BoardSquare;
using UnoChessShared.BattleDomain.Model;

namespace UnoChessShared.BattleDomain.Rule
{
    /// <summary>
    /// A candidate destination for one piece, with its capture, castling and promotion details.
    /// </summary>
    /// <param name="CapturedPieceId">The piece this move captures, or <see cref="PieceIds.None"/>.</param>
    /// <param name="IsPromotion">Whether the pawn lands on its promotion rank, a hint for client highlights; the engine checks the board after the action instead.</param>
    public sealed record MoveCandidate(
        int To = SquareIndex.None,
        int CapturedPieceId = PieceIds.None,
        bool IsEnPassant = false,
        bool IsCastling = false,
        int CastlingRookId = PieceIds.None,
        int CastlingRookFrom = SquareIndex.None,
        int CastlingRookTo = SquareIndex.None,
        bool IsPromotion = false
    );
}
