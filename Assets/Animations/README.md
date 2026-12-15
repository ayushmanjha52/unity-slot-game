`ReelAnimationProfile.asset` (created by **Slot Game → 1. Build Scene and Prefabs**) holds every tunable of the
reel motion: spin duration, left-to-right stagger, wind-up, ease-out deceleration, overshoot/bounce and the
speed-based "motion blur" stretch. Reel motion is procedural (see `Scripts/Reels/Reel.cs`) so it always lands
exactly on the RNG result.
