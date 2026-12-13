using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using PocketCompany.Business;

using PocketCompany.Business.Save;
using PocketCompany.Economy;

public static class ProgramShots
{
    private static readonly string[] Desks = { "desk_gaming_purple", "desk_dual_black", "desk_gaming_black", "desk_computer_walnut", "desk_dual_white", "standing_desk_white", "desk_gaming_red" };

    private static readonly string[][] Decor =
    {
        new[] { "bookshelf_walnut", "plant_big", "water_cooler", "floor_lamp_white" },
        new[] { "server_rack", "plant_big", "whiteboard", "beanbag" },
        new[] { "vending_machine", "plant_big", "sofa_purple", "floor_lamp_white" },
        new[] { "kitchen_counter", "plant_big", "bookshelf_white", "sofa_blue" }
    };

    public static void Main(string[] args)
    {
        var seed = args.Length > 0 ? int.Parse(args[0]) : 2;
        var days = args.Length > 1 ? int.Parse(args[1]) : 9;
        var output = args.Length > 2 ? args[2] : "save.json";
        var company = ProgramEcon.Play(seed, days, 2);

        company.Wallet.Add(CurrencyType.Dollars, 200000);
        company.Owner.TryRename("Pixel Forge");
        Furnish(company);
        var busiest = company.Office.Placed.OrderByDescending(room => room.Layout.Workstations().Count()).First();
        company.Office.TrySetActive(busiest);
        Trade(company);
        Settle(company.Wallet, CurrencyType.Dollars, 48250);
        Settle(company.Wallet, CurrencyType.GoldCoins, 64);

        var save = new GameSave { version = 1, totalHours = days * 24 + 11, company = company.ToSave() };
        File.WriteAllText(output, JsonSerializer.Serialize(save, new JsonSerializerOptions { IncludeFields = true }));
        Console.WriteLine($"day {days + 1} 11:00, staff {company.Employees.Count}, rooms {company.Office.Placed.Count()}, level {CompanyLevel.Level(company.ReputationPoints)}, busy {company.Employees.Count(e => e.IsBusy)} -> {output}");
    }

    private static void Furnish(Company company)
    {
        var index = 0;
        var roomIndex = 0;

        foreach (var room in company.Office.Placed.ToList())
        {
            foreach (var (desk, _) in room.Layout.Workstations().ToList())
            {
                var fancy = Item(Desks[index++ % Desks.Length]);

                if (fancy == null)
                {
                    continue;
                }

                var (a, b, facing) = (desk.CellA, desk.CellB, desk.Facing);
                room.Layout.Remove(desk);

                if (company.Office.TryBuy(fancy, company.Wallet) && room.Layout.TryPlace(fancy, a, b, facing) != null)
                {
                    continue;
                }

                room.Layout.TryPlace(desk.Item, a, b, facing);
            }

            foreach (var id in Decor[roomIndex++ % Decor.Length])
            {
                var item = Item(id);

                if (item != null && company.Office.TryBuy(item, company.Wallet))
                {
                    PlaceNearWall(room.Layout, item);
                }
            }

            var window = WallCatalog.Find("window_panoramic");

            if (window != null && company.Office.TryBuy(window, company.Wallet))
            {
                room.Layout.TryPlaceAnywhere(window);
            }
        }
    }

    private static void PlaceNearWall(RoomLayout layout, FurnitureItem item)
    {
        var cells = layout.CellCount;
        var spots = Enumerable.Range(0, cells)
            .SelectMany(a => Enumerable.Range(0, cells).Select(b => (A: a, B: b)))
            .OrderBy(spot => Math.Min(spot.A, spot.B))
            .ThenBy(spot => Math.Abs(spot.A - spot.B) < 2 ? 1 : 0)
            .ThenBy(spot => (spot.A * 7 + spot.B * 13) % 11);

        foreach (var (a, b) in spots)
        {
            for (var facing = 0; facing < 4; facing++)
            {
                if (layout.CanPlace(item, a, b, facing) && layout.TryPlace(item, a, b, facing) != null)
                {
                    return;
                }
            }
        }
    }

    private static void Trade(Company company)
    {
        var stocks = company.Market.Stocks;
        company.TryBuyStock(stocks[1], 40);
        company.TryBuyStock(stocks[3], 15);
        company.TickMarket(45f);
    }

    private static void Settle(Wallet wallet, CurrencyType currency, long target)
    {
        var balance = wallet.GetBalance(currency);

        if (balance > target)
        {
            wallet.TrySpend(currency, balance - target);
        }
        else if (balance < target)
        {
            wallet.Add(currency, target - balance);
        }
    }

    private static FurnitureItem Item(string id)
    {
        return FurnitureCatalog.All.FirstOrDefault(item => item.Id == id);
    }
}
