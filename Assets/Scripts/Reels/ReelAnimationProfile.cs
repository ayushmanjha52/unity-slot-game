using UnityEngine;

namespace SlotGame.Reels
{
    /// <summary>
    /// Tunable "game feel" of the reel spin, stored as an asset (Assets/Animations/ReelAnimationProfile.asset)
    /// so designers can tweak it without touching code.
    /// </summary>
    [CreateAssetMenu(menuName = "Slot Game/Reel Animation Profile", fileName = "ReelAnimationProfile")]
    public class ReelAnimationProfile : ScriptableObject
    {
        [Header("Timing")]
        [Tooltip("Spin time of the first reel in seconds.")]
        public float baseDuration = 1.6f;
        [Tooltip("Extra time added for every following reel, so reels stop one after another (left to right).")]
        public float staggerPerReel = 0.45f;

        [Header("Distance")]
        [Tooltip("How many symbols the first reel travels before stopping.")]
        public int baseSymbolsTravelled = 18;
        [Tooltip("Extra symbols for every following reel (keeps a similar top speed).")]
        public int extraSymbolsPerReel = 6;

        [Header("Wind-up & bounce")]
        [Tooltip("How far (in symbols) the reel pulls back before spinning, like a lever being pulled.")]
        public float windUpDistance = 0.25f;
        public float windUpTime = 0.12f;
        [Tooltip("Overshoot (in symbols) when the reel lands; it then settles back with a damped bounce.")]
        public float bounceDistance = 0.22f;
        public float bounceTime = 0.35f;

        [Header("Motion blur feel")]
        [Tooltip("Symbols stretch vertically by this factor at full speed.")]
        public float maxStretch = 1.18f;
        [Range(0f, 1f)] public float minAlphaAtSpeed = 0.75f;

        public static ReelAnimationProfile CreateDefault()
        {
            var profile = CreateInstance<ReelAnimationProfile>();
            profile.name = "ReelAnimationProfile (default)";
            return profile;
        }
    }
}
