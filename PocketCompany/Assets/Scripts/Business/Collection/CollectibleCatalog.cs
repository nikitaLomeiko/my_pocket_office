using System.Collections.Generic;

namespace PocketCompany.Business.Collection
{
    public static class CollectibleCatalog
    {
        public static readonly IReadOnlyList<Collectible> All = new[]
        {
            new Collectible("golden_keyboard", "Golden keyboard", "Every key is real gold. Typing is slow, but it shines.", 5000),
            new Collectible("vintage_computer", "Vintage computer", "One of the first home computers. Still boots, takes ten minutes.", 8000),
            new Collectible("signed_floppy", "Signed floppy disk", "A floppy signed by a legendary game designer.", 12000),
            new Collectible("startup_trophy", "Startup trophy", "A golden cup from the biggest startup contest.", 18000),
            new Collectible("robot_butler", "Robot butler", "Brings coffee to the boss. Sometimes to the wrong boss.", 25000),
            new Collectible("arcade_cabinet", "Rare arcade cabinet", "Only twelve were ever made. High score is still yours.", 35000),
            new Collectible("diamond_mouse", "Diamond mouse", "A computer mouse cut from one huge diamond.", 50000),
            new Collectible("pixel_painting", "Pixel masterpiece", "A famous painting made of exactly 4096 pixels.", 70000),
            new Collectible("rock_guitar", "Rock star guitar", "Played on stage by a real rock legend.", 90000),
            new Collectible("superbike", "Superbike", "A loud orange bike for the ride to the office.", 120000),
            new Collectible("sports_car", "Sports car", "Red, fast and impossible to park near the office.", 160000),
            new Collectible("gold_bars", "Gold bars", "A small pile of gold. Just in case.", 220000),
            new Collectible("dino_skeleton", "Dinosaur skeleton", "A real fossil for the office lobby.", 300000),
            new Collectible("yacht", "Yacht", "For team retreats on the open sea.", 400000),
            new Collectible("helicopter", "Helicopter", "Skip the traffic. Land on the roof.", 600000),
            new Collectible("private_jet", "Private jet", "Fly to any client meeting in the world.", 800000),
            new Collectible("royal_crown", "Royal crown", "Bought at an auction. Fits perfectly.", 1000000),
            new Collectible("space_ticket", "Ticket to space", "A seat on the next rocket around the Moon.", 1200000),
            new Collectible("mansion", "Mansion", "A huge house with a home office in every room.", 1500000),
            new Collectible("private_island", "Private island", "Palm trees, sand and the best Wi-Fi in the ocean.", 2000000)
        };
    }
}
