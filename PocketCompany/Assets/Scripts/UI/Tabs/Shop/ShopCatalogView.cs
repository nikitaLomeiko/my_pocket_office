using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PocketCompany.UI.Tabs
{
    public sealed class ShopCatalogView
    {
        private const int CardImageBase = 64;
        private const float TileUnits = 9f;
        private const float GridShare = 0.58f;
        private const float PreviewShare = 0.4f;
        private const float SwatchUnits = 2.4f;
        private const float SwatchGapUnits = 0.35f;

        private const float CelebrationSeconds = 1.6f;
        private const float PopSeconds = 0.45f;
        private const int SparkCount = 14;

        private static readonly Color BonusColor = new(0.36f, 0.88f, 0.54f, 1f);
        private static readonly Color SpentColor = new(1f, 0.42f, 0.42f, 1f);
        private static readonly Color[] SparkColors =
        {
            new(0.95f, 0.78f, 0.29f, 1f),
            new(0.36f, 0.88f, 0.54f, 1f),
            new(1f, 1f, 1f, 1f)
        };

        private Vector2 _gridScroll;
        private Vector2 _detailsScroll;
        private float _gridDrag;
        private float _detailsDrag;
        private int _selected;
        private float _celebrationStart = float.NegativeInfinity;
        private ShopEntry _celebrated;

        public void Draw(UiContext context, Rect area, IReadOnlyList<ShopEntry> entries)
        {
            var style = context.Style;
            var gap = Mathf.Round(style.FontSize * 0.75f);
            var gridWidth = Mathf.Round(area.width * GridShare);
            var gridRect = new Rect(area.x, area.y, gridWidth, area.height);
            Spotlight.Mark("shop_grid", gridRect);
            var detailsRect = new Rect(area.x + gridWidth + gap, area.y, area.width - gridWidth - gap, area.height);

            _selected = Mathf.Clamp(_selected, 0, entries.Count - 1);

            DrawGrid(style, gridRect, entries, gap);

            if (entries.Count > 0)
            {
                DrawDetails(style, detailsRect, entries[_selected]);
            }
        }

        private void DrawGrid(UiStyle style, Rect area, IReadOnlyList<ShopEntry> entries, float gap)
        {
            var columns = Mathf.Max(1, Mathf.FloorToInt((area.width + gap) / (style.FontSize * TileUnits + gap)));
            var tileWidth = Mathf.Floor((area.width - gap * (columns - 1)) / columns);
            var padding = Mathf.Round(style.FontSize * 0.5f);
            var imageSize = HudLayout.CrispSize(tileWidth - padding * 2f, CardImageBase);
            imageSize = Mathf.Min(imageSize, tileWidth - padding * 2f);
            var nameHeight = style.SmallCenteredLabel.lineHeight * 2.4f;
            var priceHeight = style.ValueLabel.lineHeight * 1.3f;
            var tileHeight = Mathf.Round(padding * 2f + imageSize + padding + nameHeight + priceHeight);
            var rows = (entries.Count + columns - 1) / columns;
            var contentHeight = rows * tileHeight + Mathf.Max(0, rows - 1) * gap;

            UiWidgets.DragScroll(area, ref _gridScroll, ref _gridDrag, style);

            GUILayout.BeginArea(area);
            _gridScroll = GUILayout.BeginScrollView(_gridScroll, false, false, GUIStyle.none, GUIStyle.none, GUIStyle.none);
            var origin = GUILayoutUtility.GetRect(area.width, contentHeight, GUILayout.Width(area.width), GUILayout.Height(contentHeight));

            for (var i = 0; i < entries.Count; i++)
            {
                var column = i % columns;
                var row = i / columns;
                var tile = UiWidgets.Snap(new Rect(
                    origin.x + column * (tileWidth + gap),
                    origin.y + row * (tileHeight + gap),
                    tileWidth,
                    tileHeight));

                if (entries[i].Tag != null)
                {
                    Spotlight.Mark("card_" + entries[i].Tag, tile);
                }

                if (DrawTile(style, tile, entries[i], i == _selected, imageSize, padding, nameHeight))
                {
                    _selected = i;
                    _detailsScroll = Vector2.zero;
                }
            }

            GUILayout.EndScrollView();
            GUILayout.EndArea();
            _gridScroll.x = 0f;
        }

        private static bool DrawTile(UiStyle style, Rect tile, ShopEntry entry, bool selected, float imageSize, float padding, float nameHeight)
        {
            var clicked = UiButton.Draw(tile, GUIContent.none, selected ? style.FilterSelectedButton : style.FilterButton);
            var imageRect = new Rect(tile.center.x - imageSize / 2f, tile.y + padding, imageSize, imageSize);
            var nameRect = new Rect(tile.x + padding, imageRect.yMax + padding, tile.width - padding * 2f, nameHeight);
            var priceRect = new Rect(tile.x + padding, nameRect.yMax, tile.width - padding * 2f, tile.yMax - padding - nameRect.yMax);

            UiWidgets.DrawTextureFit(imageRect, style.Image(entry.CardImage), true);
            GUI.Label(nameRect, Loc.T(entry.Name), style.SmallCenteredLabel);
            DrawPrice(style, priceRect, entry);

            return clicked;
        }

        private static void DrawPrice(UiStyle style, Rect area, ShopEntry entry)
        {
            if (entry.PriceText == null)
            {
                GUI.Label(area, entry.Badge, style.MutedCenteredLabel);
                return;
            }

            var content = new GUIContent(entry.PriceText);
            var textWidth = style.ValueLabel.CalcSize(content).x;
            var iconSize = Mathf.Round(style.ValueLabel.lineHeight * 1.3f);
            var spacing = Mathf.Round(style.FontSize * 0.3f);
            var left = area.center.x - (iconSize + spacing + textWidth) / 2f;

            GUI.DrawTexture(UiWidgets.Snap(new Rect(left, area.center.y - iconSize / 2f, iconSize, iconSize)), style.Icon("money"), ScaleMode.ScaleToFit);
            GUI.Label(new Rect(left + iconSize + spacing, area.y, textWidth, area.height), content, style.ValueLabel);
        }

        private void DrawDetails(UiStyle style, Rect area, ShopEntry entry)
        {
            GUI.Box(area, GUIContent.none, style.Card);

            var padding = style.Card.padding;
            var inner = new Rect(area.x + padding.left, area.y + padding.top, area.width - padding.horizontal, area.height - padding.vertical);
            var previewRect = new Rect(inner.x, inner.y, inner.width, Mathf.Round(inner.height * PreviewShare));
            var buttonHeight = Mathf.Round(style.FontSize * 3.5f);
            var buttonRect = new Rect(inner.x, inner.yMax - buttonHeight, inner.width, buttonHeight);
            var colorsHeight = ColorsHeight(style, entry, inner.width);
            var colorsRect = new Rect(inner.x, previewRect.yMax + style.FontSize * 0.5f, inner.width, colorsHeight);
            var textTop = colorsRect.yMax + style.FontSize * 0.5f;
            var textRect = new Rect(inner.x, textTop, inner.width, buttonRect.y - textTop - style.FontSize * 0.5f);

            GUI.Box(previewRect, GUIContent.none, style.PhotoFrame);

            var preview = style.Image(entry.PreviewImage);

            if (preview != null)
            {
                preview.filterMode = entry.SmoothPreview ? FilterMode.Bilinear : FilterMode.Point;
                var frameInset = style.FontSize * 0.75f;
                var fitRect = new Rect(previewRect.x + frameInset, previewRect.y + frameInset, previewRect.width - frameInset * 2f, previewRect.height - frameInset * 2f);
                UiWidgets.DrawTextureFit(fitRect, preview, !entry.SmoothPreview);
            }

            DrawColors(style, colorsRect, entry);

            UiWidgets.DragScroll(textRect, ref _detailsScroll, ref _detailsDrag, style);
            GUILayout.BeginArea(textRect);
            _detailsScroll = GUILayout.BeginScrollView(_detailsScroll, false, false, GUIStyle.none, GUIStyle.none, GUIStyle.none);
            GUILayout.BeginVertical(GUILayout.Width(textRect.width));
            DrawDescription(style, entry, textRect.width);
            GUILayout.EndVertical();
            GUILayout.EndScrollView();
            GUILayout.EndArea();
            _detailsScroll.x = 0f;

            GUI.enabled = entry.ActionEnabled || entry.NeedsMoney;
            Spotlight.Mark("buy_button", buttonRect);

            if (entry.Tag != null)
            {
                Spotlight.Mark("buy_" + entry.Tag, buttonRect);
            }
            var clicked = UiButton.Draw(buttonRect, entry.ActionCaption, style.Button);

            if (clicked && !entry.ActionEnabled && entry.NeedsMoney)
            {
                ShopRedirect.Request();
            }

            if (clicked && entry.ActionEnabled && entry.Action != null && entry.Action())
            {
                _celebrated = entry;
                _celebrationStart = Time.unscaledTime;
            }

            GUI.enabled = true;

            DrawCelebration(style, previewRect, buttonRect, entry);
        }

        private static bool HasColors(ShopEntry entry)
        {
            return entry.Colors != null && entry.Colors.Count > 1;
        }

        private static float SwatchSize(UiStyle style)
        {
            return Mathf.Round(style.FontSize * SwatchUnits);
        }

        private static int SwatchColumns(UiStyle style, float width)
        {
            var gap = Mathf.Round(style.FontSize * SwatchGapUnits);
            return Mathf.Max(1, Mathf.FloorToInt((width + gap) / (SwatchSize(style) + gap)));
        }

        private static float ColorsHeight(UiStyle style, ShopEntry entry, float width)
        {
            if (!HasColors(entry))
            {
                return 0f;
            }

            var gap = Mathf.Round(style.FontSize * SwatchGapUnits);
            var rows = (entry.Colors.Count + SwatchColumns(style, width) - 1) / SwatchColumns(style, width);
            return style.SmallMutedLabel.lineHeight + gap + rows * SwatchSize(style) + (rows - 1) * gap;
        }

        private static void DrawColors(UiStyle style, Rect area, ShopEntry entry)
        {
            if (!HasColors(entry))
            {
                return;
            }

            var size = SwatchSize(style);
            var gap = Mathf.Round(style.FontSize * SwatchGapUnits);
            var columns = SwatchColumns(style, area.width);
            var captionHeight = style.SmallMutedLabel.lineHeight;
            var selected = entry.Colors.FirstOrDefault(color => color.Selected);
            var inset = Mathf.Max(2f, Mathf.Round(size * 0.18f));
            var previousColor = GUI.color;

            GUI.Label(new Rect(area.x, area.y, area.width, captionHeight), Loc.T($"COLOR: {selected?.Name?.ToUpperInvariant()}"), style.SmallMutedLabel);

            for (var i = 0; i < entry.Colors.Count; i++)
            {
                var color = entry.Colors[i];
                var rect = UiWidgets.Snap(new Rect(
                    area.x + (i % columns) * (size + gap),
                    area.y + captionHeight + gap + (i / columns) * (size + gap),
                    size,
                    size));

                if (UiButton.Draw(rect, GUIContent.none, color.Selected ? style.FilterSelectedButton : style.FilterButton) && !color.Selected)
                {
                    color.Select?.Invoke();
                }

                GUI.color = color.Color;
                GUI.DrawTexture(UiWidgets.Snap(new Rect(rect.x + inset, rect.y + inset, rect.width - inset * 2f, rect.height - inset * 2f)), Texture2D.whiteTexture);
                GUI.color = previousColor;
            }
        }

        private void DrawCelebration(UiStyle style, Rect previewRect, Rect buttonRect, ShopEntry entry)
        {
            var age = Time.unscaledTime - _celebrationStart;

            if (_celebrated == null || age > CelebrationSeconds || _celebrated.Name != entry.Name)
            {
                return;
            }

            var progress = age / CelebrationSeconds;
            var fade = Mathf.Clamp01((CelebrationSeconds - age) / 0.35f);
            var previousColor = GUI.color;
            var center = previewRect.center;

            GUI.color = new Color(1f, 1f, 1f, Mathf.Clamp01(0.55f - age * 2.5f));
            GUI.DrawTexture(previewRect, Texture2D.whiteTexture);

            DrawSparks(style, center, previewRect.height * 0.5f, age, fade);

            var pop = EaseOutBack(Mathf.Clamp01(age / PopSeconds));
            var cardSize = Mathf.Min(previewRect.width, previewRect.height) * 0.55f * pop;
            var card = style.Image(_celebrated.CardImage);
            GUI.color = new Color(1f, 1f, 1f, fade);

            if (card != null && cardSize > 1f)
            {
                card.filterMode = FilterMode.Point;
                GUI.DrawTexture(UiWidgets.Snap(new Rect(center.x - cardSize / 2f, center.y - cardSize / 2f, cardSize, cardSize)), card, ScaleMode.ScaleToFit);
            }

            var bannerRise = Mathf.Clamp01(age / 0.3f);
            var bannerHeight = style.BigValueLabel.lineHeight * 1.6f;
            var bannerRect = new Rect(previewRect.x, previewRect.yMax - bannerHeight * (0.6f + 0.6f * bannerRise), previewRect.width, bannerHeight);
            DrawCenteredText(style.BigValueLabel, bannerRect, _celebrated.SuccessText, BonusColor, fade);

            if (!string.IsNullOrEmpty(_celebrated.SpentText))
            {
                var rise = EaseOutQuad(progress) * style.FontSize * 4f;
                var spentRect = new Rect(buttonRect.x, buttonRect.y - style.FontSize * 2f - rise, buttonRect.width, style.FontSize * 2f);
                DrawCenteredText(style.BigValueLabel, spentRect, _celebrated.SpentText, SpentColor, Mathf.Clamp01(1f - progress));
            }

            GUI.color = previousColor;
        }

        private static void DrawSparks(UiStyle style, Vector2 center, float radius, float age, float fade)
        {
            var size = Mathf.Max(2f, Mathf.Round(style.FontSize * 0.35f));
            var travel = EaseOutQuad(Mathf.Clamp01(age / 0.8f)) * radius;

            for (var i = 0; i < SparkCount; i++)
            {
                var angle = i * Mathf.PI * 2f / SparkCount + (i % 2) * 0.2f;
                var distance = travel * (0.75f + (i % 3) * 0.15f);
                var position = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle) * 0.75f) * distance;
                var color = SparkColors[i % SparkColors.Length];

                GUI.color = new Color(color.r, color.g, color.b, fade * Mathf.Clamp01(1.2f - age));
                GUI.DrawTexture(UiWidgets.Snap(new Rect(position.x - size / 2f, position.y - size / 2f, size, size)), Texture2D.whiteTexture);
            }
        }

        private static void DrawCenteredText(GUIStyle labelStyle, Rect rect, string text, Color color, float alpha)
        {
            var previousAlignment = labelStyle.alignment;
            var previousTextColor = labelStyle.normal.textColor;
            var previousColor = GUI.color;
            var shadowOffset = Mathf.Max(2f, Mathf.Round(labelStyle.fontSize / 8f));

            labelStyle.alignment = TextAnchor.MiddleCenter;
            GUI.color = new Color(1f, 1f, 1f, alpha);
            labelStyle.normal.textColor = new Color(0.14f, 0.09f, 0.17f, 1f);
            GUI.Label(new Rect(rect.x + shadowOffset, rect.y + shadowOffset, rect.width, rect.height), text, labelStyle);
            labelStyle.normal.textColor = color;
            GUI.Label(rect, text, labelStyle);

            labelStyle.alignment = previousAlignment;
            labelStyle.normal.textColor = previousTextColor;
            GUI.color = previousColor;
        }

        private static float EaseOutBack(float t)
        {
            const float overshoot = 1.70158f;
            var shifted = t - 1f;
            return 1f + (overshoot + 1f) * shifted * shifted * shifted + overshoot * shifted * shifted;
        }

        private static float EaseOutQuad(float t)
        {
            return 1f - (1f - t) * (1f - t);
        }

        private static void DrawDescription(UiStyle style, ShopEntry entry, float width)
        {
            GUILayout.Label(Loc.T(entry.Name), style.CardNameLabel, GUILayout.Width(width));

            if (!string.IsNullOrEmpty(entry.Info))
            {
                GUILayout.Label(entry.Info.ToUpperInvariant(), style.CardRoleLabel, GUILayout.Width(width));
            }

            GUILayout.Space(style.FontSize * 0.5f);
            UiWidgets.DrawParagraph(Loc.T(entry.Description), style.BodyLabel, width);
            if (entry.Bonuses == null || entry.Bonuses.Length == 0)
            {
                return;
            }

            GUILayout.Space(style.FontSize);
            GUILayout.Label(Loc.T("EFFECTS"), style.MutedLabel);
            GUILayout.Space(style.FontSize * 0.4f);

            var previousColor = style.ValueLabel.normal.textColor;
            style.ValueLabel.normal.textColor = BonusColor;

            foreach (var bonus in entry.Bonuses)
            {
                GUILayout.Label(Loc.T(bonus.Text), style.ValueLabel, GUILayout.Width(width));
                GUILayout.Space(style.FontSize * 0.3f);
            }

            style.ValueLabel.normal.textColor = previousColor;
        }
    }
}
