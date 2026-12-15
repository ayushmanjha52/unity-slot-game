using System.Collections.Generic;
using SlotGame.Assets;
using SlotGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.UI
{
    /// <summary>Info panel listing every symbol, its multiplier, its odds and the theoretical RTP.</summary>
    public class PayTablePanel : MonoBehaviour
    {
        [SerializeField] private RectTransform content;
        [SerializeField] private Text footer;
        [SerializeField] private Button closeButton;
        private bool _built;

        public void Wire(RectTransform contentRoot, Text footerText, Button close)
        {
            content = contentRoot; footer = footerText; closeButton = close;
        }

        private void Awake() => closeButton.onClick.AddListener(() => gameObject.SetActive(false));

        public void Populate(SlotMachineModel model)
        {
            if (_built) return;
            _built = true;
            IReadOnlyList<SymbolDefinition> symbols = model.Symbols;
            float rowHeight = 110f;
            float startY = (symbols.Count - 1) * rowHeight * 0.5f;
            for (int i = 0; i < symbols.Count; i++)
            {
                var s = symbols[i];
                float y = startY - i * rowHeight;
                var icon = UiFactory.CreateImage("Icon_" + s.displayName, content, new Vector2(-260, y), new Vector2(90, 90),
                                           s.spriteName, s.placeholderColor, SlotGameController.ShapeFor(i));
                icon.GetComponent<SpriteBinder>().Apply();
                string bonus = s.isBonusSymbol ? "  + FREE SPINS" : "";
                double odds = System.Math.Pow(model.Picker.Probability(i), model.ReelCount);
                UiFactory.CreateText("Row_" + s.displayName, content, new Vector2(80, y), new Vector2(560, 100),
                               $"{s.displayName}  x3  =  BET x {s.payoutMultiplier}{bonus}\n<size=22>chance 1 in {1.0 / odds:N0}</size>",
                               30, Color.white, TextAnchor.MiddleLeft);
            }
            footer.text = $"Win when ALL reels show the same symbol.\nTheoretical RTP (excl. free spins): {model.TheoreticalRtp() * 100:0.0}%";
        }
    }
}
