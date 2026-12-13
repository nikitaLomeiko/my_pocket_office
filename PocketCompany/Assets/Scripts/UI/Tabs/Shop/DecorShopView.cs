using System.Linq;
using PocketCompany.Business;
using PocketCompany.Economy;
using UnityEngine;

namespace PocketCompany.UI.Tabs
{
    public sealed class DecorShopView
    {
        private const float FilterHeightUnits = 2.6f;

        private static readonly (RoomFinishKind Kind, string Caption)[] Filters =
        {
            (RoomFinishKind.Wallpaper, "WALLPAPER"),
            (RoomFinishKind.Floor, "FLOORS")
        };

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

            var finishes = Filters[_filter].Kind == RoomFinishKind.Wallpaper ? RoomFinishCatalog.Wallpapers : RoomFinishCatalog.Floors;
            var entries = finishes.Select(finish => ToEntry(context.Company, finish)).ToArray();
            var content = new Rect(area.x, area.y + filterHeight + gap, area.width, area.height - filterHeight - gap);

            _catalog.Draw(context, content, entries);
        }

        private void DrawFilters(UiStyle style, float height)
        {
            GUILayout.BeginHorizontal();

            for (var i = 0; i < Filters.Length; i++)
            {
                if (i > 0)
                {
                    GUILayout.Space(style.PixelScale);
                }

                var buttonStyle = i == _filter ? style.FilterSelectedButton : style.FilterButton;

                if (UiButton.Flexible(Filters[i].Caption, buttonStyle, height) && i != _filter)
                {
                    _filter = i;
                    _catalog = new ShopCatalogView();
                }
            }

            GUILayout.EndHorizontal();
        }

        private static ShopEntry ToEntry(Company company, RoomFinish finish)
        {
            var office = company.Office;
            var room = office.ActiveInstance;
            var owned = office.Owns(finish);
            var applied = room.Uses(finish);
            var canAfford = company.Wallet.CanAfford(CurrencyType.Dollars, finish.Price);

            return new ShopEntry
            {
                Name = Loc.T(finish.Name),
                Info = applied ? Loc.T("In the current room") : owned ? Loc.T("Owned") : Loc.T("Not owned"),
                Description = Loc.T(finish.Description) + Loc.T(" Bought once, use it in any room from build mode."),
                CardImage = finish.CardImage,
                PreviewImage = finish.CardImage,
                SmoothPreview = false,
                PriceText = finish.IsFree ? null : WorkCard.FormatMoney(finish.Price),
                Badge = Loc.T("FREE"),
                Bonuses = System.Array.Empty<StatBonus>(),
                ActionCaption = applied ? Loc.T("APPLIED") : owned ? Loc.T("APPLY TO ROOM") : canAfford ? Loc.T($"BUY {WorkCard.FormatMoney(finish.Price)}") : Loc.T("NOT ENOUGH $"),
                ActionEnabled = !applied && (owned || canAfford),
                NeedsMoney = !applied && !owned && !canAfford,
                Action = () => owned ? office.TryApply(room, finish) : office.TryBuy(finish, company.Wallet) && office.TryApply(room, finish),
                SuccessText = owned ? Loc.T("APPLIED!") : Loc.T("PURCHASED!"),
                SpentText = owned ? null : "-" + WorkCard.FormatMoney(finish.Price)
            };
        }
    }
}
