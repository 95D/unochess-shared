namespace UnoChessShared.BattleDomain.Enums
{
    /// <summary>
    /// A playback direction of reverted ops.
    /// </summary>
    public enum RevertDirection : byte
    {
        /// <summary>
        /// Rewinds a turn.
        /// </summary>
        Rewind = 0,

        /// <summary>
        /// Replays a turn that an earlier Reverse cancelled.
        /// </summary>
        Replay = 1,
    }
}
