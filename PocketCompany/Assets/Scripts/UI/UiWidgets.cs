using System;
using System.Collections.Generic;
using UnityEngine;

namespace PocketCompany.UI
{
    public static class UiWidgets
    {
        private const float ProgressInset = 4f;
        private const float ParagraphLineHeight = 1.3f;
        private const float SpacedLineHeight = 1.7f;
        private const float DragCancelUnits = 0.5f;

        private static readonly Dictionary<(GUIStyle Source, string Key), GUIStyle> Derived = new();

        public static GUIStyle Derive(GUIStyle source, string key, Action<GUIStyle> setup)
        {
            if (!Derived.TryGetValue((source, key), out var style))
            {
                style = new GUIStyle(source);
                setup(style);
                Derived[(source, key)] = style;
            }

            return style;
        }

        public static Rect Snap(Rect rect)
        {
            return new Rect(Mathf.Round(rect.x), Mathf.Round(rect.y), Mathf.Round(rect.width), Mathf.Round(rect.height));
        }

        public static void DrawParagraph(string text, GUIStyle labelStyle, float width)
        {
            var lineHeight = Mathf.Round(labelStyle.fontSize * ParagraphLineHeight);

            foreach (var line in WrapWords(text, labelStyle, width))
            {
                GUILayout.Label(line, labelStyle, GUILayout.Width(width), GUILayout.Height(lineHeight));
            }
        }

        private static List<string> WrapWords(string text, GUIStyle labelStyle, float width)
        {
            var lines = new List<string>();
            var current = string.Empty;

            foreach (var word in text.Split(' '))
            {
                var candidateLine = current.Length == 0 ? word : $"{current} {word}";

                if (current.Length > 0 && labelStyle.CalcSize(new GUIContent(candidateLine)).x > width)
                {
                    lines.Add(current);
                    current = word;
                }
                else
                {
                    current = candidateLine;
                }
            }

            if (current.Length > 0)
            {
                lines.Add(current);
            }

            return lines;
        }

        public static float SpacedHeight(string text, GUIStyle labelStyle, float width)
        {
            return WrapWords(text, labelStyle, width).Count * Mathf.Round(labelStyle.fontSize * SpacedLineHeight);
        }

        public static void DrawSpaced(Rect rect, string text, GUIStyle labelStyle)
        {
            var lineHeight = Mathf.Round(labelStyle.fontSize * SpacedLineHeight);
            var y = rect.y;

            foreach (var line in WrapWords(text, labelStyle, rect.width))
            {
                GUI.Label(new Rect(rect.x, y, rect.width, lineHeight), line, labelStyle);
                y += lineHeight;
            }
        }

        public static void DrawAvatar(float size, string avatarName)
        {
            var rect = GUILayoutUtility.GetRect(size, size, GUILayout.Width(size), GUILayout.Height(size));
            AvatarLibrary.Draw(rect, avatarName);
        }

        public static void DrawBreathingAvatar(float size, string avatarName, string seed)
        {
            var rect = GUILayoutUtility.GetRect(size, size, GUILayout.Width(size), GUILayout.Height(size));
            AvatarLibrary.DrawBreathing(rect, avatarName, seed);
        }

        public static void DrawProgress(UiStyle style, float ratio)
        {
            var height = style.FontSize;
            var rect = GUILayoutUtility.GetRect(0f, height, GUILayout.ExpandWidth(true), GUILayout.Height(height));
            GUI.Box(rect, GUIContent.none, style.ProgressBackground);

            var inner = new Rect(
                rect.x + ProgressInset,
                rect.y + ProgressInset,
                (rect.width - ProgressInset * 2f) * Mathf.Clamp01(ratio),
                rect.height - ProgressInset * 2f);

            if (inner.width > 0f)
            {
                GUI.Box(inner, GUIContent.none, style.ProgressFill);
            }
        }

        public static void DrawMeter(UiStyle style, float ratio, float height, Color fillColor, string caption)
        {
            var rect = GUILayoutUtility.GetRect(0f, height, GUILayout.ExpandWidth(true), GUILayout.Height(height));
            DrawMeter(style, rect, ratio, fillColor, caption);
        }

