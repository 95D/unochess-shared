using System.Collections.Immutable;
using UnoChessShared.Utility.Equality;

namespace UnoChessShared.BattleDomain.Spec
{
    /// <summary>
    /// A rule data block listing every card face of the deck with its copy count.
    /// </summary>
    public sealed record DeckSpec
    {
        public ImmutableArray<DeckEntry> Cards { get; init; } = ImmutableArray<DeckEntry>.Empty;

        public bool Equals(DeckSpec other) =>
            other != null && ImmutableContentEquality.AreEqual(Cards, other.Cards);

        public override int GetHashCode() => Cards.IsDefault ? 0 : Cards.Length;
    }
}
