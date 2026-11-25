namespace UnoChessShared.BattleDomain.Spec
{
    /// <summary>
    /// A source an effect takes its count from.
    /// </summary>
    public enum EffectCountSource : byte
    {
        /// <summary>
        /// The fixed number written in EffectSpec.Count.
        /// </summary>
        Fixed = 0,

        /// <summary>
        /// The value of the number card that triggered the effect.
        /// </summary>
        CardNumber = 1,
    }
}
