namespace SlotGame.Core
{
    /// <summary>Abstraction over a random number generator so the game logic can be unit-tested
    /// with a deterministic source and shipped with a secure one.</summary>
    public interface IRandomSource
    {
        /// <summary>Returns a uniformly distributed integer in [0, maxExclusive).</summary>
        int Next(int maxExclusive);
    }
}
