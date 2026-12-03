namespace UnoChessShared.ParkDomain.Enums
{
    /// <summary>
    /// An action that occupies the player for a fixed time, interrupting its move or stop, which resumes when it ends.
    /// </summary>
    public enum ParkDiscreteActionKind : byte
    {
        None = 0,
        Dash = 1,
        Jump = 2,
    }
}
