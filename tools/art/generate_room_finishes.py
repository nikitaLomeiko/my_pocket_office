import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageChops

sys.path.insert(0, str(Path(__file__).resolve().parent / "furniture_pack_code"))

import rooms_v2_lib as lib  # noqa: E402
from iso import Layer, adj, col, outline  # noqa: E402
from rooms import (T, TH, PAD, floor_wood, floor_checker, floor_carpet, floor_concrete, floor_metal,  # noqa: E402
                   floor_tiles_grid, pat_brick, pat_server)
from generate_rooms_and_walls import card as room_card  # noqa: E402

RESOURCES = Path(__file__).resolve().parents[2] / "PocketCompany" / "Assets" / "Resources" / "UI"
OFFICE_ROOMS = RESOURCES / "Office" / "Rooms"
SHOP_DECOR = RESOURCES / "Shop" / "Decor"
SCRIPTS = Path(__file__).resolve().parents[2] / "PocketCompany" / "Assets" / "Scripts" / "Business" / "Office"

ROOM_SIZE = 7
FULL_WALL = 128
CUTAWAY_WALL = 16
SOURCE_SCALE = 2
SLAB_DEPTH = 10
ICON_SCALE = 0.42
ICON_SIZE = 2
ICON_WALL = 72


def brick(L, N, M, c, H):
    pat_brick(L, N, M, c, H)


def server(L, N, M, c, H):
    pat_server(L, N, M, c, H)


def panels(wood):
    return lambda L, N, M, c, H: lib.lower_panels(L, N, M, c, H, wood)


def stripe(color):
    return lambda L, N, M, c, H: lib.lower_stripe(L, N, M, c, H, color)


def full(L, N, M, c, H):
    lib.full_panels(L, N, M, c, H)


WALLPAPERS = [
    ('brick', 'Red brick', 'Classic garage brick. Rough, honest and free.', 0, '#b65a42', '#5a3a30', brick),
    ('concrete_wall', 'Bare concrete', 'Gray concrete walls. Minimal and a bit industrial.', 150, '#a8a8a4', '#5a5a58', None),
    ('white_plain', 'Clean white', 'Simple white walls. The room looks bigger and brighter.', 200, '#eef0f4', '#9aa0ab', None),
    ('warm_panels', 'Warm panels', 'Sunny yellow walls with wooden panels below.', 300, '#f2d28a', '#8a5a32', panels('#b07a48')),
    ('sage_panels', 'Sage panels', 'Cream walls with calm green panels. Very cozy.', 300, '#e8dcc8', '#6b4a2e', panels('#6b8f6e')),
    ('pink_soft', 'Soft pink', 'Soft pink walls with light panels.', 250, '#f2b8cc', '#8a4a64', panels('#e8e0e4')),
    ('sunny_stripe', 'Sunny stripe', 'Bright yellow walls with a red stripe.', 250, '#f2c84b', '#8a5a32', stripe('#d2504a')),
    ('sky_blue', 'Sky blue', 'Light blue walls with a white stripe. Fresh like morning.', 250, '#9cc8ea', '#3b5f8a', stripe('#f4f4f4')),
    ('mint', 'Mint', 'Mint green walls. Calm and fresh.', 200, '#a8e0c4', '#3a7a5a', None),
    ('teal_panels', 'Teal panels', 'Deep teal walls with tall panels. Serious and calm.', 350, '#3d8f8a', '#24323a', full),
    ('dark_wood', 'Dark wood', 'Dark wooden panels. Looks like a CEO office.', 450, '#6b4a2e', '#2a1a10', full),
    ('neon_purple', 'Neon purple', 'Purple walls with a neon green stripe. Gamers approve.', 400, '#7b55c7', '#24182b', stripe('#5ce08a')),
    ('server_dark', 'Server dark', 'Dark walls with glowing lines. Feels like a data center.', 400, '#3a3e4a', '#1a1c22', server),
]

