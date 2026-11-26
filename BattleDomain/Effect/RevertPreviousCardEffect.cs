namespace UnoChessShared.BattleDomain.Effect
{
    /// <summary>
    /// A card effect that performs a Reverse through the effect context.
    /// </summary>
    internal sealed class RevertPreviousCardEffect : IEffect
    {
        public void Apply(IEffectContext ctx) => ctx.RevertPreviousCard();
    }
}
