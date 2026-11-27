using System;
using UnoChessShared.BattleDomain.Enums;
using UnoChessShared.Protocol.Codes;

namespace UnoChessShared.Protocol.Mapping
{
    /// <summary>
    /// A table mapping each <see cref="CommandRejection"/> to its fixed battle <see cref="ErrorCode"/>.
    /// </summary>
    public static class CommandRejectionErrorCodeTable
    {
        public static ErrorCode ToErrorCode(CommandRejection value) =>
            value switch
            {
                CommandRejection.None => ErrorCode.None,
                CommandRejection.GameOver => ErrorCode.GameOver,
                CommandRejection.NotYourTurn => ErrorCode.NotYourTurn,
                CommandRejection.UnknownCommand => ErrorCode.UnknownCommand,
                CommandRejection.CardDisallowsMove => ErrorCode.CardDisallowsMove,
                CommandRejection.PieceNotFound => ErrorCode.PieceNotFound,
                CommandRejection.NotYourPiece => ErrorCode.NotYourPiece,
                CommandRejection.PieceAlreadyMoved => ErrorCode.PieceAlreadyMoved,
                CommandRejection.IllegalMove => ErrorCode.IllegalMove,
                CommandRejection.InvalidPromotionType => ErrorCode.InvalidPromotionType,
                CommandRejection.CardDisallowsSummon => ErrorCode.CardDisallowsSummon,
                CommandRejection.KingCannotBeSummoned => ErrorCode.KingCannotBeSummoned,
                CommandRejection.InvalidSquare => ErrorCode.InvalidSquare,
                CommandRejection.OutsideHomeZone => ErrorCode.OutsideHomeZone,
                CommandRejection.SquareOccupied => ErrorCode.SquareOccupied,
                CommandRejection.OwnershipLimitReached => ErrorCode.OwnershipLimitReached,
                CommandRejection.CardDisallowsSwap => ErrorCode.CardDisallowsSwap,
                CommandRejection.MyPieceNotYours => ErrorCode.MyPieceNotYours,
                CommandRejection.TheirPieceNotOpponents => ErrorCode.TheirPieceNotOpponents,
                CommandRejection.SwapBreaksOwnershipLimit => ErrorCode.SwapBreaksOwnershipLimit,
                CommandRejection.BudgetNotSpent => ErrorCode.BudgetNotSpent,
                CommandRejection.KingCannotBeSwapped => ErrorCode.KingCannotBeSwapped,
                CommandRejection.UnknownPieceType => ErrorCode.UnknownPieceType,
                CommandRejection.StaleDecision => ErrorCode.StaleDecision,
                CommandRejection.AwaitingPromotion => ErrorCode.AwaitingPromotion,
                CommandRejection.NoPromotionPending => ErrorCode.NoPromotionPending,
                CommandRejection.Stalled => ErrorCode.Stalled,
                CommandRejection.NotYourDecision => ErrorCode.NotYourDecision,
                _ => throw new ArgumentOutOfRangeException(
                    nameof(value),
                    value,
                    "CommandRejection has no error code."
                ),
            };
    }
}
