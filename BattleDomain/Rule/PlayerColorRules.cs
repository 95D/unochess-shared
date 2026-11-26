using System;
using UnoChessShared.BattleDomain.Enums;

namespace UnoChessShared.BattleDomain.Rule
{
    /// <summary>
    /// A turn-order extension on PlayerColor that gives the opponent side.
    /// </summary>
    public static class PlayerColorRules
    {
        public static PlayerColor Opponent(this PlayerColor color) =>
            color switch
            {
                PlayerColor.Black => PlayerColor.White,
                PlayerColor.White => PlayerColor.Black,
                _ => throw new ArgumentOutOfRangeException(
                    nameof(color),
                    color,
                    "Only a side has an opponent."
                ),
            };
    }
}
