using System;
using System.Collections.Generic;

namespace SlotGame.Core
{
    /// <summary>Picks a symbol index according to each symbol's weight (a "virtual reel strip").</summary>
    public sealed class WeightedSymbolPicker
    {
        private readonly IReadOnlyList<SymbolDefinition> _symbols;
        private readonly IRandomSource _random;
        private readonly int _totalWeight;

        public WeightedSymbolPicker(IReadOnlyList<SymbolDefinition> symbols, IRandomSource random)
        {
            _symbols = symbols ?? throw new ArgumentNullException(nameof(symbols));
            _random = random ?? throw new ArgumentNullException(nameof(random));
            foreach (var s in symbols) _totalWeight += Math.Max(1, s.weight);
        }

        public int PickIndex()
        {
            int roll = _random.Next(_totalWeight);
            for (int i = 0; i < _symbols.Count; i++)
            {
                roll -= Math.Max(1, _symbols[i].weight);
                if (roll < 0) return i;
            }
            return _symbols.Count - 1; // unreachable with valid weights
        }

        /// <summary>Probability (0..1) that one reel shows the given symbol. Used by the paytable / RTP readout.</summary>
        public double Probability(int index) => (double)Math.Max(1, _symbols[index].weight) / _totalWeight;
    }
}
