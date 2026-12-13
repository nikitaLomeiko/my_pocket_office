using System.Collections.Generic;

namespace PocketCompany.Business
{
    public static class RoomFinishCatalog
    {
        public static readonly IReadOnlyList<RoomFinish> Wallpapers = new[]
        {
            new RoomFinish("brick", "Red brick", "Classic garage brick. Rough, honest and free.", RoomFinishKind.Wallpaper, 0),
            new RoomFinish("concrete_wall", "Bare concrete", "Gray concrete walls. Minimal and a bit industrial.", RoomFinishKind.Wallpaper, 150),
            new RoomFinish("white_plain", "Clean white", "Simple white walls. The room looks bigger and brighter.", RoomFinishKind.Wallpaper, 200),
            new RoomFinish("warm_panels", "Warm panels", "Sunny yellow walls with wooden panels below.", RoomFinishKind.Wallpaper, 300),
            new RoomFinish("sage_panels", "Sage panels", "Cream walls with calm green panels. Very cozy.", RoomFinishKind.Wallpaper, 300),
            new RoomFinish("pink_soft", "Soft pink", "Soft pink walls with light panels.", RoomFinishKind.Wallpaper, 250),
            new RoomFinish("sunny_stripe", "Sunny stripe", "Bright yellow walls with a red stripe.", RoomFinishKind.Wallpaper, 250),
            new RoomFinish("sky_blue", "Sky blue", "Light blue walls with a white stripe. Fresh like morning.", RoomFinishKind.Wallpaper, 250),
            new RoomFinish("mint", "Mint", "Mint green walls. Calm and fresh.", RoomFinishKind.Wallpaper, 200),
            new RoomFinish("teal_panels", "Teal panels", "Deep teal walls with tall panels. Serious and calm.", RoomFinishKind.Wallpaper, 350),
            new RoomFinish("dark_wood", "Dark wood", "Dark wooden panels. Looks like a CEO office.", RoomFinishKind.Wallpaper, 450),
            new RoomFinish("neon_purple", "Neon purple", "Purple walls with a neon green stripe. Gamers approve.", RoomFinishKind.Wallpaper, 400),
            new RoomFinish("server_dark", "Server dark", "Dark walls with glowing lines. Feels like a data center.", RoomFinishKind.Wallpaper, 400)
        };

        public static readonly IReadOnlyList<RoomFinish> Floors = new[]
        {
            new RoomFinish("concrete", "Concrete", "A plain concrete floor. Garage style.", RoomFinishKind.Floor, 0),
            new RoomFinish("oak", "Oak parquet", "Warm oak parquet. A classic office floor.", RoomFinishKind.Floor, 300),
            new RoomFinish("light_wood", "Light wood", "Light wooden boards. Bright and calm.", RoomFinishKind.Floor, 300),
            new RoomFinish("dark_wood_floor", "Dark wood", "Dark wooden boards. Elegant and serious.", RoomFinishKind.Floor, 350),
            new RoomFinish("blue_carpet", "Blue carpet", "A soft blue carpet. Quiet steps, quiet minds.", RoomFinishKind.Floor, 250),
            new RoomFinish("red_carpet", "Red carpet", "A rich red carpet. Feel like a star.", RoomFinishKind.Floor, 400),
            new RoomFinish("green_carpet", "Green carpet", "A green carpet. Like a lawn, but indoors.", RoomFinishKind.Floor, 250),
            new RoomFinish("checker", "Checker tiles", "Cream checker tiles. Kitchen vibes.", RoomFinishKind.Floor, 300),
            new RoomFinish("bw_checker", "Black and white", "Bold black and white tiles.", RoomFinishKind.Floor, 350),
            new RoomFinish("metal", "Metal plates", "Riveted metal plates. Server room style.", RoomFinishKind.Floor, 350),
            new RoomFinish("neon_tiles", "Neon tiles", "Dark tiles with a glowing grid.", RoomFinishKind.Floor, 400)
        };

        public static RoomFinish DefaultWallpaper => Wallpapers[0];

        public static RoomFinish DefaultFloor => Floors[0];
    }
}
