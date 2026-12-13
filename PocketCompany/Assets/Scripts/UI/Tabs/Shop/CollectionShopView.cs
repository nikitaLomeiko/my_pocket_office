using System.Linq;
using PocketCompany.Business;
using PocketCompany.Business.Collection;
using PocketCompany.Economy;
using UnityEngine;

namespace PocketCompany.UI.Tabs
{
    public sealed class CollectionShopView
    {
        private readonly ShopCatalogView _catalog = new();

        public void Draw(UiContext context, Rect area)
        {
            var company = context.Company;
            var style = context.Style;
            var header = Mathf.Round(style.FontSize * 2.2f);
            var caption = Loc.T($"Collection: {company.CollectionCount} of {CollectibleCatalog.All.Count}, worth {WorkCard.FormatMoney(company.CollectionValue)}. Rare things for a rich boss.");

            GUI.Label(new Rect(area.x, area.y, area.width, header), caption, style.SmallMutedLabel);

            var entries = CollectibleCatalog.All.Select(item => ToEntry(company, item)).ToArray();
            _catalog.Draw(context, new Rect(area.x, area.y + header, area.width, area.height - header), entries);
        }

        private static ShopEntry ToEntry(Company company, Collectible item)
        {
            var owned = company.Owns(item);
            var canAfford = company.Wallet.CanAfford(CurrencyType.Dollars, item.Price);

            return new ShopEntry
            {
                Tag = item.Id,
                Name = Loc.T(item.Name),
                Info = owned ? Loc.T("IN YOUR COLLECTION") : Loc.T($"Reputation +{item.Prestige}"),
                Description = Loc.T(item.Description),
                CardImage = item.CardImage,
                PreviewImage = item.PreviewImage,
                PriceText = owned ? null : WorkCard.FormatMoney(item.Price),
                Badge = owned ? Loc.T("OWNED") : null,
                ActionCaption = owned ? Loc.T("OWNED") : canAfford ? Loc.T($"BUY {WorkCard.FormatMoney(item.Price)}") : Loc.T("NOT ENOUGH $"),
                ActionEnabled = !owned && canAfford,
                NeedsMoney = !owned && !canAfford,
                Action = () => company.TryBuyCollectible(item),
                SuccessText = Loc.T("PURCHASED!"),
                SpentText = "-" + WorkCard.FormatMoney(item.Price)
            };
        }
    }
}
