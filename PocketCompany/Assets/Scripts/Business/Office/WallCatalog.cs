using System.Collections.Generic;
using System.Linq;

namespace PocketCompany.Business
{
    public static class WallCatalog
    {
        public static readonly IReadOnlyList<WallItem> All = new[]
        {
            new WallItem("window_white", "White window", "A classic window with a white frame. Daylight lifts the mood.", 150, 64,
                new StatBonus(OfficeStat.Mood, 5)),
            new WallItem("window_dark", "Dark window", "A window in a dark modern frame. Fits neon and loft interiors.", 140, 64,
                new StatBonus(OfficeStat.Mood, 5)),
            new WallItem("window_grey", "Grey window", "A simple window in a grey metal frame. Cheap and practical.", 120, 64,
                new StatBonus(OfficeStat.Mood, 4)),
            new WallItem("window_panoramic", "Panoramic window", "A huge window with a city view. Clients and the team love it.", 600, 160,
                new StatBonus(OfficeStat.Mood, 10),
                new StatBonus(OfficeStat.Comfort, 5)),
            new WallItem("door_wood", "Wooden door", "A warm wooden door with a brass handle.", 200, 48,
                new StatBonus(OfficeStat.Comfort, 2)),
            new WallItem("door_dark", "Dark wood door", "A solid door in dark wood. Looks serious and calm.", 260, 48,
                new StatBonus(OfficeStat.Comfort, 3)),
            new WallItem("door_red", "Red door", "A bright red door in a white frame. Hard to miss.", 220, 48,
                new StatBonus(OfficeStat.Mood, 2)),
            new WallItem("door_glass", "Glass door", "A metal door with a glass panel. Open and friendly.", 320, 48,
                new StatBonus(OfficeStat.Teamwork, 3)),
            new WallItem("door_metal", "Metal door", "A plain steel door. Tough and cheap.", 180, 48,
                new StatBonus(OfficeStat.Comfort, 1)),
            new WallItem("door_black", "Black door", "A matte black door. Perfect for a game room.", 240, 48,
                new StatBonus(OfficeStat.Mood, 2))
        };

        private static readonly Dictionary<string, (string ItemId, WallSide Wall, int Cell)[]> Defaults = new()
        {
            ["garage"] = new[] { ("window_grey", WallSide.Back, 3), ("door_metal", WallSide.Left, 5) }
        };

        public static WallItem Find(string id)
        {
            return All.First(item => item.Id == id);
        }

        public static IEnumerable<(WallItem Item, WallSide Wall, int Cell)> DefaultsFor(RoomItem room)
        {
            return Defaults.TryGetValue(room.Id, out var defaults)
                ? defaults.Select(entry => (Find(entry.ItemId), entry.Wall, entry.Cell))
                : Enumerable.Empty<(WallItem, WallSide, int)>();
        }
    }
}
