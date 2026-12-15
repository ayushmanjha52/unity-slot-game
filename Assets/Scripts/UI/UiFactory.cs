using System;
using SlotGame.Assets;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.UI
{
    /// <summary>Small helpers to create uGUI elements from code (used by the scene builder).</summary>
    public static class UiFactory
    {
        private static Font _font;

        public static Font DefaultFont
        {
            get
            {
                if (_font != null) return _font;
                // Unity 2022.2+ ships "LegacyRuntime.ttf"; older versions use "Arial.ttf".
                try { _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch (Exception) { }
                if (_font == null) { try { _font = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch (Exception) { } }
                return _font;
            }
        }

        public static RectTransform CreateRect(string name, Transform parent, Vector2 anchoredPos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            return rt;
        }

        public static RectTransform Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            return rt;
        }

        public static Image CreateImage(string name, Transform parent, Vector2 pos, Vector2 size, string asset,
                                  Color placeholderColor, PlaceholderShape shape = PlaceholderShape.RoundedRect,
                                  bool preserveAspect = true)
        {
            var rt = CreateRect(name, parent, pos, size);
            var img = rt.gameObject.AddComponent<Image>();
            img.preserveAspect = preserveAspect;
            img.raycastTarget = false;
            if (!string.IsNullOrEmpty(asset))
                rt.gameObject.AddComponent<SpriteBinder>().Setup(asset, placeholderColor, shape);
            else
                img.color = placeholderColor;
            return img;
        }

        public static Text CreateText(string name, Transform parent, Vector2 pos, Vector2 size, string content,
                                int fontSize, Color color, TextAnchor anchor = TextAnchor.MiddleCenter, bool bold = false)
        {
            var rt = CreateRect(name, parent, pos, size);
            var text = rt.gameObject.AddComponent<Text>();
            text.font = DefaultFont;
            text.text = content;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = anchor;
            text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            var shadow = rt.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0, 0, 0, 0.6f);
            shadow.effectDistance = new Vector2(2, -2);
            return text;
        }

        /// <summary>Button with sprite art; the text label is shown only when the art file is missing.</summary>
        public static Button CreateButton(string name, Transform parent, Vector2 pos, Vector2 size, string asset,
                                    Color placeholderColor, string label, int fontSize = 34, bool alwaysShowLabel = false)
        {
            var rt = CreateRect(name, parent, pos, size);
            var img = rt.gameObject.AddComponent<Image>();
            img.preserveAspect = true;
            var button = rt.gameObject.AddComponent<Button>();
            button.targetGraphic = img;
            var colors = button.colors;
            colors.highlightedColor = new Color(1f, 1f, 0.85f);
            colors.pressedColor = new Color(0.75f, 0.75f, 0.75f);
            colors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.8f);
            button.colors = colors;
            rt.gameObject.AddComponent<ButtonPressFeedback>();

            var labelText = CreateText("Label", rt, Vector2.zero, size, label, fontSize, Color.white, TextAnchor.MiddleCenter, true);
            if (!string.IsNullOrEmpty(asset))
                rt.gameObject.AddComponent<SpriteBinder>().Setup(asset, placeholderColor, PlaceholderShape.RoundedRect,
                                                                 alwaysShowLabel ? null : labelText.gameObject);
            else
                img.color = placeholderColor;
            return button;
        }
    }
}