FLOORS = [
    ('concrete', 'Concrete', 'A plain concrete floor. Garage style.', 0, '#7c7c78', floor_concrete),
    ('oak', 'Oak parquet', 'Warm oak parquet. A classic office floor.', 300,
     '#b07a48', lambda L, N, M: floor_wood(L, N, M, '#c99460', '#b07a48')),
    ('light_wood', 'Light wood', 'Light wooden boards. Bright and calm.', 300,
     '#b07a48', lambda L, N, M: floor_wood(L, N, M, '#d9b07a', '#c49660')),
    ('dark_wood_floor', 'Dark wood', 'Dark wooden boards. Elegant and serious.', 350,
     '#4f3420', lambda L, N, M: floor_wood(L, N, M, '#7a5232', '#5e3d24')),
    ('blue_carpet', 'Blue carpet', 'A soft blue carpet. Quiet steps, quiet minds.', 250,
     '#4a4a56', lambda L, N, M: floor_carpet(L, N, M, '#5d6b85', '#6a7893')),
    ('red_carpet', 'Red carpet', 'A rich red carpet. Feel like a star.', 400,
     '#5a3a22', lambda L, N, M: floor_carpet(L, N, M, '#8a2f35', '#9a3a40')),
    ('green_carpet', 'Green carpet', 'A green carpet. Like a lawn, but indoors.', 250,
     '#3a4a3e', lambda L, N, M: floor_carpet(L, N, M, '#4f7a5a', '#5c8a68')),
    ('checker', 'Checker tiles', 'Cream checker tiles. Kitchen vibes.', 300,
     '#a8a090', lambda L, N, M: floor_checker(L, N, M, '#eae4d6', '#c9c1ae')),
    ('bw_checker', 'Black and white', 'Bold black and white tiles.', 350,
     '#5a5a60', lambda L, N, M: floor_checker(L, N, M, '#f4f4f4', '#4a4a54')),
    ('metal', 'Metal plates', 'Riveted metal plates. Server room style.', 350, '#3a3e4a', floor_metal),
    ('neon_tiles', 'Neon tiles', 'Dark tiles with a glowing grid.', 400,
     '#2a2d40', lambda L, N, M: floor_tiles_grid(L, N, M, '#3a3f5c', '#4a5070')),
]


def draw_floor(L, N, M, slab, pattern, detailed=True):
    L._box(-TH, -TH, N * T, M * T, -SLAB_DEPTH, 0, slab, top=adj(col(slab), 1.1), edge=False)
    if detailed:
        for a in range(-TH + 12, N * T, 12):
            L.line((a, M * T, -SLAB_DEPTH + 1), (a, M * T, -1), adj(col(slab), 0.85))
        for b in range(-TH + 12, M * T, 12):
            L.line((N * T, b, -SLAB_DEPTH + 1), (N * T, b, -1), adj(col(slab), 0.7))
    L.poly([(-TH, M * T, 0), (N * T, M * T, 0), (N * T, M * T, -2), (-TH, M * T, -2)], adj(col(slab), 1.25))
    L.poly([(N * T, -TH, 0), (N * T, M * T, 0), (N * T, M * T, -2), (N * T, -TH, -2)], adj(col(slab), 1.05))
    pattern(L, N, M)


def draw_walls(L, N, M, H, wall, base, finish):
    c = col(wall)
    L._box(-TH, -TH, N * T, 0, 0, H, c, top=adj(c, 1.25))
    L._box(-TH, 0, 0, M * T, 0, H, c, top=adj(c, 1.25))
    L._fb(0, 0, N * T, 0, 6, base)
    L._fa(0, 0, M * T, 0, 6, adj(col(base), 0.85))
    if finish:
        finish(L, N, M, c, H)
    lib.crown(L, N, M, c, H)


def canvas(height):
    n = m = ROOM_SIZE
    w = (n + m) * T + 2 * PAD + 2 * TH
    h = height + (n + m) * T // 2 + TH + 2 * PAD + 20
    return lambda: Layer(w, h, PAD + TH + m * T, PAD + height + TH)


def alpha(image):
    return np.array(image)[:, :, 3] > 0


def render_pair(height, wall, base, finish, slab, pattern):
    n = m = ROOM_SIZE
    new = canvas(height)
    both = new()
    draw_floor(both, n, m, slab, pattern)
    draw_walls(both, n, m, height, wall, base, finish)
    composite = outline(both.im)
    composite.alpha_composite(lib.ao(both, n, m))
    floor_layer = new()
    draw_floor(floor_layer, n, m, slab, pattern)
    walls_layer = new()
    draw_walls(walls_layer, n, m, height, wall, base, finish)
    outlined = outline(both.im)
    mask = alpha(walls_layer.im) | (alpha(outlined) & ~alpha(floor_layer.im))
    walls = np.array(outlined)
    walls[~mask] = 0
    walls_image = Image.fromarray(walls)
    walls_image.alpha_composite(lib.ao(both, n, m))
    x0, y0, x1, y1 = composite.getbbox()
    box = (max(0, x0 - 1), max(0, y0 - 1), min(composite.width, x1 + 1), min(composite.height, y1 + 1))
    return composite.crop(box), outline(floor_layer.im).crop(box), walls_image.crop(box)


def upscale(image):
    return image.resize((image.width * SOURCE_SCALE, image.height * SOURCE_SCALE), Image.NEAREST)


