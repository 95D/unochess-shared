using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using UnoChessShared.BattleDomain.Event;
using UnoChessShared.BattleDomain.Rule;
using UnoChessShared.Protocol.Mapping.IndexTables;
using UnoChessShared.Protocol.Payloads.Battle.Event;

namespace UnoChessShared.Protocol.Mapping
{
    /// <summary>
    /// A pure mapper between <see cref="GameEvent"/> and <see cref="GameEventPayload"/>.
    /// </summary>
    public static class GameEventPayloadMapper
    {
        public static GameEventPayload ToWire(GameEvent e)
        {
            switch (e)
            {
                case GameStartedEvent x:
                    return new GameStartedEventPayload
                    {
                        Seq = x.Seq,
                        TurnId = x.TurnId,
                        RuleSetId = x.RuleSetId,
                        FirstPlayer = PlayerColorIndexTable.ToWire(x.FirstPlayer),
                        Pieces = MapList(x.Pieces, PieceSnapshotPayloadMapper.ToWire),
                        DeckCount = x.DeckCount,
                        Constraints = ConstraintsPayloadMapper.ToWire(x.Constraints),
                    };
                case TurnStartedEvent x:
                    return new TurnStartedEventPayload
                    {
                        Seq = x.Seq,
                        TurnId = x.TurnId,
                        Player = PlayerColorIndexTable.ToWire(x.Player),
                    };
                case CardDrawnEvent x:
                    return new CardDrawnEventPayload
                    {
                        Seq = x.Seq,
                        TurnId = x.TurnId,
                        Player = PlayerColorIndexTable.ToWire(x.Player),
                        Card = CardPayloadMapper.ToWire(x.Card),
                        DeckRemaining = x.DeckRemaining,
                    };
                case BudgetGrantedEvent x:
                    return new BudgetGrantedEventPayload
                    {
                        Seq = x.Seq,
                        TurnId = x.TurnId,
                        Player = PlayerColorIndexTable.ToWire(x.Player),
                        Kind = BudgetKindIndexTable.ToWire(x.Kind),
                        Count = x.Count,
                        IsUniquePerPiece = x.IsUniquePerPiece,
                        IsBudgetOptional = x.IsBudgetOptional,
                        EnPassantSquare = x.EnPassant.TargetSquare,
                        EnPassantPawnId = x.EnPassant.PawnId,
                    };
                case ActionAppliedEvent x:
                    return new ActionAppliedEventPayload
                    {
                        Seq = x.Seq,
                        TurnId = x.TurnId,
                        Player = PlayerColorIndexTable.ToWire(x.Player),
                        Kind = ActionKindIndexTable.ToWire(x.Kind),
                        Ops = MapList(x.Ops, BoardOpPayloadMapper.ToWire),
                        RemainingBudget = x.RemainingBudget,
                    };
                case CardRevertedEvent x:
                    return new CardRevertedEventPayload
                    {
                        Seq = x.Seq,
                        TurnId = x.TurnId,
                        Player = PlayerColorIndexTable.ToWire(x.Player),
                        TargetTurnId = x.TargetTurnId,
                        Direction = RevertDirectionIndexTable.ToWire(x.Direction),
                        Ops = MapList(x.Ops, BoardOpPayloadMapper.ToWire),
                    };
                case TurnEndedEvent x:
                    return new TurnEndedEventPayload
                    {
                        Seq = x.Seq,
                        TurnId = x.TurnId,
                        Player = PlayerColorIndexTable.ToWire(x.Player),
                        Reason = TurnEndReasonIndexTable.ToWire(x.Reason),
                    };
                case PromotionPendingEvent x:
                    return new PromotionPendingEventPayload
                    {
                        Seq = x.Seq,
                        TurnId = x.TurnId,
                        Player = PlayerColorIndexTable.ToWire(x.Player),
                        PawnId = x.PawnId,
                        Square = x.Square,
                    };
                case GameOverEvent x:
                    return new GameOverEventPayload
                    {
                        Seq = x.Seq,
                        TurnId = x.TurnId,
                        Winner = PlayerColorIndexTable.ToWire(x.Winner),
                        Reason = GameOverReasonIndexTable.ToWire(x.Reason),
                    };
                case null:
                    throw new ArgumentNullException(nameof(e));
                default:
                    throw new NotSupportedException($"Unmapped domain event {e.GetType().Name}.");
            }
        }