        public static int ActiveSlider { get; private set; }

        public static float DrawSlider(UiStyle style, float value, float height, Color fillColor, string caption)
        {
            var rect = GUILayoutUtility.GetRect(0f, height, GUILayout.ExpandWidth(true), GUILayout.Height(height));
            var id = GUIUtility.GetControlID(FocusType.Passive);
            var current = Event.current;

            switch (current.GetTypeForControl(id))
            {
                case EventType.MouseDown when current.button == 0 && rect.Contains(current.mousePosition):
                    GUIUtility.hotControl = id;
                    ActiveSlider = id;
                    value = SliderValue(rect, current.mousePosition.x);
                    current.Use();
                    break;
                case EventType.MouseDrag when GUIUtility.hotControl == id:
                    value = SliderValue(rect, current.mousePosition.x);
                    current.Use();
                    break;
                case EventType.MouseUp when GUIUtility.hotControl == id:
                    GUIUtility.hotControl = 0;
                    ActiveSlider = 0;
                    current.Use();
                    break;
            }

            DrawMeter(style, rect, value, fillColor, caption);
            return value;
        }

        private static float SliderValue(Rect rect, float mouseX)
        {
            return Mathf.Clamp01((mouseX - rect.x - ProgressInset) / Mathf.Max(1f, rect.width - ProgressInset * 2f));
        }

        public static void DrawMeter(UiStyle style, Rect rect, float ratio, Color fillColor, string caption)
        {
            GUI.Box(rect, GUIContent.none, style.ProgressBackground);

            var inner = new Rect(
                rect.x + ProgressInset,
                rect.y + ProgressInset,
                (rect.width - ProgressInset * 2f) * Mathf.Clamp01(ratio),
                rect.height - ProgressInset * 2f);

            if (inner.width > 0f)
            {
                var previousColor = GUI.color;
                GUI.color = fillColor;
                GUI.Box(Snap(inner), GUIContent.none, style.MeterFill);
                GUI.color = previousColor;
            }

            var shadowOffset = style.PixelScale / 2f;
            var shadowRect = new Rect(rect.x + shadowOffset, rect.y + shadowOffset, rect.width, rect.height);
            var content = new GUIContent(caption);
            GUI.Label(shadowRect, content, UiButton.Fit(rect, content, style.MeterShadow));
            GUI.Label(rect, content, UiButton.Fit(rect, content, style.MeterLabel));
        }

        public static void DragScroll(Rect area, ref Vector2 scroll, ref float dragDistance, UiStyle style)
        {
            var current = Event.current;

            if (current.type == EventType.MouseDown && area.Contains(current.mousePosition))
            {
                dragDistance = 0f;
                return;
            }

            if (current.type != EventType.MouseDrag || !area.Contains(current.mousePosition))
            {
                return;
            }

            if (ActiveSlider != 0 && GUIUtility.hotControl == ActiveSlider)
            {
                return;
            }

            dragDistance += Mathf.Abs(current.delta.y);
            scroll.y = Mathf.Max(0f, scroll.y - current.delta.y);

            if (dragDistance > style.FontSize * DragCancelUnits)
            {
                GUIUtility.hotControl = 0;
            }

            current.Use();
        }

        public static void DrawTextureFit(Rect area, Texture2D texture, bool crisp)
        {
            if (texture == null)
            {
                return;
            }

            var scale = Mathf.Min(area.width / texture.width, area.height / texture.height);

            if (crisp && scale >= 1f)
            {
                scale = Mathf.Floor(scale);
            }

            var width = texture.width * scale;
            var height = texture.height * scale;
            GUI.DrawTexture(Snap(new Rect(area.center.x - width / 2f, area.center.y - height / 2f, width, height)), texture, ScaleMode.StretchToFill);
        }

        public static bool IsHeld(Rect rect)
        {
            return Input.GetMouseButton(0) && rect.Contains(Event.current.mousePosition);
        }
    }
}
