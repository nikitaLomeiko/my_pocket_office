using UnityEngine;

namespace PocketCompany.UI.Tabs
{
    public sealed class ShopTab : IPanelTab
    {
        private const float BarHeightUnits = 4f;

        private static readonly string[] SectionCaptions = { "FURNITURE", "DOORS", "ROOMS", "DECOR", "COLLECTION", "GOLD" };

        private readonly FurnitureShopView _furniture = new();
        private readonly WallShopView _walls = new();
        private readonly RoomShopView _rooms = new();
        private readonly DecorShopView _decor = new();
        private readonly CollectionShopView _collection = new();
        private readonly GoldShopView _gold = new();
        private int _section;

        public string Title => Loc.T("Shop");

        public string IconName => "tab_shop";

        public void Draw(UiContext context)
        {
            DrawPanel(context, new Rect(0f, 0f, context.ContentWidth, Screen.height));
        }

        public void ShowGold()
        {
            _section = 5;
        }

        public void DrawPanel(UiContext context, Rect body)
        {
            var style = context.Style;
            var barHeight = Mathf.Round(style.FontSize * BarHeightUnits);
            var gap = style.FontSize;

            GUILayout.BeginArea(new Rect(body.x, body.y, body.width, barHeight));
            DrawSections(style, body.width, barHeight);
            GUILayout.EndArea();

            var content = new Rect(body.x, body.y + barHeight + gap, body.width, body.height - barHeight - gap);

            switch (_section)
            {
                case 0:
                    _furniture.Draw(context, content);
                    break;
                case 1:
                    _walls.Draw(context, content);
                    break;
                case 2:
                    _rooms.Draw(context, content);
                    break;
                case 3:
                    _decor.Draw(context, content);
                    break;
                case 4:
                    _collection.Draw(context, content);
                    break;
                default:
                    _gold.Draw(context, content);
                    break;
            }
        }

        private void DrawSections(UiStyle style, float width, float height)
        {
            var buttonWidth = Mathf.Floor((width - style.PixelScale * (SectionCaptions.Length - 1)) / SectionCaptions.Length);

            GUILayout.BeginHorizontal(GUILayout.Width(width));

            for (var i = 0; i < SectionCaptions.Length; i++)
            {
                if (i > 0)
                {
                    GUILayout.Space(style.PixelScale);
                }

                var buttonStyle = i == _section ? style.FilterSelectedButton : style.FilterButton;

                if (UiButton.Layout(Loc.T(SectionCaptions[i]), buttonStyle, GUILayout.Width(buttonWidth), GUILayout.Height(height)))
                {
                    _section = i;
                }
            }

            GUILayout.EndHorizontal();
        }
    }
}
