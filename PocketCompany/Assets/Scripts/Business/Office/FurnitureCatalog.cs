using System.Collections.Generic;
using System.Linq;

namespace PocketCompany.Business
{
    public static class FurnitureCatalog
    {
        public const string ChairId = "office_chair";
        public const string StarterDeskId = "desk_computer";

        private static readonly FurnitureItem[] Base =
        {
            new FurnitureItem(
                "desk_computer",
                "Computer desk",
                "A solid desk with a desktop PC. The main workplace for any developer.",
                FurnitureCategory.Desk,
                400,
                64,
                32,
                new StatBonus(OfficeStat.Workplaces, 1),
                new StatBonus(OfficeStat.WorkSpeed, 10))
                .Variant("desk_computer", "Computer desk", "Wood", "#b07a48"),
            new FurnitureItem(
                "desk_laptop",
                "Laptop desk",
                "A light desk with a laptop. Cheaper than a full PC, a bit slower to work on.",
                FurnitureCategory.Desk,
                250,
                64,
                32,
                new StatBonus(OfficeStat.Workplaces, 1),
                new StatBonus(OfficeStat.WorkSpeed, 5))
                .Variant("desk_laptop", "Laptop desk", "Wood", "#b07a48"),
            new FurnitureItem(
                "office_chair",
                "Office chair",
                "An ergonomic chair. Backs stay healthy and long days feel shorter.",
                FurnitureCategory.Chair,
                120,
                32,
                32,
                new StatBonus(OfficeStat.Comfort, 10))
                .Variant("office_chair", "Office chair", "Blue", "#3b6fd1"),
            new FurnitureItem(
                "bookshelf",
                "Bookshelf",
                "Shelves full of tech books. Juniors grow faster with a good library.",
                FurnitureCategory.Storage,
                180,
                48,
                16,
                new StatBonus(OfficeStat.Learning, 5))
                .Variant("bookshelf", "Bookshelf", "Oak", "#8a5a32"),
            new FurnitureItem(
                "plant_big",
                "Big plant",
                "A big green plant. Fresh air and a calmer team.",
                FurnitureCategory.Plant,
                60,
                32,
                32,
                new StatBonus(OfficeStat.Mood, 5)),
            new FurnitureItem(
                "water_cooler",
                "Water cooler",
                "Cold water and small talk. Keeps people fresh during the day.",
                FurnitureCategory.Other,
                90,
                32,
                32,
                new StatBonus(OfficeStat.Energy, 5)),
            new FurnitureItem(
                "kitchen_counter",
                "Coffee station",
                "A counter with a coffee machine. Developers turn coffee into code.",
                FurnitureCategory.Other,
                350,
                64,
                26,
                new StatBonus(OfficeStat.Energy, 15)),
            new FurnitureItem(
                "sofa",
                "Sofa",
                "A soft sofa for short breaks. Tired people recover faster.",
                FurnitureCategory.Sofa,
                300,
                64,
                28,
                new StatBonus(OfficeStat.Rest, 15))
                .Variant("sofa", "Sofa", "Red", "#d2504a"),
            new FurnitureItem(
                "whiteboard",
                "Whiteboard",
                "A board for plans and diagrams. Teams agree faster when they can draw.",
                FurnitureCategory.Other,
                150,
                64,
                22,
                new StatBonus(OfficeStat.Teamwork, 10)),
            new FurnitureItem(
                "server_rack",
                "Server rack",
                "Your own servers for builds and tests. Projects ship faster.",
                FurnitureCategory.Other,
                900,
                32,
                32,
                new StatBonus(OfficeStat.WorkSpeed, 15)),
            new FurnitureItem(
                "printer",
                "Printer",
                "Prints contracts, specs and memes. Saves a little time every day.",
                FurnitureCategory.Other,
                140,
                32,
                28,
                new StatBonus(OfficeStat.WorkSpeed, 3)),
            new FurnitureItem(
                "filing_cabinet",
                "Filing cabinet",
                "Keeps documents in order. Less chaos, smoother teamwork.",
                FurnitureCategory.Storage,
                100,
                24,
                26,
                new StatBonus(OfficeStat.Teamwork, 5))
                .Variant("filing_cabinet", "Filing cabinet", "Steel", "#7c8aa3"),
            new FurnitureItem(
                "vending_machine",
                "Vending machine",
                "Snacks and soda at any hour. A happy team is a productive team.",
                FurnitureCategory.Other,
                450,
                40,
                30,
                new StatBonus(OfficeStat.Mood, 10),
                new StatBonus(OfficeStat.Energy, 5)),
            new FurnitureItem(
                "beanbag",
                "Beanbag",
                "A cozy beanbag chair. Perfect for a quick rest or a brainstorm.",
                FurnitureCategory.Pouf,
                110,
                32,
                32,
                new StatBonus(OfficeStat.Rest, 5),
                new StatBonus(OfficeStat.Mood, 5))
                .Variant("beanbag", "Beanbag", "Purple", "#7b55c7"),
            new FurnitureItem(
                "floor_lamp",
                "Floor lamp",
                "Warm light for late evenings. Eyes get less tired.",
                FurnitureCategory.Lamp,
                70,
                32,
                32,
                new StatBonus(OfficeStat.Comfort, 5))
                .Variant("floor_lamp", "Floor lamp", "Cream", "#f2d28a")
        };

        public static readonly IReadOnlyList<FurnitureItem> All = Base
            .Concat(FurnitureVariants.All)
            .OrderBy(item => item.Category)
            .ToArray();
    }
}
