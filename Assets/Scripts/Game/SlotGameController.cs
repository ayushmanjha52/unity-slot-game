using System.Collections;
using System.Collections.Generic;
using SlotGame.Assets;
using SlotGame.Audio;
using SlotGame.Core;
using SlotGame.Reels;
using SlotGame.UI;
using UnityEngine;

namespace SlotGame
{
    /// <summary>
    /// Glue between the pure game model (<see cref="SlotMachineModel"/>) and the presentation
    /// (reels, HUD, popups, sounds). Owns the spin sequence and the optional auto-spin loop.
    /// </summary>
    public class SlotGameController : MonoBehaviour
    {
        [Header("Rules")]
        [SerializeField] private int startingBalance = 1000;
        [SerializeField] private int refillAmount = 500;
        [SerializeField] private int freeSpinsForBonus = 5;
        [Tooltip("Payout multiplier at or above which the win is celebrated as a BIG WIN.")]
        [SerializeField] private int bigWinMultiplier = 20;

        [Header("Symbols (weights decide how common each symbol is)")]
        [SerializeField] private List<SymbolDefinition> symbols = DefaultSymbols();

        [Header("Scene references")]
        [SerializeField] private List<Reel> reels = new List<Reel>();
        [SerializeField] private SlotHud hud;
        [SerializeField] private MessagePopup popup;
        [SerializeField] private PayTablePanel payTable;
        [SerializeField] private SfxPlayer sfx;

        private SlotMachineModel _model;
        private bool _spinning;
        private bool _autoSpin;

        public static List<SymbolDefinition> DefaultSymbols() => new List<SymbolDefinition>
        {
            new SymbolDefinition("Cherry", SlotAssetNames.Symbols[0], weight: 40, payoutMultiplier: 5,  new Color(0.90f, 0.20f, 0.25f)),
            new SymbolDefinition("Bell",   SlotAssetNames.Symbols[1], weight: 30, payoutMultiplier: 10, new Color(0.98f, 0.78f, 0.15f)),
            new SymbolDefinition("Bar",    SlotAssetNames.Symbols[2], weight: 20, payoutMultiplier: 25, new Color(0.25f, 0.70f, 0.95f)),
            new SymbolDefinition("Seven",  SlotAssetNames.Symbols[3], weight: 10, payoutMultiplier: 100, new Color(0.55f, 0.30f, 0.95f), isBonusSymbol: true),
        };

        /// <summary>Placeholder shape per symbol index, so missing art is still easy to tell apart.</summary>
        public static PlaceholderShape ShapeFor(int index)
        {
            var shapes = new[] { PlaceholderShape.Heart, PlaceholderShape.Triangle, PlaceholderShape.Diamond, PlaceholderShape.Star };
            return shapes[index % shapes.Length];
        }

        public void Wire(List<Reel> reelList, SlotHud slotHud, MessagePopup messagePopup, PayTablePanel table, SfxPlayer player)
        {
            reels = reelList; hud = slotHud; popup = messagePopup; payTable = table; sfx = player;
        }

        private void Start()
        {
            _model = new SlotMachineModel(symbols, new SecureRandomSource(), reels.Count, startingBalance, freeSpinsForBonus);
            _model.StateChanged += RefreshStaticHud;

            for (int i = 0; i < reels.Count; i++)
            {
                reels[i].Initialise(SpriteForSymbol, _model.Picker.PickIndex, _model.Picker.PickIndex());
                reels[i].Stopped += _ => sfx.ReelStop();
            }

            hud.SpinButton.onClick.AddListener(OnSpinPressed);
            hud.BetUpButton.onClick.AddListener(() => { sfx.Click(); _model.IncreaseBet(); });
            hud.BetDownButton.onClick.AddListener(() => { sfx.Click(); _model.DecreaseBet(); });
            hud.AutoButton.onClick.AddListener(ToggleAuto);
            hud.InfoButton.onClick.AddListener(() => { sfx.Click(); payTable.Populate(_model); payTable.gameObject.SetActive(true); });
            hud.MuteButton.onClick.AddListener(() => { sfx.Muted = !sfx.Muted; hud.SetMuted(sfx.Muted); });

            hud.SetBalanceImmediate(_model.Balance);
            hud.SetWin(0);
            hud.SetAuto(false);
            hud.SetMuted(false);
            hud.SetMessage("Press SPIN (or Space) - match all 3 symbols to win!");
            RefreshStaticHud();
        }

