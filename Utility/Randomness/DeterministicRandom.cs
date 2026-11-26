using System.Collections.Generic;

namespace UnoChessShared.Utility.Randomness
{
    /// <summary>
    /// A platform-independent deterministic RNG (xorshift32).
    /// </summary>
    public sealed class DeterministicRandom
    {
        /// <summary>
        /// Replaces a zero seed, since xorshift never leaves the all-zero state (2^32 divided by the golden ratio).
        /// </summary>
        private const uint ZeroSeedReplacement = 0x9E3779B9;

        private uint _state;

        public DeterministicRandom(int seed)
        {
            _state = (uint)seed;
            if (_state == 0)
                _state = ZeroSeedReplacement;
        }

        public uint NextUInt()
        {
            var x = _state;
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            _state = x;
            return x;
        }

        public int Next(int maxExclusive) => (int)(NextUInt() % (uint)maxExclusive);

        public void Shuffle<T>(IList<T> list)
        {
            for (var i = list.Count - 1; i > 0; i--)
            {
                var j = Next(i + 1);
                var tmp = list[i];
                list[i] = list[j];
                list[j] = tmp;
            }
        }
    }
}
