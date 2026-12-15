namespace SlotGame.Core
{
    /// <summary>Immutable outcome of one spin. Decided BEFORE the reels start animating,
    /// exactly like a real slot machine: the animation only reveals the result.</summary>
    public sealed class SpinResult
    {
        public int[] SymbolIndices { get; }
        public bool IsWin { get; }
        public int WinningSymbolIndex { get; }
        public int Bet { get; }
        public int Payout { get; }
        public int FreeSpinsAwarded { get; }
        public bool WasFreeSpin { get; }

        public SpinResult(int[] symbolIndices, bool isWin, int winningSymbolIndex, int bet, int payout,
                          int freeSpinsAwarded, bool wasFreeSpin)
        {
            SymbolIndices = symbolIndices;
            IsWin = isWin;
            WinningSymbolIndex = winningSymbolIndex;
            Bet = bet;
            Payout = payout;
            FreeSpinsAwarded = freeSpinsAwarded;
            WasFreeSpin = wasFreeSpin;
        }
    }
}
