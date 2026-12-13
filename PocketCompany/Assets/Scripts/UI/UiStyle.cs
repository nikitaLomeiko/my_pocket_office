using System.Collections.Generic;
using UnityEngine;

namespace PocketCompany.UI
{
    public sealed class UiStyle
    {
        private const int FrameBorder = 8;
        private const int PixelButtonBorder = 4;
        private const int PixelCardBorder = 5;
        private const int MinBodyFontSize = 16;
        private const float PixelScaleDivisor = 10f;
        private const int MinPixelScale = 2;
        private const int MaxPixelScale = 5;
        private const int BarBorder = 3;

        private static readonly Color TextColor = new(1f, 1f, 1f, 1f);
        private static readonly Color HeaderColor = new(0.95f, 0.78f, 0.29f, 1f);
        private static readonly Color GoldColor = new(0.95f, 0.78f, 0.29f, 1f);
        private static readonly Color WarningColor = new(1f, 0.45f, 0.42f, 1f);
        private static readonly Color MoneyColor = new(0.42f, 0.9f, 0.5f, 1f);
        private static readonly Color MutedColor = new(0.72f, 0.69f, 0.82f, 1f);
        private static readonly Color ShadowColor = new(0.14f, 0.09f, 0.17f, 1f);
        private static readonly Dictionary<string, Texture2D> TextureCache = new();

        private int _builtForSize = -1;
        private Font _font;

        public int FontSize { get; private set; }

        public int PixelScale { get; private set; }

        public GUIStyle CardNameLabel { get; private set; }

        public GUIStyle CardRoleLabel { get; private set; }

        public GUIStyle CardAgeLabel { get; private set; }

        public GUIStyle CardAgeCaption { get; private set; }

        public GUIStyle CardNameSmallLabel { get; private set; }

        public GUIStyle CardRoleSmallLabel { get; private set; }

        public GUIStyle CardNameTinyLabel { get; private set; }

        public GUIStyle CardRoleTinyLabel { get; private set; }

        public GUIStyle MeterLabel { get; private set; }

        public GUIStyle MeterShadow { get; private set; }

        public GUIStyle Label { get; private set; }

        public GUIStyle ValueLabel { get; private set; }

        public GUIStyle Header { get; private set; }

        public GUIStyle TitleLabel { get; private set; }

        public GUIStyle Button { get; private set; }

        public GUIStyle SelectedButton { get; private set; }

        public GUIStyle FilterButton { get; private set; }

        public GUIStyle FilterSelectedButton { get; private set; }

        public GUIStyle MutedLabel { get; private set; }

        public GUIStyle MeterFill { get; private set; }

        public GUIStyle Card { get; private set; }

        public GUIStyle PhotoFrame { get; private set; }

        public GUIStyle CenteredLabel { get; private set; }

        public GUIStyle MutedCenteredLabel { get; private set; }

        public GUIStyle BadgeLabel { get; private set; }

        public GUIStyle SmallMutedLabel { get; private set; }

        public GUIStyle MoneyValueLabel { get; private set; }

        public GUIStyle SmallValueLabel { get; private set; }

        public GUIStyle BigValueLabel { get; private set; }

        public GUIStyle GoldValueLabel { get; private set; }

        public GUIStyle WarningValueLabel { get; private set; }

        public GUIStyle BodyLabel { get; private set; }

        public GUIStyle SmallMutedCenteredLabel { get; private set; }

        public GUIStyle SmallCenteredLabel { get; private set; }

        public GUIStyle ProgressBackground { get; private set; }

        public GUIStyle ProgressFill { get; private set; }

        public Texture2D ModalBackground { get; private set; }

