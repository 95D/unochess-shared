namespace UnoChessShared.BattleDomain.Enums
{
    /// <summary>
    /// A kind of atomic board change carried by a <see cref="Model.BoardOp"/>.
    /// </summary>
    public enum BoardOpType : byte
    {
        Move = 0,
        Remove = 1,
        Restore = 2,
        ChangeType = 3,
        ChangeOwner = 4,
        Swap = 5,
    }
}
