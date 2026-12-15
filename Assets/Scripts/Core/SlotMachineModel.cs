using System;
using System.Collections.Generic;

namespace SlotGame.Core
{
    /// <summary>
    /// Pure game state + rules (no Unity dependencies): balance, bet, free spins and spin resolution.
    /// Keeping this separate from MonoBehaviours makes the logic easy to read and to test.
    /// </summary>
    public sealed class SlotMachineModel
    {
        public static readonly int[] BetSteps = { 1, 2, 5, 10, 25, 50, 100 };

        private readonly IReadOnlyList<SymbolDefinition> _symbols;
        private readonly WeightedSymbolPicker _picker;
        private readonly PayTable _payTable;
        private readonly int _reelCount;
        private int _betStepIndex;

        public int Balance { get; private set; }
        public int FreeSpins { get; private set; }
        public int Bet => BetSteps[_betStepIndex];
        public int ReelCount => _reelCount;
        public IReadOnlyList<SymbolDefinition> Symbols => _symbols;
        public WeightedSymbolPicker Picker => _picker;
        public int TotalWon { get; private set; }
        public int SpinsPlayed { get; private set; }

        public event Action StateChanged;

        public SlotMachineModel(IReadOnlyList<SymbolDefinition> symbols, IRandomSource random,
                                int reelCount, int startingBalance, int freeSpinsForBonus)
        {
            _symbols = symbols;
            _reelCount = reelCount;
            _picker = new WeightedSymbolPicker(symbols, random);
            _payTable = new PayTable(symbols, freeSpinsForBonus);
            Balance = startingBalance;
            _betStepIndex = 2; // start at 5 credits
        }

        public bool CanSpin => FreeSpins > 0 || Balance >= Bet;

        public void IncreaseBet() { if (_betStepIndex < BetSteps.Length - 1) { _betStepIndex++; StateChanged?.Invoke(); } }
        public void DecreaseBet() { if (_betStepIndex > 0) { _betStepIndex--; StateChanged?.Invoke(); } }

        /// <summary>Takes the bet (or consumes a free spin), rolls every reel and pays out immediately.
        /// The UI animates towards the already-decided result.</summary>
        public SpinResult Spin()
        {
            if (!CanSpin) throw new InvalidOperationException("Not enough credits to spin.");

            bool freeSpin = FreeSpins > 0;
            if (freeSpin) FreeSpins--; else Balance -= Bet;

            var reels = new int[_reelCount];
            for (int i = 0; i < _reelCount; i++) reels[i] = _picker.PickIndex();

            int payout = _payTable.CalculatePayout(reels, Bet, out int winningSymbol, out int freeSpinsWon);
            Balance += payout;
            FreeSpins += freeSpinsWon;
            TotalWon += payout;
            SpinsPlayed++;

            StateChanged?.Invoke();
            return new SpinResult(reels, payout > 0 || freeSpinsWon > 0, winningSymbol, Bet, payout, freeSpinsWon, freeSpin);
        }

        /// <summary>Theoretical return-to-player for the current symbol set (shown in the paytable).</summary>
        public double TheoreticalRtp()
        {
            double rtp = 0;
            for (int i = 0; i < _symbols.Count; i++)
                rtp += Math.Pow(_picker.Probability(i), _reelCount) * _symbols[i].payoutMultiplier;
            return rtp;
        }

        /// <summary>Lets a broke player continue the demo.</summary>
        public void Refill(int amount) { Balance += amount; StateChanged?.Invoke(); }
    }
}