        public static GameEvent ToDomain(GameEventPayload e)
        {
            switch (e)
            {
                case GameStartedEventPayload x:
                    return new GameStartedEvent(
                        x.Seq,
                        x.RuleSetId,
                        PlayerColorIndexTable.ToDomain(x.FirstPlayer),
                        MapList(x.Pieces, PieceSnapshotPayloadMapper.ToDomain).ToImmutableArray(),
                        x.DeckCount,
                        ConstraintsPayloadMapper.ToDomain(x.Constraints)
                    );
                case TurnStartedEventPayload x:
                    return new TurnStartedEvent(
                        x.Seq,
                        x.TurnId,
                        PlayerColorIndexTable.ToDomain(x.Player)
                    );
                case CardDrawnEventPayload x:
                    return new CardDrawnEvent(
                        x.Seq,
                        x.TurnId,
                        PlayerColorIndexTable.ToDomain(x.Player),
                        CardPayloadMapper.ToDomain(x.Card),
                        x.DeckRemaining
                    );
                case BudgetGrantedEventPayload x:
                    return new BudgetGrantedEvent(
                        x.Seq,
                        x.TurnId,
                        PlayerColorIndexTable.ToDomain(x.Player),
                        BudgetKindIndexTable.ToDomain(x.Kind),
                        x.Count,
                        x.IsUniquePerPiece,
                        x.IsBudgetOptional,
                        new EnPassantInfo(x.EnPassantSquare, x.EnPassantPawnId)
                    );
                case ActionAppliedEventPayload x:
                    return new ActionAppliedEvent(
                        x.Seq,
                        x.TurnId,
                        PlayerColorIndexTable.ToDomain(x.Player),
                        ActionKindIndexTable.ToDomain(x.Kind),
                        MapList(x.Ops, BoardOpPayloadMapper.ToDomain).ToImmutableArray(),
                        x.RemainingBudget
                    );
                case CardRevertedEventPayload x:
                    return new CardRevertedEvent(
                        x.Seq,
                        x.TurnId,
                        PlayerColorIndexTable.ToDomain(x.Player),
                        x.TargetTurnId,
                        RevertDirectionIndexTable.ToDomain(x.Direction),
                        MapList(x.Ops, BoardOpPayloadMapper.ToDomain).ToImmutableArray()
                    );
                case TurnEndedEventPayload x:
                    return new TurnEndedEvent(
                        x.Seq,
                        x.TurnId,
                        PlayerColorIndexTable.ToDomain(x.Player),
                        TurnEndReasonIndexTable.ToDomain(x.Reason)
                    );
                case PromotionPendingEventPayload x:
                    return new PromotionPendingEvent(
                        x.Seq,
                        x.TurnId,
                        PlayerColorIndexTable.ToDomain(x.Player),
                        x.PawnId,
                        x.Square
                    );
                case GameOverEventPayload x:
                    return new GameOverEvent(
                        x.Seq,
                        x.TurnId,
                        PlayerColorIndexTable.ToDomain(x.Winner),
                        GameOverReasonIndexTable.ToDomain(x.Reason)
                    );
                case null:
                    throw new ArgumentNullException(nameof(e));
                default:
                    throw new NotSupportedException($"Unmapped wire event {e.GetType().Name}.");
            }
        }

        public static GameEventPayload[] ToWire(IReadOnlyList<GameEvent> events) =>
            MapList(events, ToWire).ToArray();

        public static List<GameEvent> ToDomain(IReadOnlyList<GameEventPayload> events) =>
            MapList(events, ToDomain);

        private static List<TOut> MapList<TIn, TOut>(IReadOnlyList<TIn> source, Func<TIn, TOut> map)
        {
            if (source == null)
                return new List<TOut>();
            var result = new List<TOut>(source.Count);
            for (var i = 0; i < source.Count; i++)
                result.Add(map(source[i]));
            return result;
        }
    }
}
