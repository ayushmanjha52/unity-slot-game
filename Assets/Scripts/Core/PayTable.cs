using System.Collections.Generic;

namespace SlotGame.Core
{
    /// <summary>Win rules. The core rule from the brief: the player wins only when ALL reels
    /// show the same symbol; the payout is bet x that symbol's multiplier.</summary>
    public sealed class PayTable
    {
        private readonly IReadOnlyList<SymbolDefinition> _symbols;
        private readonly int _freeSpinsForBonus;

        public PayTable(IReadOnlyList<SymbolDefinition> symbols, int freeSpinsForBonus)
        {
            _symbols = symbols;
            _freeSpinsForBonus = freeSpinsForBonus;
        }

        /// <summary>Returns true when every reel shows the same symbol.</summary>
        public static bool AllSame(int[] reels, out int symbolIndex)
        {
            symbolIndex = reels.Length > 0 ? reels[0] : -1;
            for (int i = 1; i < reels.Length; i++)
                if (reels[i] != symbolIndex) return false;
            return reels.Length > 0;
        }

        public int CalculatePayout(int[] reels, int bet, out int winningSymbol, out int freeSpins)
        {
            freeSpins = 0;
            if (!AllSame(reels, out winningSymbol)) { winningSymbol = -1; return 0; }

            var symbol = _symbols[winningSymbol];
            if (symbol.isBonusSymbol) freeSpins = _freeSpinsForBonus;
            return bet * symbol.payoutMultiplier;
        }
    }
}
