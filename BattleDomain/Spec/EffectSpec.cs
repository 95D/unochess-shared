using System;
using UnoChessShared.BattleDomain.Model;

namespace UnoChessShared.BattleDomain.Spec
{
    /// <summary>
    /// A rule data entry that defines one effect of a card.
    /// </summary>
    /// <param name="Count">The budget count when CountSource is Fixed; ignored otherwise.</param>
    public sealed record EffectSpec(
        EffectType Type = EffectType.None,
        EffectCountSource CountSource = EffectCountSource.Fixed,
        int Count = 1,
        bool IsUniquePerPiece = true,
        bool IsBudgetOptional = true
    )
    {
        /// <summary>
        /// The count this effect has for the card, taken from its CountSource.
        /// </summary>
        public int ResolveCount(Card card) =>
            CountSource switch
            {
                EffectCountSource.Fixed => Count,
                EffectCountSource.CardNumber => card.Value,
                _ => throw new NotSupportedException($"Unknown count source '{CountSource}'."),
            };
    }
}