        public void Refresh()
        {
            var size = HudLayout.ResolveFontSize(Screen.height);

            if (size == _builtForSize)
            {
                return;
            }

            _builtForSize = size;
            PixelScale = Mathf.Clamp(Mathf.RoundToInt(size / PixelScaleDivisor), MinPixelScale, MaxPixelScale);
            FontSize = size;
            _font ??= Resources.Load<Font>("Fonts/PressStart2P-Regular");
            ModalBackground = Texture("modal_background");

            Label = new GUIStyle(GUI.skin.label)
            {
                font = _font,
                fontSize = size,
                wordWrap = true
            };
            Label.normal.textColor = TextColor;
            Label.margin = new RectOffset(0, 0, 0, 0);

            ValueLabel = new GUIStyle(Label)
            {
                alignment = TextAnchor.MiddleLeft,
                wordWrap = false,
                clipping = TextClipping.Overflow
            };

            Header = new GUIStyle(Label);
            Header.normal.textColor = HeaderColor;

            TitleLabel = new GUIStyle(Header)
            {
                alignment = TextAnchor.MiddleLeft,
                wordWrap = false
            };

            Button = FramedButton(size, "normal", "pressed");
            Button.padding = new RectOffset(size / 2, size / 2, size * 4 / 5, size * 4 / 5);

            SelectedButton = FramedButton(size, "selected", "selected");
            SelectedButton.padding = Button.padding;

            var filterSize = size + 8;
            var filterPadding = new RectOffset(filterSize / 2, filterSize / 2, size * 9 / 10, size * 9 / 10);

            FilterButton = FramedButton(filterSize, "normal", "pressed");
            FilterButton.padding = filterPadding;

            FilterSelectedButton = FramedButton(filterSize, "selected", "selected");

            FilterSelectedButton.padding = filterPadding;

            MutedLabel = new GUIStyle(Label)
            {
                wordWrap = false
            };
            MutedLabel.normal.textColor = MutedColor;

            var cardBorder = PixelCardBorder * PixelScale;
            Card = new GUIStyle(GUI.skin.box)
            {
                border = new RectOffset(cardBorder, cardBorder, cardBorder, cardBorder),
                padding = new RectOffset(size * 3 / 5, size * 3 / 5, size * 3 / 5, size * 3 / 5),
                margin = new RectOffset(0, 0, 0, size)
            };
            Card.normal.background = Texture($"pixel_card_x{PixelScale}");

            var photoBorder = PixelButtonBorder * PixelScale;
            PhotoFrame = new GUIStyle(GUI.skin.box)
            {
                border = new RectOffset(photoBorder, photoBorder, photoBorder, photoBorder)
            };
            PhotoFrame.normal.background = Texture($"pixel_photo_x{PixelScale}");

            CardNameLabel = new GUIStyle(Label)
            {
                alignment = TextAnchor.UpperLeft
            };

            CardRoleLabel = new GUIStyle(CardNameLabel);
            CardRoleLabel.normal.textColor = MutedColor;

            CardAgeLabel = new GUIStyle(Label)
            {
                alignment = TextAnchor.UpperRight,
                wordWrap = false
            };
            CardAgeLabel.normal.textColor = MutedColor;

            CardAgeCaption = new GUIStyle(Label)
            {
                fontSize = Mathf.Max(MinBodyFontSize, size - 8),
                alignment = TextAnchor.UpperRight,
                wordWrap = false
            };
            CardAgeCaption.normal.textColor = MutedColor;

            CardNameSmallLabel = new GUIStyle(CardNameLabel)
            {
                fontSize = Mathf.Max(MinBodyFontSize, size - 8)
            };

            CardRoleSmallLabel = new GUIStyle(CardRoleLabel)
            {
                fontSize = CardNameSmallLabel.fontSize
            };

            CardNameTinyLabel = new GUIStyle(CardNameLabel)
            {
                fontSize = Mathf.Max(MinBodyFontSize, size - 16)
            };

            CardRoleTinyLabel = new GUIStyle(CardRoleLabel)
            {
                fontSize = CardNameTinyLabel.fontSize
            };

            CenteredLabel = new GUIStyle(Label)
            {
                alignment = TextAnchor.MiddleCenter
            };

            MutedCenteredLabel = new GUIStyle(CenteredLabel);
            MutedCenteredLabel.normal.textColor = MutedColor;

            BadgeLabel = new GUIStyle(CenteredLabel)
            {
                wordWrap = false
            };

            SmallMutedLabel = new GUIStyle(Label)
            {
                fontSize = Mathf.Max(12, size - 4)
            };
            SmallMutedLabel.normal.textColor = MutedColor;

            GoldValueLabel = new GUIStyle(ValueLabel);
            GoldValueLabel.normal.textColor = GoldColor;

            MoneyValueLabel = new GUIStyle(ValueLabel);
            MoneyValueLabel.normal.textColor = MoneyColor;

            WarningValueLabel = new GUIStyle(ValueLabel);
            WarningValueLabel.normal.textColor = WarningColor;

            BigValueLabel = new GUIStyle(ValueLabel)
            {
                fontSize = size + 8
            };

            SmallValueLabel = new GUIStyle(ValueLabel)
            {
                fontSize = SmallMutedLabel.fontSize
            };

            BodyLabel = new GUIStyle(Label)
            {
                fontSize = Mathf.Max(MinBodyFontSize, size - 16)
            };

            SmallMutedCenteredLabel = new GUIStyle(MutedCenteredLabel)
            {
                fontSize = SmallMutedLabel.fontSize
            };

            SmallCenteredLabel = new GUIStyle(CenteredLabel)
            {
                fontSize = SmallMutedLabel.fontSize
            };

            ProgressBackground = PlainFrame("bar_background");
            ProgressFill = PlainFrame("bar_fill");
            MeterFill = PlainFrame("bar_fill_white");

            MeterLabel = new GUIStyle(Label)
            {
                alignment = TextAnchor.MiddleCenter,
                wordWrap = false,
                clipping = TextClipping.Overflow
            };

            MeterShadow = new GUIStyle(MeterLabel);
            MeterShadow.normal.textColor = ShadowColor;
        }

