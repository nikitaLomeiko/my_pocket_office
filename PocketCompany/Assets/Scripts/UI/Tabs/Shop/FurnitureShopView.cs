using System.Collections.Generic;
using System.Linq;
using PocketCompany.Business;
using PocketCompany.Economy;
using UnityEngine;

namespace PocketCompany.UI.Tabs
{
    public sealed class FurnitureShopView
    {
        private const float FilterHeightUnits = 2.6f;

        private static readonly (FurnitureCategory? Category, string Caption)[] Filters =
        {
            (null, "ALL"),
            (FurnitureCategory.Desk, "DESKS"),
            (FurnitureCategory.Chair, "CHAIRS"),
            (FurnitureCategory.Sofa, "SOFAS"),
            (FurnitureCategory.Storage, "STORAGE"),
            (FurnitureCategory.Lamp, "LAMPS"),
            (FurnitureCategory.Pouf, "POUFS"),
            (FurnitureCategory.Plant, "PLANTS"),
            (FurnitureCategory.Fun, "FUN"),
            (FurnitureCategory.Other, "OTHER")
        };

        private readonly Dictionary<string, string> _chosenColors = new();
        private ShopCatalogView _catalog = new();
        private int _filter;

        public void Draw(UiContext context, Rect area)
        {
            var style = context.Style;
            var filterHeight = Mathf.Round(style.FontSize * FilterHeightUnits);
            var gap = Mathf.Round(style.FontSize * 0.6f);

            GUILayout.BeginArea(new Rect(area.x, area.y, area.width, filterHeight));
            DrawFilters(style, filterHeight);
            GUILayout.EndArea();

            var company = context.Company;
            var category = Filters[_filter].Category;
            var entries = FurnitureCatalog.All
                .Where(item => category == null || item.Category == category)
                .GroupBy(item => item.ModelId)
                .Select(model => ToEntry(company, model.ToArray()))
                .ToArray();
            var content = new Rect(area.x, area.y + filterHeight + gap, area.width, area.height - filterHeight - gap);

            _catalog.Draw(context, content, entries);
        }

        private void DrawFilters(UiStyle style, float height)
        {
            var previousFontSize = style.FilterButton.fontSize;
            var previousSelectedFontSize = style.FilterSelectedButton.fontSize;
            var previousPadding = style.FilterButton.padding;
            var previousSelectedPadding = style.FilterSelectedButton.padding;
            var noPadding = new RectOffset(0, 0, 0, 0);

            style.FilterButton.fontSize = style.SmallCenteredLabel.fontSize;
            style.FilterSelectedButton.fontSize = style.SmallCenteredLabel.fontSize;
            style.FilterButton.padding = noPadding;
            style.FilterSelectedButton.padding = noPadding;

            GUILayout.BeginHorizontal();

            for (var i = 0; i < Filters.Length; i++)
            {
                if (i > 0)
                {
                    GUILayout.Space(style.PixelScale);
                }

                var buttonStyle = i == _filter ? style.FilterSelectedButton : style.FilterButton;

                var picked = UiButton.Flexible(Loc.T(Filters[i].Caption), buttonStyle, height);
                if (i != _filter)
                {
                    Spotlight.Mark("filter_" + (Filters[i].Category?.ToString() ?? "All"), GUILayoutUtility.GetLastRect());
                }

                if (picked && i != _filter)
                {
                    _filter = i;
                    _catalog = new ShopCatalogView();
                }
            }

            GUILayout.EndHorizontal();

            style.FilterButton.fontSize = previousFontSize;
            style.FilterSelectedButton.fontSize = previousSelectedFontSize;
            style.FilterButton.padding = previousPadding;
            style.FilterSelectedButton.padding = previousSelectedPadding;
        }

        private ShopEntry ToEntry(Company company, FurnitureItem[] colors)
        {
            var item = Chosen(colors);
            var owned = company.Office.CountOf(item);
            var stored = company.Office.StoredCountOf(item);
            var canAfford = company.Wallet.CanAfford(CurrencyType.Dollars, item.Price);

            return new ShopEntry
            {
                Tag = item.ModelId,
                Name = Loc.T(item.ModelName),
                Info = owned > 0 ? Loc.T($"Owned: {owned}, in storage: {stored}") : Loc.T("Not owned"),
                Description = Loc.T(item.Description),
                CardImage = item.CardImage,
                PreviewImage = item.PreviewImage,
                SmoothPreview = false,
                PriceText = WorkCard.FormatMoney(item.Price),
                Bonuses = item.Bonuses,
                ActionCaption = canAfford ? Loc.T($"BUY {WorkCard.FormatMoney(item.Price)}") : Loc.T("NOT ENOUGH $"),
                ActionEnabled = canAfford,
                NeedsMoney = !canAfford,
                Action = () => company.Office.TryBuy(item, company.Wallet),
                SuccessText = Loc.T("PURCHASED!"),
                SpentText = "-" + WorkCard.FormatMoney(item.Price),
                Colors = colors.Length > 1 ? colors.Select(color => ToColor(color, item)).ToArray() : null
            };
        }

        private FurnitureItem Chosen(FurnitureItem[] colors)
        {
            return _chosenColors.TryGetValue(colors[0].ModelId, out var id)
                ? colors.FirstOrDefault(color => color.Id == id) ?? colors[0]
                : colors[0];
        }

        private ShopColor ToColor(FurnitureItem color, FurnitureItem chosen)
        {
            ColorUtility.TryParseHtmlString(color.ColorHex, out var swatch);

            return new ShopColor
            {
                Name = Loc.T(color.ColorName),
                Color = swatch,
                Selected = color == chosen,
                Select = () => _chosenColors[color.ModelId] = color.Id
            };
        }
    }
}