        private Sprite SpriteForSymbol(int index)
        {
            var s = symbols[index];
            return AssetLibrary.Get(s.spriteName, s.placeholderColor, ShapeFor(index));
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space)) OnSpinPressed();
        }

        private void RefreshStaticHud()
        {
            hud.SetBet(_model.Bet);
            hud.SetFreeSpins(_model.FreeSpins);
            hud.SetSpinning(_spinning, _model.CanSpin);
        }

        private void ToggleAuto()
        {
            sfx.Click();
            _autoSpin = !_autoSpin;
            hud.SetAuto(_autoSpin);
            if (_autoSpin && !_spinning) OnSpinPressed();
        }

        private void OnSpinPressed()
        {
            if (_spinning || popup.IsOpen || payTable.gameObject.activeSelf) return;

            if (!_model.CanSpin)
            {
                _autoSpin = false;
                hud.SetAuto(false);
                popup.Show("OUT OF CREDITS", $"Top up {refillAmount} demo credits?", "YES",
                           () => { _model.Refill(refillAmount); hud.AnimateBalanceTo(_model.Balance, 0.6f); },
                           "NO", null);
                return;
            }
            StartCoroutine(SpinSequence());
        }

        /// <summary>The full spin: resolve outcome -> animate reels -> reveal result -> pay out.</summary>
        private IEnumerator SpinSequence()
        {
            _spinning = true;
            SpinResult result = _model.Spin();          // outcome is decided here, fairly, before any animation
            hud.SetSpinning(true, _model.CanSpin);
            hud.SetWin(0);
            hud.SetBalanceImmediate(_model.Balance - result.Payout);   // show the bet being taken now, the win later
            hud.SetMessage(result.WasFreeSpin ? "Free spin!" : "Good luck...");
            sfx.SpinStart();

            var running = new List<Coroutine>();
            for (int i = 0; i < reels.Count; i++)
                running.Add(StartCoroutine(reels[i].SpinTo(result.SymbolIndices[i], i)));
            foreach (var c in running) yield return c;

            yield return ShowResult(result);

            _spinning = false;
            RefreshStaticHud();

            if (_autoSpin)
            {
                yield return new WaitForSeconds(0.4f);
                while (popup.IsOpen) yield return null;
                if (_autoSpin) OnSpinPressed();
            }
        }

        private IEnumerator ShowResult(SpinResult result)
        {
            if (!result.IsWin)
            {
                sfx.Lose();
                hud.SetMessage(NearMissMessage(result.SymbolIndices));
                yield break;
            }

            var symbol = symbols[result.WinningSymbolIndex];
            bool big = symbol.payoutMultiplier >= bigWinMultiplier;
            sfx.Win(big);
            hud.SetWin(result.Payout);
            hud.AnimateBalanceTo(_model.Balance, big ? 1.5f : 0.8f);
            hud.SetMessage($"3 x {symbol.displayName}!  Bet {result.Bet} x {symbol.payoutMultiplier}");

            var celebrations = new List<Coroutine>();
            foreach (var reel in reels) celebrations.Add(StartCoroutine(reel.Celebrate(1.2f)));
            foreach (var c in celebrations) yield return c;

            string extra = result.FreeSpinsAwarded > 0 ? $"\n+{result.FreeSpinsAwarded} FREE SPINS!" : "";
            popup.Show(big ? "BIG WIN!" : "YOU WIN!", $"{result.Payout:N0} credits{extra}", "COLLECT", null,
                       autoCloseSeconds: _autoSpin ? 1.8f : 0f);
        }

        /// <summary>Two matching symbols out of three = "so close" feedback (no payout, by design of the brief).</summary>
        private string NearMissMessage(int[] reelsShown)
        {
            if (reelsShown.Length >= 3 &&
                (reelsShown[0] == reelsShown[1] || reelsShown[1] == reelsShown[2] || reelsShown[0] == reelsShown[2]))
                return "So close! Two of a kind - spin again";
            return "No match this time";
        }
    }
}
