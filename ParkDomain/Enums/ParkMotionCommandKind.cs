namespace UnoChessShared.ParkDomain.Enums
{
    /// <summary>
    /// A kind of motion command.
    /// </summary>
    public enum ParkMotionCommandKind : byte
    {
        None = 0,
        Stop = 1,
        Move = 2,
        Dash = 3,
        Jump = 4,
    }
}
