using MessagePack;

namespace UnoChessShared.Protocol.Payloads.Park
{
    /// <summary>
    /// A wire payload of one player's state in the park.
    /// </summary>
    [MessagePackObject]
    public sealed class ParkPlayerPayload
    {
        [Key(0)]
        public string PlayerId { get; set; }

        [Key(1)]
        public string Nickname { get; set; }

        [Key(2)]
        public float X { get; set; }

        [Key(3)]
        public float Z { get; set; }

        [Key(4)]
        public string CharacterId { get; set; }
    }
}
