# Lucky Slots: Unity Slot Machine

A 3-reel slot machine built in Unity (uGUI). You win when every reel lands on the same symbol. The game uses the provided art pack (`Slot Machine.zip`).

**Play the WebGL build:** open `Build/WebGL/index.html` through a local web server (see below).

---

## Game overview

| Element | Details |
|---|---|
| Reels | 3 reels with one payline (the centre row). Neighbouring symbols peek above and below. |
| Win rule | All 3 reels show the same symbol. You are paid **bet × multiplier**. |
| Symbols | 4 symbols. Each has a weight (how common it is) and a payout multiplier. |
| Bet | 1, 2, 5, 10, 25, 50 or 100 credits. Use **–** and **+** to change it. You start with 1,000 demo credits. |
| Controls | **SPIN** button or **Space** key. **AUTO** spins automatically, **PAYS** shows the paytable, **SOUND** mutes. |

### Paytable (default)

| Symbol | Weight | 3 of a kind pays |
|---|---|---|
| Symbol 1 (Cherry) | 40 | bet × 5 |
| Symbol 2 (Bell) | 30 | bet × 10 |
| Symbol 3 (Bar) | 20 | bet × 25 |
| Symbol 4 (Seven) | 10 | bet × 100 **+ 5 free spins** |

The in-game paytable also shows each combination's odds and the theoretical RTP. All values can be tuned in the Inspector on the `SlotGame` object.

## How to run the WebGL build

Browsers block WebGL builds opened straight from disk (`file://`), so serve the folder over HTTP:

```bash
cd Build/WebGL
python -m http.server 8000
# then open http://localhost:8000
```

The build is **uncompressed**, so it also runs on GitHub Pages, itch.io or any static host without extra server setup.

## How to open the project / rebuild

1. Open the folder in **Unity 2022.3 LTS**. The WebGL Build Support module must be installed.
2. Copy the PNGs from `Slot Machine.zip` into `Assets/Resources/SlotAssets/`. They are imported as sprites automatically.
3. Run **Slot Game → 1. Build Scene and Prefabs**. This creates `Assets/Scenes/Main.unity`, the prefabs and the animation profile.
4. Press **Play**, or run **Slot Game → 2. Build WebGL**, which writes the build to `/Build/WebGL`.

You can also build from the command line:
`Unity -batchmode -quit -projectPath . -executeMethod SlotGame.EditorTools.SlotGameEditorTools.BuildWebGL`

## Bonus features

- **Free spins:** three Sevens pay bet × 100 and also award 5 free spins. Each free spin costs nothing.
- **Auto-spin:** plays continuously and closes win popups by itself.
- **Wind-up and bounce reel feel:** each reel pulls back slightly like a lever, spins at full speed, eases out, overshoots and settles with a damped bounce. The reels stop one after another, left to right.
- **Speed-based motion blur:** symbols stretch and fade slightly at high speed.
- **Win presentation:** the winning symbols pulse, the balance counts up, a pop-in "YOU WIN / BIG WIN" popup appears, and two-of-a-kind spins show a "so close" message.
- **Out-of-credits flow:** if you run out, a Yes/No popup offers to top up demo credits.
- **Synthesised sound effects:** all sounds are generated in code (no audio files) and can be muted.
- **Placeholder art:** if an art file is missing, a vector-style shape is drawn instead, so the project always runs.

## Thought process and approach

1. **Separate the rules from the presentation.** `Scripts/Core` contains plain C# with no MonoBehaviours: `SlotMachineModel`, `PayTable`, `WeightedSymbolPicker`, `SpinResult` and `IRandomSource`. The rules are therefore easy to read, test and change without touching the UI.
2. **Fair RNG, decided before the animation.** Like a real machine, the outcome is rolled first (`SlotMachineModel.Spin`) and the reels only *reveal* it. `SecureRandomSource` uses a cryptographic RNG with **rejection sampling**, so every value is exactly equally likely; a plain `% n` would slightly bias the reels. On platforms without crypto support it falls back to a well-seeded `System.Random`. Symbol frequency is controlled by weights, which act as a virtual reel strip.
3. **Reels as an endless recycled strip.** Each reel keeps a small pool of `Image`s. Position is a single float, `scroll`, measured in symbol heights, and an image in slot *n* is drawn at `(n − scroll) × height`. Images that leave the masked window wrap to the top with a new random symbol. The slot where the reel will stop is pre-assigned the RNG result, so the reel always lands exactly on it, with no snapping or tweening to a different symbol.
4. **Data-driven game feel.** All motion parameters live in a `ReelAnimationProfile` ScriptableObject, so the feel can be tuned without code changes.
5. **Reproducible scene.** The UI is created by `GameBootstrap` and baked into the scene and prefabs by an editor menu. This keeps the layout reviewable in code and avoids merge-unfriendly hand edits to the scene. As a safety net, the game also builds itself if an empty scene is played.

## Project structure

```
Assets/
  Scripts/
    Core/       model, RNG, paytable, spin result (pure C#)
    Game/       SlotGameController: spin sequence, auto-spin, popups
    Reels/      Reel (animation) and ReelAnimationProfile
    UI/         HUD, popup, paytable panel, UI factory, button feedback
    Audio/      SfxPlayer (procedural sounds)
    Assets/     sprite loading and asset-name mapping
    Bootstrap/  scene builder
  Editor/       menu tools (scene/prefab builder, WebGL build, sprite importer)
  Prefabs/  Animations/  UI/  Sounds/  Scenes/
  Resources/SlotAssets/   art pack goes here
Build/WebGL/    playable build
```

Author: Ayushman Jha (github.com/ayushmanjha52)
