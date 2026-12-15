using UnityEngine;

namespace SlotGame.Audio
{
    /// <summary>
    /// Tiny synthesiser for UI sounds. All clips are generated in code at start-up, so the game has
    /// audio feedback without shipping sound files (works in WebGL after the first user click).
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class SfxPlayer : MonoBehaviour
    {
        private const int SampleRate = 44100;
        private AudioSource _source;
        private AudioClip _click, _spinStart, _reelStop, _win, _bigWin, _lose;

        [Range(0f, 1f)] public float volume = 0.6f;
        public bool Muted { get; set; }

        private void Awake()
        {
            _source = GetComponent<AudioSource>();
            _source.playOnAwake = false;
            _click = Tone("click", new[] { 1200f }, 0.04f, 0.5f);
            _spinStart = Sweep("spin", 220f, 660f, 0.25f, 0.35f);
            _reelStop = Tone("reelStop", new[] { 180f }, 0.09f, 0.8f);
            _lose = Tone("lose", new[] { 330f, 262f }, 0.16f, 0.4f);
            _win = Tone("win", new[] { 523f, 659f, 784f, 1047f }, 0.11f, 0.5f);
            _bigWin = Tone("bigWin", new[] { 523f, 659f, 784f, 1047f, 784f, 1047f, 1319f }, 0.12f, 0.55f);
        }

        public void Click() => Play(_click);
        public void SpinStart() => Play(_spinStart);
        public void ReelStop() => Play(_reelStop);
        public void Lose() => Play(_lose);
        public void Win(bool big) => Play(big ? _bigWin : _win);

        private void Play(AudioClip clip)
        {
            if (Muted || clip == null) return;
            _source.PlayOneShot(clip, volume);
        }

        /// <summary>Sequence of short notes with a fast attack / exponential decay envelope.</summary>
        private static AudioClip Tone(string name, float[] notes, float noteLength, float gain)
        {
            int perNote = Mathf.CeilToInt(noteLength * SampleRate);
            var data = new float[perNote * notes.Length];
            for (int n = 0; n < notes.Length; n++)
            for (int i = 0; i < perNote; i++)
            {
                float t = (float)i / SampleRate;
                float env = Mathf.Min(1f, t * 400f) * Mathf.Exp(-t * 18f);
                // square-ish tone (sine + 3rd harmonic) for a retro arcade feel
                float s = Mathf.Sin(2 * Mathf.PI * notes[n] * t) + 0.3f * Mathf.Sin(2 * Mathf.PI * notes[n] * 3 * t);
                data[n * perNote + i] = s * env * gain * 0.6f;
            }
            var clip = AudioClip.Create(name, data.Length, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip Sweep(string name, float from, float to, float length, float gain)
        {
            int samples = Mathf.CeilToInt(length * SampleRate);
            var data = new float[samples];
            float phase = 0f;
            for (int i = 0; i < samples; i++)
            {
                float u = (float)i / samples;
                float f = Mathf.Lerp(from, to, u * u);
                phase += 2 * Mathf.PI * f / SampleRate;
                float env = Mathf.Sin(Mathf.PI * u);
                data[i] = Mathf.Sin(phase) * env * gain * 0.5f;
            }
            var clip = AudioClip.Create(name, samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
