using System.Collections.Generic;
using UnityEngine;

namespace PocketCompany.UI
{
    public static class UiButton
    {
        private const int MinFontSize = 8;
        private const float MinFontShare = 0.5f;

        private static readonly Dictionary<(GUIStyle Style, int Size, bool Wrap), GUIStyle> Fitted = new();

        public static bool Draw(Rect rect, string text, GUIStyle style)
        {
            return Draw(rect, new GUIContent(text), style);
        }

        public static bool Draw(Rect rect, GUIContent content, GUIStyle style)
        {
            var fitted = Fit(rect, content, style);

            if (!fitted.wordWrap || content == null || string.IsNullOrEmpty(content.text))
            {
                return GUI.Button(rect, content, fitted);
            }

            var clicked = GUI.Button(rect, GUIContent.none, fitted);

            if (Event.current.type == EventType.Repaint)
            {
                DrawLines(rect, content, fitted);
            }

            return clicked;
        }

        private const float LineSpacing = 1.45f;
        private const float IconShare = 1.6f;

        private static readonly Dictionary<GUIStyle, GUIStyle> LineStyles = new();

        private static void DrawLines(Rect rect, GUIContent content, GUIStyle style)
        {
            var area = new Rect(rect.x + style.padding.left, rect.y + style.padding.top, rect.width - style.padding.horizontal, rect.height - style.padding.vertical);

            if (content.image != null)
            {
                var icon = Mathf.Min(area.height, style.fontSize * IconShare);
                GUI.DrawTexture(new Rect(area.x, area.center.y - icon / 2f, icon, icon), content.image, ScaleMode.ScaleToFit);
                area.xMin += icon + style.fontSize * 0.4f;
            }

            var line = LineStyle(style);
            var lines = Wrap(content.text, line, area.width);
            var height = Mathf.Round(style.fontSize * LineSpacing);
            var y = Mathf.Round(area.center.y - lines.Count * height / 2f);

            foreach (var text in lines)
            {
                GUI.Label(new Rect(area.x, y, area.width, height), text, line);
                y += height;
            }
        }

        private static GUIStyle LineStyle(GUIStyle style)
        {
            if (!LineStyles.TryGetValue(style, out var line))
            {
                line = new GUIStyle
                {
                    font = style.font,
                    fontSize = style.fontSize,
                    fontStyle = style.fontStyle,
                    wordWrap = false,
                    alignment = TextAnchor.MiddleCenter,
                    richText = false,
                    clipping = TextClipping.Overflow
                };
                line.normal.textColor = style.normal.textColor;
                LineStyles[style] = line;
            }

            return line;
        }

        private static List<string> Wrap(string text, GUIStyle line, float width)
        {
            var lines = new List<string>();
            var current = string.Empty;

            foreach (var word in text.Split(' '))
            {
                if (word.Length == 0)
                {
                    continue;
                }

                var candidate = current.Length == 0 ? word : current + " " + word;

                if (current.Length > 0 && line.CalcSize(new GUIContent(candidate)).x > width)
                {
                    lines.Add(current);
                    current = word;
                }
                else
                {
                    current = candidate;
                }
            }

            if (current.Length > 0)
            {
                lines.Add(current);
            }

            return lines;
        }

        private static bool FitsSpaced(GUIContent content, GUIStyle style, Rect rect)
        {
            var width = rect.width - style.padding.horizontal;
            var height = rect.height - style.padding.vertical;

            if (content.image != null)
            {
                width -= Mathf.Min(height, style.fontSize * IconShare) + style.fontSize * 0.4f;
            }

            var line = LineStyle(style);
            var lines = Wrap(content.text, line, width);
            return lines.Count * Mathf.Round(style.fontSize * LineSpacing) <= height
                && lines.TrueForAll(text => line.CalcSize(new GUIContent(text)).x <= width);
        }

        public static bool Layout(string text, GUIStyle style, params GUILayoutOption[] options)
        {
            return Layout(new GUIContent(text), style, options);
        }

        public static bool Layout(GUIContent content, GUIStyle style, params GUILayoutOption[] options)
        {
            var rect = GUILayoutUtility.GetRect(content, style, options);
            return Draw(rect, content, style);
        }

        public static bool Flexible(string text, GUIStyle style, float height)
        {
            var rect = GUILayoutUtility.GetRect(0f, height, GUILayout.ExpandWidth(true), GUILayout.Height(height));
            return Draw(rect, new GUIContent(text), style);
        }

        public static GUIStyle Fit(Rect rect, GUIContent content, GUIStyle style)
        {
            if (style == GUIStyle.none || content == null || string.IsNullOrEmpty(content.text) || rect.width <= 0f)
            {
                return style;
            }

            if (style.CalcSize(content).x <= rect.width)
            {
                return style;
            }

            var baseSize = style.fontSize > 0 ? style.fontSize : MinFontSize * 2;
            var minSize = Mathf.Max(MinFontSize, Mathf.RoundToInt(baseSize * MinFontShare));

            for (var size = baseSize; size >= minSize; size--)
            {
                var single = Variant(style, size, false);

                if (single.CalcSize(content).x <= rect.width)
                {
                    return single;
                }

                var wrapped = Variant(style, size, true);

                if (FitsSpaced(content, wrapped, rect))
                {
                    return wrapped;
                }
            }

            return Variant(style, minSize, true);
        }

        private static GUIStyle Variant(GUIStyle style, int size, bool wrap)
        {
            var key = (style, size, wrap);

            if (!Fitted.TryGetValue(key, out var variant))
            {
                variant = new GUIStyle(style) { fontSize = size, wordWrap = wrap };
                Fitted[key] = variant;
            }

            return variant;
        }
    }
}
