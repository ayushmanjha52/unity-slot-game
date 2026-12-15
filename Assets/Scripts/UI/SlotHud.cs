using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.UI
{
    /// <summary>Heads-up display: balance, bet, last win, status message and the control buttons.</summary>
    public class SlotHud : MonoBehaviour
    {
        [SerializeField] private Text balanceText;
        [SerializeField] private Text betText;
        [SerializeField] private Text winText;
        [SerializeField] private Text messageText;
        [SerializeField] private Text freeSpinsText;
        [SerializeField] private Button spinButton;
        [SerializeField] private Button betUpButton;
        [SerializeField] private Button betDownButton;
        [SerializeField] private Button autoButton;
        [SerializeField] private Text autoLabel;
        [SerializeField] private Button infoButton;
        [SerializeField] private Button muteButton;
        [SerializeField] private Text muteLabel;

        private int _shownBalance;
        private Coroutine _countUp;

        public Button SpinButton => spinButton;
        public Button BetUpButton => betUpButton;
        public Button BetDownButton => betDownButton;
        public Button AutoButton => autoButton;
        public Button InfoButton => infoButton;
        public Button MuteButton => muteButton;

        public void Wire(Text balance, Text bet, Text win, Text message, Text freeSpins, Button spin, Button betUp,
                         Button betDown, Button auto, Text autoText, Button info, Button mute, Text muteText)
        {
            balanceText = balance; betText = bet; winText = win; messageText = message; freeSpinsText = freeSpins;
            spinButton = spin; betUpButton = betUp; betDownButton = betDown; autoButton = auto; autoLabel = autoText;
            infoButton = info; muteButton = mute; muteLabel = muteText;
        }

        public void SetBalanceImmediate(int value)
        {
            if (_countUp != null) StopCoroutine(_countUp);
            _shownBalance = value;
            balanceText.text = $"CREDITS\n{value:N0}";
        }

        /// <summary>Rolls the balance number up to the new value (classic slot "counting" feel).</summary>
        public void AnimateBalanceTo(int value, float duration)
        {
            if (_countUp != null) StopCoroutine(_countUp);
            _countUp = StartCoroutine(CountUp(_shownBalance, value, duration));
        }

        private IEnumerator CountUp(int from, int to, float duration)
        {
            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                _shownBalance = Mathf.RoundToInt(Mathf.Lerp(from, to, t / duration));
                balanceText.text = $"CREDITS\n{_shownBalance:N0}";
                yield return null;
            }
            SetBalanceImmediate(to);
        }

        public void SetBet(int bet) => betText.text = $"BET\n{bet}";
        public void SetWin(int win) => winText.text = win > 0 ? $"WIN  {win:N0}" : "";
        public void SetMessage(string msg) => messageText.text = msg;
        public void SetFreeSpins(int count) => freeSpinsText.text = count > 0 ? $"FREE SPINS: {count}" : "";
        public void SetAuto(bool on) => autoLabel.text = on ? "AUTO\nON" : "AUTO\nOFF";
        public void SetMuted(bool muted) => muteLabel.text = muted ? "SOUND\nOFF" : "SOUND\nON";

        public void SetSpinning(bool spinning, bool canSpin)
        {
            // SPIN stays clickable when broke so the player gets the "top up credits?" popup.
            spinButton.interactable = !spinning;
            betUpButton.interactable = !spinning;
            betDownButton.interactable = !spinning;
        }
    }
}
