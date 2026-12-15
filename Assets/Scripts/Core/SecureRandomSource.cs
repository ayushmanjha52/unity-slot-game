using System;
using System.Security.Cryptography;

namespace SlotGame.Core
{
    /// <summary>
    /// Cryptographically strong RNG used for every spin outcome.
    /// <para>
    /// Uses rejection sampling so that every value in the range is exactly equally likely
    /// (a plain "random % n" would slightly favour low numbers = unfair reels).
    /// Some platforms (e.g. certain WebGL runtimes) may not support the crypto provider,
    /// so we transparently fall back to a well-seeded System.Random.
    /// </para>
    /// </summary>
    public sealed class SecureRandomSource : IRandomSource
    {
        private readonly RandomNumberGenerator _crypto;
        private readonly Random _fallback;
        private readonly byte[] _buffer = new byte[4];

        public bool IsCryptographic => _crypto != null;

        public SecureRandomSource()
        {
            try
            {
                _crypto = RandomNumberGenerator.Create();
                _crypto.GetBytes(_buffer); // probe once: throws early if unsupported
            }
            catch (Exception)
            {
                _crypto = null;
                // Seed from several entropy sources so two sessions never share a sequence.
                int seed = Environment.TickCount ^ Guid.NewGuid().GetHashCode();
                _fallback = new Random(seed);
            }
        }

        public int Next(int maxExclusive)
        {
            if (maxExclusive <= 0) throw new ArgumentOutOfRangeException(nameof(maxExclusive));
            if (_crypto == null) return _fallback.Next(maxExclusive);

            // Rejection sampling: discard values from the incomplete last "bucket".
            uint range = (uint)maxExclusive;
            uint limit = uint.MaxValue - (uint.MaxValue % range);
            uint value;
            do
            {
                _crypto.GetBytes(_buffer);
                value = BitConverter.ToUInt32(_buffer, 0);
            } while (value >= limit);

            return (int)(value % range);
        }
    }
}
