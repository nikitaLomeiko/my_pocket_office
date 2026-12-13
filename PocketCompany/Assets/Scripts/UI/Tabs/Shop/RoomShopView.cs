using System.Linq;
using PocketCompany.Business;
using PocketCompany.Economy;
using UnityEngine;

namespace PocketCompany.UI.Tabs
{
    public sealed class RoomShopView
    {
        private readonly ShopCatalogView _catalog = new();

        public void Draw(UiContext context, Rect area)
        {
            var company = context.Company;
            var entries = RoomCatalog.All.Select(room => ToEntry(company, room)).ToArray();
            _catalog.Draw(context, area, entries);
        }

        private static ShopEntry ToEntry(Company company, RoomItem room)
        {
            var office = company.Office;
            var owned = office.CountOf(room);
            var stored = office.StoredCountOf(room);
            var canAfford = company.Wallet.CanAfford(CurrencyType.Dollars, company.Office.RoomPrice(room));

            return new ShopEntry
            {
                Name = Loc.T(room.Name),
                Info = owned > 0 ? Loc.T($"Owned: {owned}, in storage: {stored}") : Loc.T($"Size {room.Size}x{room.Size}"),
                Description = Loc.T(room.Description) + Loc.T(" Attach it to any free side in build mode."),
                CardImage = room.IconImage,
                PreviewImage = room.PreviewImage,
                SmoothPreview = true,
                PriceText = WorkCard.FormatMoney(company.Office.RoomPrice(room)),
                Bonuses = room.Bonuses,
                ActionCaption = canAfford ? Loc.T($"BUY {WorkCard.FormatMoney(company.Office.RoomPrice(room))}") : Loc.T("NOT ENOUGH $"),
                ActionEnabled = canAfford,
                NeedsMoney = !canAfford,
                Action = () => office.TryBuy(room, company.Wallet) != null,
                SuccessText = Loc.T("PURCHASED!"),
                SpentText = "-" + WorkCard.FormatMoney(company.Office.RoomPrice(room))
            };
        }
    }
}
