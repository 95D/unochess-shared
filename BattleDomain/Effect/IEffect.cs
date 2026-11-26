namespace UnoChessShared.BattleDomain.Effect
{
    /// <summary>
    /// A card effect behavior applied to the engine through <see cref="IEffectContext"/>.
    /// </summary>
    internal interface IEffect
    {
        void Apply(IEffectContext ctx);
    }
}
