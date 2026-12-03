using MessagePack;

namespace UnoChessShared.Protocol.Payloads.Park
{
    /// <summary>
    /// A clock sync reply: the client's send time echoed back and the server UTC ticks when it was handled.
    /// The client estimates the server clock as ServerNow + round trip / 2 at the time it receives this.
    /// </summary>
    [MessagePackObject]
    public sealed class ClockSyncPayload
    {
        [Key(0)]
        public long ClientSentAt { get; set; }

        [Key(1)]
        public long ServerNow { get; set; }
    }
}
