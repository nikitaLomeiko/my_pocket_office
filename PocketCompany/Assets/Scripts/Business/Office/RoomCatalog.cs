using System.Collections.Generic;

namespace PocketCompany.Business
{
    public static class RoomCatalog
    {
        public const string StartingRoomId = "garage";

        public static readonly IReadOnlyList<RoomItem> All = new[]
        {
            new RoomItem(
                "garage",
                "Room",
                "An empty room with brick walls and a concrete floor. Make it yours with wallpaper and floors from the Decor shop.",
                7,
                1500)
        };
    }
}
