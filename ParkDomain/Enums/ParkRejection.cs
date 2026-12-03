namespace UnoChessShared.ParkDomain.Enums
{
    /// <summary>
    /// A reason the park engine rejects a call; a rejected call emits no event.
    /// </summary>
    public enum ParkRejection : byte
    {
        None = 0,
        NotInPark = 1,
        RateLimited = 2,
        ParkFull = 3,
        InvalidCommand = 4,

        /// <summary>
        /// A discrete action is still running; every command is rejected until it ends.
        /// </summary>
        Busy = 5,
        CoolingDown = 6,
    }
}
