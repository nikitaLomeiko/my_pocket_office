using System.Linq;
using PocketCompany.Business;
using PocketCompany.Economy;
using UnityEngine;

namespace PocketCompany.UI.Tabs
{
    public sealed class WallShopView
    {
        private readonly ShopCatalogView _catalog = new();

        public void Draw(UiContext context, Rect area)
        {
            var company = context.Company;
            var entries = WallCatalog.All.Select(item => ToEntry(company, item)).ToArray();
            _catalog.Draw(context, area, entries);
        }

        private static ShopEntry ToEntry(Company company, WallItem item)
        {
            var owned = company.Office.CountOf(item);
            var stored = company.Office.StoredCountOf(item);
            var canAfford = company.Wallet.CanAfford(CurrencyType.Dollars, item.Price);

            return new ShopEntry
            {
                Name = Loc.T(item.Name),
                Info = owned > 0 ? Loc.T($"Owned: {owned}, in storage: {stored}") : Loc.T("Not owned"),
                Description = Loc.T(item.Description) + Loc.T(" Hang it on any wall in build mode."),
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
                SpentText = "-" + WorkCard.FormatMoney(item.Price)
            };
        }
    }
}
