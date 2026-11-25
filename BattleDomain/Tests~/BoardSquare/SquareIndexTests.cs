using NUnit.Framework;
using UnoChessShared.BattleDomain.BoardSquare;
using UnoChessShared.BattleDomain.Tests.Support;

namespace UnoChessShared.BattleDomain.Tests.BoardSquare
{
    /// <summary>
    /// A unit test for <see cref="SquareIndex"/>.
    /// </summary>
    [TestFixture]
    public sealed class SquareIndexTests
    {
        [Category(TestCategory.Success)]
        [TestCase("a1", 0)]
        [TestCase("h1", 7)]
        [TestCase("e7", 52)]
        [TestCase("h8", 63)]
        public void Algebraic_RoundTrips(string text, int square)
        {
            Assert.That(SquareIndex.FromAlgebraic(text), Is.EqualTo(square));
            Assert.That(SquareIndex.ToAlgebraic(square), Is.EqualTo(text));
            Assert.That(
                SquareIndex.Of(SquareIndex.File(square), SquareIndex.Rank(square)),
                Is.EqualTo(square)
            );
        }

        [Category(TestCategory.Success)]
        [TestCase(null)]
        [TestCase("")]
        [TestCase("i1")]
        [TestCase("a9")]
        [TestCase("e10")]
        public void FromAlgebraic_InvalidText_IsNone(string text)
        {
            Assert.That(SquareIndex.FromAlgebraic(text), Is.EqualTo(SquareIndex.None));
        }

        [Category(TestCategory.Success)]
        [TestCase(SquareIndex.None)]
        [TestCase(SquareIndex.Count)]
        public void OutOfRange_IsInvalid(int square)
        {
            Assert.That(SquareIndex.IsValid(square), Is.False);
            Assert.That(SquareIndex.ToAlgebraic(square), Is.EqualTo("-"));
        }
    }
}