        public Texture2D Icon(string name)
        {
            return Texture("Icons/" + name);
        }

        public Texture2D Image(string name)
        {
            return Texture(name);
        }

        private GUIStyle FramedButton(int fontSize, string normalTheme, string pressedTheme)
        {
            var border = PixelButtonBorder * PixelScale;
            var normalTexture = PixelButtonTexture(normalTheme);
            var pressedTexture = PixelButtonTexture(pressedTheme);

            var style = new GUIStyle(GUI.skin.button)
            {
                font = _font,
                fontSize = fontSize,
                border = new RectOffset(border, border, border, border),
                margin = new RectOffset(0, 0, fontSize / 4, fontSize / 4),
                alignment = TextAnchor.MiddleCenter
            };

            style.normal = State(normalTexture);
            style.hover = State(normalTexture);
            style.focused = State(normalTexture);
            style.active = State(pressedTexture);
            return style;
        }

        private string PixelButtonTexture(string theme)
        {
            return $"pixel_button_{theme}_x{PixelScale}";
        }

        private GUIStyle PlainFrame(string texture)
        {
            var style = new GUIStyle(GUI.skin.box)
            {
                border = new RectOffset(BarBorder, BarBorder, BarBorder, BarBorder)
            };
            style.normal.background = Texture(texture);
            return style;
        }

        private GUIStyleState State(string texture)
        {
            return new GUIStyleState
            {
                background = texture == null ? null : Texture(texture),
                textColor = TextColor
            };
        }

        private static Texture2D Texture(string name)
        {
            if (!TextureCache.TryGetValue(name, out var texture))
            {
                texture = Resources.Load<Texture2D>("UI/" + name);

                if (texture != null)
                {
                    texture.filterMode = FilterMode.Point;
                }

                TextureCache[name] = texture;
            }

            return texture;
        }
    }
}
