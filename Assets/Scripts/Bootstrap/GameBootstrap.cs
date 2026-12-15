using System.Collections.Generic;
using SlotGame.Assets;
using SlotGame.Audio;
using SlotGame.Reels;
using SlotGame.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SlotGame.Bootstrap
{
    /// <summary>
    /// Builds the complete game UI from code. Used in two ways:
    /// 1) Editor menu "Slot Game > 1. Build Scene and Prefabs" bakes it into Assets/Scenes/Main.unity.
    /// 2) Safety net at runtime: if a scene without the game is played, the game is built automatically.
    /// </summary>
    public static class GameBootstrap
    {
        public const float SymbolSize = 200f;
        public const int ReelCount = 3;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureGameExists()
        {
            if (Object.FindObjectOfType<SlotGameController>() == null) Build(null);
        }

        /// <param name="profile">Reel animation tuning asset (null = defaults).</param>
        public static SlotGameController Build(ReelAnimationProfile profile)
        {
            EnsureCamera();
            EnsureEventSystem();

            // Canvas scaled for 1920x1080 and any aspect (WebGL window can be resized).
            var canvasGo = new GameObject("SlotGameCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            Transform root = canvasGo.transform;

            // --- Background & machine body -----------------------------------------------------
            var bg = UiFactory.CreateImage("Background", root, Vector2.zero, Vector2.zero, SlotAssetNames.Background,
                                     new Color(0.12f, 0.06f, 0.25f), PlaceholderShape.RoundedRect, preserveAspect: false);
            UiFactory.Stretch(bg.rectTransform);

            UiFactory.CreateImage("MachineBody", root, new Vector2(0, 40), new Vector2(1180, 820), SlotAssetNames.MachineBody,
                            new Color(0.55f, 0.08f, 0.12f));
            UiFactory.CreateText("Title", root, new Vector2(0, 440), new Vector2(1200, 110), "LUCKY  SLOTS", 84,
                           new Color(1f, 0.85f, 0.25f), TextAnchor.MiddleCenter, true);

            // --- Reel window -------------------------------------------------------------------
            float windowHeight = SymbolSize * 1.6f;        // one full symbol + a peek above and below
            float reelSpacing = SymbolSize * 1.25f;
            UiFactory.CreateImage("ReelWindowFrame", root, new Vector2(0, 90), new Vector2(reelSpacing * ReelCount + 80, windowHeight + 70),
                            SlotAssetNames.ReelWindow, new Color(0.95f, 0.92f, 0.85f), PlaceholderShape.RoundedRect, preserveAspect: false);

            var reels = new List<Reel>();
            for (int i = 0; i < ReelCount; i++)
            {
                float x = (i - (ReelCount - 1) * 0.5f) * reelSpacing;
                var reelRt = UiFactory.CreateRect("Reel_" + (i + 1), root, new Vector2(x, 90), new Vector2(SymbolSize * 1.1f, windowHeight));
                var reelBg = reelRt.gameObject.AddComponent<Image>();
                reelBg.color = new Color(1f, 1f, 1f, 0.92f);
                reelRt.gameObject.AddComponent<RectMask2D>();
                var container = UiFactory.CreateRect("Symbols", reelRt, Vector2.zero, new Vector2(SymbolSize, SymbolSize));
                var reel = reelRt.gameObject.AddComponent<Reel>();
                reel.Configure(container, SymbolSize, profile);
                reels.Add(reel);
            }

            // Payline: thin glowing bar across the centre row.
            var payline = UiFactory.CreateImage("Payline", root, new Vector2(0, 90), new Vector2(reelSpacing * ReelCount + 40, 6), null,
                                          new Color(1f, 0.25f, 0.2f, 0.65f));
            payline.raycastTarget = false;

            // --- HUD ---------------------------------------------------------------------------
            var hudGo = new GameObject("HUD", typeof(RectTransform));
            hudGo.transform.SetParent(root, false);
            UiFactory.Stretch((RectTransform)hudGo.transform);
            var hud = hudGo.AddComponent<SlotHud>();
            Transform h = hudGo.transform;

            var balance = UiFactory.CreateText("Balance", h, new Vector2(-620, -340), new Vector2(360, 120), "", 40, Color.white, TextAnchor.MiddleCenter, true);
            var betDown = UiFactory.CreateButton("BetDown", h, new Vector2(-330, -340), new Vector2(120, 120), SlotAssetNames.BetDownButton, new Color(0.85f, 0.3f, 0.3f), "-", 60);
            var bet = UiFactory.CreateText("Bet", h, new Vector2(-190, -340), new Vector2(160, 120), "", 40, Color.white, TextAnchor.MiddleCenter, true);
            var betUp = UiFactory.CreateButton("BetUp", h, new Vector2(-50, -340), new Vector2(120, 120), SlotAssetNames.BetUpButton, new Color(0.3f, 0.75f, 0.35f), "+", 60);
            var spin = UiFactory.CreateButton("Spin", h, new Vector2(230, -330), new Vector2(260, 160), SlotAssetNames.SpinButton, new Color(0.98f, 0.65f, 0.1f), "SPIN", 54);
            var auto = UiFactory.CreateButton("Auto", h, new Vector2(480, -340), new Vector2(150, 110), null, new Color(0.2f, 0.45f, 0.85f), "AUTO\nOFF", 28, true);
            var info = UiFactory.CreateButton("Info", h, new Vector2(820, 470), new Vector2(110, 80), null, new Color(0.2f, 0.2f, 0.3f, 0.9f), "PAYS", 26, true);
            var mute = UiFactory.CreateButton("Mute", h, new Vector2(680, 470), new Vector2(140, 80), null, new Color(0.2f, 0.2f, 0.3f, 0.9f), "SOUND\nON", 22, true);
            var win = UiFactory.CreateText("Win", h, new Vector2(0, -150), new Vector2(900, 90), "", 64, new Color(1f, 0.9f, 0.3f), TextAnchor.MiddleCenter, true);
            var message = UiFactory.CreateText("Message", h, new Vector2(0, -220), new Vector2(1100, 60), "", 32, Color.white);
            var freeSpins = UiFactory.CreateText("FreeSpins", h, new Vector2(0, 330), new Vector2(700, 60), "", 38, new Color(0.5f, 1f, 0.6f), TextAnchor.MiddleCenter, true);

            hud.Wire(balance, bet, win, message, freeSpins, spin, betUp, betDown, auto,
                     auto.GetComponentInChildren<Text>(true), info, mute, mute.GetComponentInChildren<Text>(true));

            // --- Popup & paytable ----------------------------------------------------------------
            var popup = BuildPopup(root);
            var payTable = BuildPayTable(root);

            // --- Audio & controller --------------------------------------------------------------
            var gameGo = new GameObject("SlotGame", typeof(AudioSource));
            var sfx = gameGo.AddComponent<SfxPlayer>();
            var controller = gameGo.AddComponent<SlotGameController>();
            controller.Wire(reels, hud, popup, payTable, sfx);
            return controller;
        }

        public static MessagePopup BuildPopup(Transform root)
        {
            var overlay = UiFactory.CreateRect("Popup", root, Vector2.zero, Vector2.zero);
            UiFactory.Stretch(overlay);
            var dim = overlay.gameObject.AddComponent<Image>();
            dim.color = new Color(0, 0, 0, 0.6f);   // blocks clicks behind the popup

            var panel = UiFactory.CreateImage("Panel", overlay, Vector2.zero, new Vector2(760, 520), SlotAssetNames.Popup,
                                        new Color(0.25f, 0.12f, 0.45f), PlaceholderShape.RoundedRect, preserveAspect: false).rectTransform;
            var title = UiFactory.CreateText("Title", panel, new Vector2(0, 140), new Vector2(680, 110), "", 72, new Color(1f, 0.85f, 0.2f), TextAnchor.MiddleCenter, true);
            var body = UiFactory.CreateText("Body", panel, new Vector2(0, 20), new Vector2(680, 140), "", 44, Color.white);
            var primary = UiFactory.CreateButton("Primary", panel, new Vector2(0, -160), new Vector2(240, 100), SlotAssetNames.PopupButton, new Color(0.25f, 0.7f, 0.3f), "OK", 36, true);
            var secondary = UiFactory.CreateButton("Secondary", panel, new Vector2(150, -160), new Vector2(240, 100), SlotAssetNames.PopupButton, new Color(0.75f, 0.25f, 0.25f), "NO", 36, true);
            // When two buttons are shown, place them side by side.
            primary.GetComponent<RectTransform>().anchoredPosition = new Vector2(-150, -160);

            var popup = overlay.gameObject.AddComponent<MessagePopup>();
            popup.Wire(panel, title, body, primary, primary.GetComponentInChildren<Text>(true), secondary, secondary.GetComponentInChildren<Text>(true));
            overlay.gameObject.SetActive(false);
            return popup;
        }

        public static PayTablePanel BuildPayTable(Transform root)
        {
            var overlay = UiFactory.CreateRect("PayTable", root, Vector2.zero, Vector2.zero);
            UiFactory.Stretch(overlay);
            overlay.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0.7f);
            var panel = UiFactory.CreateImage("Panel", overlay, Vector2.zero, new Vector2(900, 760), null, new Color(0.15f, 0.08f, 0.3f, 0.97f)).rectTransform;
            UiFactory.CreateText("Heading", panel, new Vector2(0, 320), new Vector2(800, 80), "PAYTABLE", 56, new Color(1f, 0.85f, 0.25f), TextAnchor.MiddleCenter, true);
            var content = UiFactory.CreateRect("Rows", panel, new Vector2(0, 40), new Vector2(800, 460));
            var footer = UiFactory.CreateText("Footer", panel, new Vector2(0, -250), new Vector2(820, 100), "", 26, Color.white);
            var close = UiFactory.CreateButton("Close", panel, new Vector2(0, -330), new Vector2(200, 70), null, new Color(0.6f, 0.2f, 0.25f), "CLOSE", 30, true);
            var table = overlay.gameObject.AddComponent<PayTablePanel>();
            table.Wire(content, footer, close);
            overlay.gameObject.SetActive(false);
            return table;
        }

        private static void EnsureCamera()
        {
            if (Camera.main != null) return;
            var cam = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
            cam.tag = "MainCamera";
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.04f, 0.16f);
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindObjectOfType<EventSystem>() != null) return;
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }
    }
}
