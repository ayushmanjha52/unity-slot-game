using System;
using UnityEngine;

namespace SlotGame.Core
{
    /// <summary>
    /// Static description of one reel symbol: how it looks, how often it appears
    /// and what it pays when it lands on every reel.
    /// </summary>
    [Serializable]
    public class SymbolDefinition
    {
        [Tooltip("Readable name used in the UI and logs.")]
        public string displayName;

        [Tooltip("File name (without extension) inside Assets/Resources/SlotAssets.")]
        public string spriteName;

        [Tooltip("Relative chance of this symbol being picked on a reel. Higher = more common.")]
        [Min(1)] public int weight = 1;

        [Tooltip("Payout multiplier applied to the bet when ALL reels show this symbol.")]
        [Min(0)] public int payoutMultiplier = 1;

        [Tooltip("If true, three of these also award free spins (bonus feature).")]
        public bool isBonusSymbol;

        [Tooltip("Colour of the generated placeholder when the sprite file is missing.")]
        public Color placeholderColor = Color.white;

        /// <summary>Parameterless constructor required by Unity's serializer.</summary>
        public SymbolDefinition() { }

        public SymbolDefinition(string displayName, string spriteName, int weight, int payoutMultiplier,
                                Color placeholderColor, bool isBonusSymbol = false)
        {
            this.displayName = displayName;
            this.spriteName = spriteName;
            this.weight = weight;
            this.payoutMultiplier = payoutMultiplier;
            this.placeholderColor = placeholderColor;
            this.isBonusSymbol = isBonusSymbol;
        }
    }
}
