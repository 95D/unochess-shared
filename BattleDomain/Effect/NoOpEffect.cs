namespace UnoChessShared.BattleDomain.Effect
{
    /// <summary>
    /// A card effect that does nothing.
    /// </summary>
    internal sealed class NoOpEffect : IEffect
    {
        public void Apply(IEffectContext ctx) { }
    }
}
