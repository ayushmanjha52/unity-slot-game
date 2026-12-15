using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.UI
{
    /// <summary>Modal popup (win celebration / out-of-credits question) with a pop-in animation.</summary>
    public class MessagePopup : MonoBehaviour
    {
        [SerializeField] private RectTransform panel;
        [SerializeField] private Text titleText;
        [SerializeField] private Text bodyText;
        [SerializeField] private Button primaryButton;
        [SerializeField] private Text primaryLabel;
        [SerializeField] private Button secondaryButton;
        [SerializeField] private Text secondaryLabel;

        private Action _onPrimary, _onSecondary;
        private Coroutine _autoClose;

        public bool IsOpen => gameObject.activeSelf;

        public void Wire(RectTransform panelRect, Text title, Text body, Button primary, Text primaryText,
                         Button secondary, Text secondaryText)
        {
            panel = panelRect; titleText = title; bodyText = body;
            primaryButton = primary; primaryLabel = primaryText; secondaryButton = secondary; secondaryLabel = secondaryText;
        }

        private void Awake()
        {
            primaryButton.onClick.AddListener(() => Close(_onPrimary));
            secondaryButton.onClick.AddListener(() => Close(_onSecondary));
        }

        public void Show(string title, string body, string primary, Action onPrimary,
                         string secondary = null, Action onSecondary = null, float autoCloseSeconds = 0f)
        {
            titleText.text = title;
            bodyText.text = body;
            primaryLabel.text = primary;
            _onPrimary = onPrimary;
            _onSecondary = onSecondary;
            bool twoButtons = !string.IsNullOrEmpty(secondary);
            secondaryButton.gameObject.SetActive(twoButtons);
            var primaryRect = (RectTransform)primaryButton.transform;
            primaryRect.anchoredPosition = new Vector2(twoButtons ? -150f : 0f, primaryRect.anchoredPosition.y);
            if (secondaryLabel != null) secondaryLabel.text = secondary ?? "";

            gameObject.SetActive(true);
            StopAllCoroutines();
            StartCoroutine(PopIn());
            if (autoCloseSeconds > 0f) _autoClose = StartCoroutine(AutoClose(autoCloseSeconds));
        }

        private IEnumerator PopIn()
        {
            const float duration = 0.35f;
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                float u = t / duration;
                // ease-out-back: overshoots slightly, then settles
                const float c1 = 1.70158f, c3 = c1 + 1f;
                float s = 1f + c3 * Mathf.Pow(u - 1f, 3f) + c1 * Mathf.Pow(u - 1f, 2f);
                panel.localScale = Vector3.one * s;
                yield return null;
            }
            panel.localScale = Vector3.one;
        }

        private IEnumerator AutoClose(float seconds)
        {
            yield return new WaitForSecondsRealtime(seconds);
            Close(_onPrimary);
        }

        private void Close(Action then)
        {
            if (_autoClose != null) StopCoroutine(_autoClose);
            gameObject.SetActive(false);
            then?.Invoke();
        }
    }
}
