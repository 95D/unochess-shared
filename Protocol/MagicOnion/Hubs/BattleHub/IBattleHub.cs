using System.Threading.Tasks;
using MagicOnion;
using UnoChessShared.Protocol.Payloads.Battle;
using UnoChessShared.Protocol.Payloads.Battle.Event;
using UnoChessShared.Protocol.Payloads.Common;

namespace UnoChessShared.Protocol.Hubs.BattleHub
{
    /// <summary>
    /// A streaming hub through which the client sends battle commands and receives the server's judged events,
    /// identifying the caller by the connection's auth token and taking enum arguments as wire ids.
    /// </summary>
    public interface IBattleHub : IStreamingHub<IBattleHub, IBattleHubReceiver>
    {
        /// <summary>
        /// Joins the match as the authenticated player; fails unless that player is a participant.
        /// </summary>
        Task<JoinBattleResultPayload> JoinAsync(string matchId);

        /// <inheritdoc cref="BattleDomain.Command.MoveCommand"/>
        Task<CommandResultPayload> MoveAsync(int pieceId, int toSquare);

        /// <inheritdoc cref="BattleDomain.Command.PromoteCommand"/>
        /// <param name="type">wire id: PieceTypeIndexTable</param>
        Task<CommandResultPayload> PromoteAsync(int pawnId, byte type);

        /// <inheritdoc cref="BattleDomain.Command.SummonCommand"/>
        /// <param name="type">wire id: PieceTypeIndexTable</param>
        Task<CommandResultPayload> SummonAsync(byte type, int square);

        /// <inheritdoc cref="BattleDomain.Command.SwapCommand"/>
        Task<CommandResultPayload> SwapAsync(int myPieceId, int theirPieceId);

        /// <inheritdoc cref="BattleDomain.Command.EndTurnCommand"/>
        Task<CommandResultPayload> EndTurnAsync();

        /// <inheritdoc cref="BattleDomain.Command.ResignCommand"/>
        Task<CommandResultPayload> ResignAsync();

        /// <summary>
        /// The match's events after the given Seq, oldest first, for catching up after a reconnect.
        /// </summary>
        Task<GameEventPayload[]> GetEventsSinceAsync(long seq);
    }
}
