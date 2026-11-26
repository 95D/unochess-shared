namespace UnoChessShared.BattleDomain.Enums
{
    /// <summary>
    /// A reason the battle engine rejects a command or lifecycle call.
    /// </summary>
    public enum CommandRejection : byte
    {
        None = 0,
        GameOver = 3,
        NotYourTurn = 4,
        UnknownCommand = 7,
        CardDisallowsMove = 8,
        PieceNotFound = 9,
        NotYourPiece = 10,
        PieceAlreadyMoved = 11,
        IllegalMove = 12,

        /// <summary>
        /// A promotion choice that is not a promotion type (queen, rook, bishop or knight).
        /// </summary>
        InvalidPromotionType = 13,
        CardDisallowsSummon = 14,
        KingCannotBeSummoned = 15,
        InvalidSquare = 16,
        OutsideHomeZone = 17,
        SquareOccupied = 18,
        OwnershipLimitReached = 19,
        CardDisallowsSwap = 20,
        MyPieceNotYours = 21,
        TheirPieceNotOpponents = 22,
        SwapBreaksOwnershipLimit = 23,
        BudgetNotSpent = 24,
        KingCannotBeSwapped = 25,
        UnknownPieceType = 26,

        /// <summary>
        /// A timeout for a decision the engine no longer waits for, such as a late timer.
        /// </summary>
        StaleDecision = 27,

        /// <summary>
        /// An action while a pawn waits for its promotion choice.
        /// </summary>
        AwaitingPromotion = 28,

        /// <summary>
        /// A promotion choice for a pawn that is not awaiting one.
        /// </summary>
        NoPromotionPending = 29,

        /// <summary>
        /// A command or timeout while no player can act any more; the server then ends the match with an abort.
        /// </summary>
        Stalled = 30,

        /// <summary>
        /// A promotion choice from the player who does not own the waiting pawn, even when it is that player's turn.
        /// </summary>
        NotYourDecision = 31,
    }
}
