namespace UnoChessShared.Protocol.Codes
{
    /// <summary>
    /// A wire enum of machine-readable failure codes carried by every result payload, written in four digits whose first digit is the channel.
    /// </summary>
    public enum ErrorCode : ushort
    {
        // 0000 ~ 0999: None
        None = 0000,

        // 1000 ~ 1999: System
        InvalidArgument = 1000,
        Unauthenticated = 1001,
        RateLimited = 1002,
        UpdateRequired = 1003,

        // 2000 ~ 2999: Account
        InvalidIdToken = 2000,
        InvalidNickname = 2001,
        InvalidRefreshToken = 2002,
        RefreshTokenReused = 2003,
        AccountNotFound = 2004,
        IdentityAlreadyLinked = 2005,

        // 3000 ~ 3999: Park
        NotInPark = 3000,
        PlayerNotFound = 3001,
        InviteNotFound = 3002,
        InviterLeft = 3003,
        InvalidCharacter = 3004,
        InvalidCustomRules = 3005,
        ParkFull = 3006,
        PlayerInMatch = 3007,

        // 4000 ~ 4999: Match
        MatchNotFound = 4000,
        NotAParticipant = 4001,
        NotInMatch = 4002,

        // 5000 ~ 5999: Battle
        GameOver = 5003,
        NotYourTurn = 5004,
        UnknownCommand = 5007,
        CardDisallowsMove = 5008,
        PieceNotFound = 5009,
        NotYourPiece = 5010,
        PieceAlreadyMoved = 5011,
        IllegalMove = 5012,
        InvalidPromotionType = 5013,
        CardDisallowsSummon = 5014,
        KingCannotBeSummoned = 5015,
        InvalidSquare = 5016,
        OutsideHomeZone = 5017,
        SquareOccupied = 5018,
        OwnershipLimitReached = 5019,
        CardDisallowsSwap = 5020,
        MyPieceNotYours = 5021,
        TheirPieceNotOpponents = 5022,
        SwapBreaksOwnershipLimit = 5023,
        BudgetNotSpent = 5024,
        KingCannotBeSwapped = 5025,
        UnknownPieceType = 5026,
        StaleDecision = 5027,
        AwaitingPromotion = 5028,
        NoPromotionPending = 5029,
        Stalled = 5030,
        NotYourDecision = 5031,
    }
}
