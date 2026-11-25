using System.Text;
using UnoChessShared.BattleDomain.BoardSquare;
using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.BattleDomain.Model
{
    /// <summary>
    /// A debugging aid that renders a board as text, rank 8 on top (uppercase = White, lowercase = Black).
    /// </summary>
    public static class BoardStateDumper
    {
        public static string Dump(BoardState board)
        {
            var sb = new StringBuilder();
            for (var rank = SquareIndex.LastRank; rank >= SquareIndex.FirstRank; rank--)
            {
                sb.Append(rank + 1).Append(' ');
                for (var file = 0; file < SquareIndex.Size; file++)
                {
                    var piece = board.GetBySquare(SquareIndex.Of(file, rank));
                    sb.Append(piece == null ? '.' : Symbol(piece));
                }
                sb.AppendLine();
            }
            sb.Append("  abcdefgh");
            return sb.ToString();
        }

        private static char Symbol(PieceSnapshot piece)
        {
            var c = piece.Type switch
            {
                PieceType.King => 'k',
                PieceType.Queen => 'q',
                PieceType.Rook => 'r',
                PieceType.Bishop => 'b',
                PieceType.Knight => 'n',
                PieceType.Pawn => 'p',
                _ => '?',
            };
            return piece.Owner == PlayerColor.White ? char.ToUpperInvariant(c) : c;
        }
    }
}