def icon(draw):
    n = m = ICON_SIZE
    s = ICON_SCALE
    w = int(((n + m) * T + 2 * TH + 16) * s) + 8
    h = int((ICON_WALL + (n + m) * T / 2 + TH + 24) * s) + 8
    layer = lib.SL(w, h, 4 + (TH + m * T + 4) * s, 4 + (ICON_WALL + TH + 4) * s, s)
    draw(layer, n, m)
    return outline(layer.im).crop(outline(layer.im).getbbox())


def wallpaper_icon(wall, base, finish):
    def draw(L, n, m):
        draw_floor(L, n, m, '#9a9a96', lambda L2, N, M: L2.poly([(0, 0, 0), (N * T, 0, 0), (N * T, M * T, 0), (0, M * T, 0)], '#c9c1ae'), False)
        draw_walls(L, n, m, ICON_WALL, wall, base, finish)
    return icon(draw)


def floor_icon(slab, pattern):
    def draw(L, n, m):
        draw_floor(L, n, m, slab, pattern, False)
        draw_walls(L, n, m, CUTAWAY_WALL, '#d9dce3', '#9aa0ab', None)
    return icon(draw)


def verify_garage():
    composite, floor, walls = render_pair(FULL_WALL, '#b65a42', '#5a3a30', brick, '#7c7c78', floor_concrete)
    existing = Image.open(RESOURCES / "Office" / "Rooms" / "garage_walls.png").convert("RGBA")
    if upscale(composite).size != existing.size or ImageChops.difference(upscale(composite), existing).getbbox() is not None:
        sys.exit("layered garage does not match the existing garage room image")
    stacked = floor.copy()
    stacked.alpha_composite(walls)
    differing = int(np.any(np.array(stacked) != np.array(composite), axis=-1).sum())
    print(f"garage verified, floor + walls differ from the baked image in {differing} px")


def csharp(text):
    return '"' + text.replace('"', '\\"') + '"'


def write_catalog():
    lines = [
        "using System.Collections.Generic;",
        "",
        "namespace PocketCompany.Business",
        "{",
        "    public static class RoomFinishCatalog",
        "    {",
        "        public static readonly IReadOnlyList<RoomFinish> Wallpapers = new[]",
        "        {",
    ]
    rows = [f"            new RoomFinish({csharp(i)}, {csharp(n)}, {csharp(d)}, RoomFinishKind.Wallpaper, {p})"
            for i, n, d, p, *_ in WALLPAPERS]
    lines.append(",\n".join(rows))
    lines += ["        };", "", "        public static readonly IReadOnlyList<RoomFinish> Floors = new[]", "        {"]
    rows = [f"            new RoomFinish({csharp(i)}, {csharp(n)}, {csharp(d)}, RoomFinishKind.Floor, {p})"
            for i, n, d, p, *_ in FLOORS]
    lines.append(",\n".join(rows))
    lines += [
        "        };",
        "",
        "        public static RoomFinish DefaultWallpaper => Wallpapers[0];",
        "",
        "        public static RoomFinish DefaultFloor => Floors[0];",
        "    }",
        "}",
        "",
    ]
    (SCRIPTS / "RoomFinishCatalog.cs").write_text("\n".join(lines))


def main():
    OFFICE_ROOMS.mkdir(parents=True, exist_ok=True)
    SHOP_DECOR.mkdir(parents=True, exist_ok=True)
    verify_garage()
    reference_floor = FLOORS[0]
    reference_wall = WALLPAPERS[0]
    for item_id, _, _, _, wall, base, finish in WALLPAPERS:
        for height, suffix, used_finish in ((FULL_WALL, "", finish), (CUTAWAY_WALL, "_cutaway", None)):
            _, _, walls = render_pair(height, wall, base, used_finish, reference_floor[4], reference_floor[5])
            upscale(walls).save(OFFICE_ROOMS / f"walls_{item_id}{suffix}.png")
        room_card(wallpaper_icon(wall, base, finish)).save(SHOP_DECOR / f"walls_{item_id}_card.png")
    for item_id, _, _, _, slab, pattern in FLOORS:
        for height, suffix in ((FULL_WALL, ""), (CUTAWAY_WALL, "_cutaway")):
            _, floor, _ = render_pair(height, reference_wall[4], reference_wall[5], None, slab, pattern)
            upscale(floor).save(OFFICE_ROOMS / f"floor_{item_id}{suffix}.png")
        room_card(floor_icon(slab, pattern)).save(SHOP_DECOR / f"floor_{item_id}_card.png")
    write_catalog()
    print(f"wallpapers: {len(WALLPAPERS)}, floors: {len(FLOORS)}")


if __name__ == "__main__":
    main()
