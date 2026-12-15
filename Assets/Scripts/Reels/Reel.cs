using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.Reels
{
    /// <summary>
    /// One vertical reel. It owns a small pool of symbol Images that are recycled as they scroll
    /// out of the masked window (an "infinite strip"), so we never instantiate during a spin.
    ///
    /// Position model: <see cref="_scroll"/> is measured in symbol heights. A pooled image assigned to
    /// slot number n is drawn at y = (n - scroll) * symbolHeight, so slot n is exactly centred
    /// (on the payline) when scroll == n. Spinning = animating scroll from an integer to a larger integer.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class Reel : MonoBehaviour
    {
        [SerializeField] private RectTransform symbolContainer;
        [SerializeField] private float symbolHeight = 180f;
        [Tooltip("Images in the pool. Must cover the visible window plus one buffer above and below.")]
        [SerializeField] private int poolSize = 5;
        [SerializeField] private ReelAnimationProfile profile;

        private readonly List<Image> _images = new List<Image>();
        private readonly List<int> _slotOfImage = new List<int>();
        private readonly List<int> _symbolOfImage = new List<int>();

        private Func<int, Sprite> _spriteForSymbol;
        private Func<int> _randomSymbol;
        private float _scroll;
        private int _targetSlot = int.MinValue;
        private int _targetSymbol;

        public bool IsSpinning { get; private set; }
        public int CurrentSymbol { get; private set; }

        /// <summary>Raised the moment this reel lands (used for the "clunk" sound and highlights).</summary>
        public event Action<Reel> Stopped;

        public void Configure(RectTransform container, float height, ReelAnimationProfile animationProfile)
        {
            symbolContainer = container;
            symbolHeight = height;
            profile = animationProfile;
        }

        /// <summary>Must be called once before spinning: injects how to draw and randomise symbols.</summary>
        public void Initialise(Func<int, Sprite> spriteForSymbol, Func<int> randomSymbol, int startSymbol)
        {
            _spriteForSymbol = spriteForSymbol;
            _randomSymbol = randomSymbol;
            if (profile == null) profile = ReelAnimationProfile.CreateDefault();

            BuildPoolIfNeeded();

            int half = poolSize / 2;
            _scroll = 0f;
            for (int i = 0; i < _images.Count; i++)
            {
                int slot = i - half;
                int symbol = slot == 0 ? startSymbol : _randomSymbol();
                Assign(i, slot, symbol);
            }
            CurrentSymbol = startSymbol;
            Layout(0f);
        }

        private void BuildPoolIfNeeded()
        {
            if (_images.Count > 0) return;

            // Re-use images created by the editor tool (prefab) if present, else create them.
            foreach (Transform child in symbolContainer)
            {
                var img = child.GetComponent<Image>();
                if (img != null) _images.Add(img);
            }
            while (_images.Count < poolSize)
            {
                var go = new GameObject("Symbol_" + _images.Count, typeof(RectTransform), typeof(Image));
                go.transform.SetParent(symbolContainer, false);
                _images.Add(go.GetComponent<Image>());
            }
            foreach (var img in _images)
            {
                img.preserveAspect = true;
                img.raycastTarget = false;
                var rt = img.rectTransform;
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(symbolHeight * 0.9f, symbolHeight * 0.9f);
                _slotOfImage.Add(0);
                _symbolOfImage.Add(0);
            }
        }

        private void Assign(int imageIndex, int slot, int symbol)
        {
            _slotOfImage[imageIndex] = slot;
            _symbolOfImage[imageIndex] = symbol;
            _images[imageIndex].sprite = _spriteForSymbol(symbol);
        }

        /// <summary>Positions every pooled image for the current scroll value and recycles the ones that left the window.</summary>
        private void Layout(float speedNormalized)
        {
            int half = poolSize / 2;
            float stretch = Mathf.Lerp(1f, profile.maxStretch, speedNormalized);
            float alpha = Mathf.Lerp(1f, profile.minAlphaAtSpeed, speedNormalized);

            for (int i = 0; i < _images.Count; i++)
            {
                // Recycle: an image that scrolled below the bottom buffer jumps to the top of the strip.
                while (_slotOfImage[i] - _scroll < -half - 0.5f)
                {
                    int newSlot = _slotOfImage[i] + poolSize;
                    int symbol = newSlot == _targetSlot ? _targetSymbol : _randomSymbol();
                    Assign(i, newSlot, symbol);
                }

                // Higher slot numbers sit above the payline; as scroll grows the whole strip moves down.
                float y = (_slotOfImage[i] - _scroll) * symbolHeight;
                var rt = _images[i].rectTransform;
                rt.anchoredPosition = new Vector2(0f, y);
                rt.localScale = new Vector3(1f, stretch, 1f);
                var c = _images[i].color; c.a = alpha; _images[i].color = c;
            }
        }

        /// <summary>
        /// Spins and lands exactly on <paramref name="targetSymbol"/>.
        /// Phases: wind-up (small pull back) -> fast spin decelerating with ease-out -> overshoot + damped bounce.
        /// </summary>
        public IEnumerator SpinTo(int targetSymbol, int reelIndex)
        {
            IsSpinning = true;
            float duration = profile.baseDuration + profile.staggerPerReel * reelIndex;
            int distance = profile.baseSymbolsTravelled + profile.extraSymbolsPerReel * reelIndex;

            float start = Mathf.Round(_scroll);
            _targetSlot = (int)start + distance;
            _targetSymbol = targetSymbol;
            float topSpeed = distance / duration * 2.2f; // used only to normalise the blur effect

            // 1) Wind-up: pull the strip back a little (ease in-out).
            for (float t = 0; t < profile.windUpTime; t += Time.deltaTime)
            {
                float k = Mathf.SmoothStep(0f, 1f, t / profile.windUpTime);
                _scroll = start - profile.windUpDistance * k;
                Layout(0f);
                yield return null;
            }
            float from = start - profile.windUpDistance;

            // 2) Main spin: ease-out cubic gives an instant burst of speed that slowly bleeds off.
            float previous = from;
            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                float u = t / duration;
                float eased = 1f - Mathf.Pow(1f - u, 3f);
                _scroll = Mathf.LerpUnclamped(from, _targetSlot + profile.bounceDistance, eased);
                float speed = Time.deltaTime > 0 ? (_scroll - previous) / Time.deltaTime : 0f;
                previous = _scroll;
                Layout(Mathf.Clamp01(speed / topSpeed));
                yield return null;
            }

            // 3) Bounce: we overshot by bounceDistance; settle back with a damped spring.
            for (float t = 0; t < profile.bounceTime; t += Time.deltaTime)
            {
                float u = t / profile.bounceTime;
                float damped = Mathf.Cos(u * Mathf.PI * 1.5f) * (1f - u);
                _scroll = _targetSlot + profile.bounceDistance * damped;
                Layout(0f);
                yield return null;
            }

            _scroll = _targetSlot;
            Layout(0f);
            CurrentSymbol = targetSymbol;
            IsSpinning = false;
            Stopped?.Invoke(this);
        }

        /// <summary>Pulses the payline symbol (used to celebrate a win).</summary>
        public IEnumerator Celebrate(float duration)
        {
            Image center = null;
            for (int i = 0; i < _images.Count; i++)
                if (_slotOfImage[i] == Mathf.RoundToInt(_scroll)) center = _images[i];
            if (center == null) yield break;

            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                float s = 1f + 0.15f * Mathf.Abs(Mathf.Sin(t * Mathf.PI * 3f));
                center.rectTransform.localScale = new Vector3(s, s, 1f);
                yield return null;
            }
            center.rectTransform.localScale = Vector3.one;
        }
    }
}
