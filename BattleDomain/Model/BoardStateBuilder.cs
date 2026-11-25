using System.Collections.Immutable;
using UnoChessShared.BattleDomain.BoardSquare;
using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.BattleDomain.Model
{
    /// <summary>
    /// A one-shot working copy of a board state that applies ops in place and then builds the next immutable state.
    /// </summary>
    internal sealed class BoardStateBuilder
    {
        private readonly ImmutableArray<int>.Builder _squares;
        private readonly ImmutableDictionary<int, PieceSnapshot>.Builder _onBoard;
        private readonly ImmutableDictionary<int, PieceSnapshot>.Builder _captured;
        private int _nextPieceId;

        public BoardStateBuilder(BoardState board)
        {
            _squares = board.Squares.ToBuilder();
            _onBoard = board.OnBoard.ToBuilder();
            _captured = board.Captured.ToBuilder();
            _nextPieceId = board.NextPieceId;
        }

        public void Apply(BoardOp op)
        {
            switch (op.Type)
            {
                case BoardOpType.Move:
                case BoardOpType.Remove:
                case BoardOpType.Restore:
                case BoardOpType.ChangeType:
                case BoardOpType.ChangeOwner:
                    ApplyTransition(op);
                    break;
                case BoardOpType.Swap:
                    ApplySwap(op);
                    break;
                default:
                    throw BoardOpGuard.Inconsistent(op, "the op type is unknown");
            }
        }

        /// <summary>
        /// Builds the state the applied ops left; the builder is spent afterwards.
        /// </summary>
        public BoardState ToImmutable() =>
            new BoardState(
                _squares.MoveToImmutable(),
                _onBoard.ToImmutable(),
                _captured.ToImmutable(),
                _nextPieceId
            );

        private void ApplyTransition(BoardOp op)
        {
            BoardOpGuard.RequireCurrent(op, Locate(op.PieceId));
            BoardOpGuard.RequirePlaceable(op, GetBySquare(op.After.Square));
            Take(op.PieceId, op.Before);
            Put(op.PieceId, op.After);
        }

        private void ApplySwap(BoardOp op)
        {
            BoardOpGuard.RequireCurrent(op, Locate(op.PieceId));
            var other = GetBySquare(op.After.Square);
            BoardOpGuard.RequireSwappable(op, other);
            _squares[op.Before.Square] = other.Id;
            _squares[op.After.Square] = op.PieceId;
            _onBoard[op.PieceId] = op.After.ToSnapshot(op.PieceId);
            _onBoard[other.Id] = other with { Square = op.Before.Square };
        }

        private PieceSnapshot GetBySquare(int square)
        {
            if (!SquareIndex.IsValid(square))
                return null;
            var id = _squares[square];
            return id == PieceIds.None ? null : _onBoard[id];
        }

        private PieceTransitionState Locate(int pieceId)
        {
            if (_onBoard.TryGetValue(pieceId, out var onBoard))
                return PieceTransitionState.Of(onBoard, PieceChannel.Board);
            if (_captured.TryGetValue(pieceId, out var captured))
                return PieceTransitionState.Of(captured, PieceChannel.Captured);
            return null;
        }

        private void Take(int pieceId, PieceTransitionState before)
        {
            switch (before.Channel)
            {
                case PieceChannel.Board:
                    _squares[before.Square] = PieceIds.None;
                    _onBoard.Remove(pieceId);
                    break;
                case PieceChannel.Captured:
                    _captured.Remove(pieceId);
                    break;
            }
        }

        private void Put(int pieceId, PieceTransitionState after)
        {
            switch (after.Channel)
            {
                case PieceChannel.Board:
                    _onBoard[pieceId] = after.ToSnapshot(pieceId);
                    _squares[after.Square] = pieceId;
                    if (pieceId >= _nextPieceId)
                        _nextPieceId = pieceId + 1;
                    break;
                case PieceChannel.Captured:
                    _captured[pieceId] = after.ToSnapshot(pieceId);
                    break;
            }
        }
    }
}
