import math
from pathlib import Path

from PIL import Image

from generate_ui_icons import (
    BLUE, BLUE_DARK, CREAM, CREAM_DARK, GOLD, GOLD_DARK, GOLD_LIGHT, GRAY, GRAY_DARK, GRAY_LIGHT, GREEN, GREEN_DARK,
    GREEN_LIGHT, LEATHER, LEATHER_DARK, OUTLINE, PURPLE, PURPLE_DARK, RED, RED_DARK, SKY, UI_DIR, WHITE, Grid, color,
)

OUT = UI_DIR / "Shop" / "Collection"
TEMPLATE = Path(__file__).resolve().parent / "assets" / "furniture_card_template.png"
BLACK = color("#2a2a32")
DIAMOND = color("#bff3ff")
DIAMOND_DARK = color("#6fc6e0")
ORANGE = color("#e8893a")
PINK = color("#f5a0c0")
SAND = color("#f2d38a")
SEA = color("#3a8fd1")
BONE = color("#efe6cf")


def golden_keyboard(g):
    g.rect(4, 22, 43, 35, GOLD_DARK)
    g.rect(5, 21, 42, 33, GOLD)
    for row, y in enumerate((23, 27, 31)):
        for x in range(7 + row, 40, 4):
            g.rect(x, y, x + 2, y + 2, GOLD_LIGHT)
    g.rect(14, 31, 32, 33, GOLD_LIGHT)
    g.disc(40, 14, 2, WHITE)
    g.rect(36, 14, 44, 14, WHITE)
    g.rect(40, 10, 40, 18, WHITE)


def vintage_computer(g):
    g.rect(8, 8, 39, 33, CREAM_DARK)
    g.rect(9, 9, 38, 31, CREAM)
    g.rect(13, 12, 34, 27, GREEN_DARK)
    for y in (15, 19, 23):
        g.rect(15, y, 15 + (y * 3) % 17, y, GREEN_LIGHT)
    g.rect(28, 29, 35, 30, GRAY)
    g.rect(6, 35, 41, 41, CREAM_DARK)
    for x in range(8, 40, 3):
        g.rect(x, 37, x + 1, 38, GRAY_LIGHT)


def signed_floppy(g):
    g.rect(9, 7, 38, 40, BLUE_DARK)
    g.rect(10, 8, 37, 39, BLUE)
    g.rect(15, 8, 32, 18, GRAY_LIGHT)
    g.rect(26, 10, 29, 16, GRAY_DARK)
    g.rect(13, 23, 34, 37, WHITE)
    g.line(15, 32, 19, 27, RED, 1)
    g.line(19, 27, 22, 33, RED, 1)
    g.line(22, 33, 27, 28, RED, 1)
    g.line(27, 28, 32, 31, RED, 1)


def startup_trophy(g):
    g.rect(14, 8, 33, 12, GOLD)
    for y in range(12, 24):
        half = 10 - (y - 12) // 2
        g.rect(24 - half, y, 23 + half, y, GOLD)
    g.rect(7, 9, 14, 11, GOLD_DARK)
    g.rect(7, 9, 9, 18, GOLD_DARK)
    g.rect(7, 17, 16, 19, GOLD_DARK)
    g.rect(33, 9, 40, 11, GOLD_DARK)
    g.rect(38, 9, 40, 18, GOLD_DARK)
    g.rect(31, 17, 40, 19, GOLD_DARK)
    g.rect(21, 24, 26, 31, GOLD_DARK)
    g.rect(14, 32, 33, 35, LEATHER)
    g.rect(12, 36, 35, 41, LEATHER_DARK)
    g.rect(20, 37, 27, 39, GOLD_LIGHT)
    g.disc(24, 16, 3, GOLD_LIGHT)


def robot_butler(g):
    g.rect(16, 4, 31, 16, GRAY_LIGHT)
    g.rect(19, 8, 21, 10, SKY)
    g.rect(26, 8, 28, 10, SKY)
    g.rect(21, 13, 26, 14, GRAY_DARK)
    g.rect(23, 1, 24, 4, GRAY)
    g.rect(14, 18, 33, 34, GRAY)
    g.rect(20, 18, 27, 24, WHITE)
    g.rect(22, 19, 25, 21, BLACK)
    g.rect(8, 18, 12, 30, GRAY_LIGHT)
    g.rect(35, 18, 39, 26, GRAY_LIGHT)
    g.rect(34, 26, 45, 27, GRAY_DARK)
    g.disc(40, 23, 3, RED)
    g.rect(16, 35, 21, 43, GRAY_DARK)
    g.rect(26, 35, 31, 43, GRAY_DARK)


def arcade_cabinet(g):
    g.rect(12, 3, 35, 44, PURPLE_DARK)
    g.rect(13, 4, 34, 9, PINK)
    g.rect(15, 12, 32, 25, BLACK)
    g.rect(17, 14, 19, 16, GREEN_LIGHT)
    g.rect(27, 19, 29, 21, RED)
    g.rect(22, 16, 24, 18, GOLD)
    g.rect(11, 27, 36, 31, PURPLE)
    g.rect(16, 26, 17, 29, RED)
    g.disc(16, 26, 1, RED)
    g.disc(26, 28, 1, SKY)
    g.disc(30, 28, 1, GOLD)
    g.rect(20, 36, 27, 39, GOLD_DARK)


def diamond_mouse(g):
    g.rrect(13, 10, 34, 40, 9, DIAMOND)
    g.rect(23, 10, 24, 22, DIAMOND_DARK)
    g.rect(14, 22, 33, 22, DIAMOND_DARK)
    g.line(16, 26, 31, 38, WHITE, 1)
    g.line(30, 26, 18, 37, DIAMOND_DARK, 1)
    g.line(23, 9, 23, 3, GRAY, 1)
    g.line(23, 3, 30, 1, GRAY, 1)
    g.put(8, 14, WHITE)
    g.put(39, 9, WHITE)
    g.put(40, 30, WHITE)


def pixel_painting(g):
    g.rect(4, 6, 43, 39, GOLD_DARK)
    g.rect(6, 8, 41, 37, GOLD)
    g.rect(8, 10, 39, 35, SKY)
    g.disc(32, 16, 3, GOLD_LIGHT)
    for x in range(8, 40):
        h = 26 - int(6 * abs(math.sin(x / 5)))
        g.rect(x, h, x, 35, GREEN)
    g.rect(8, 31, 39, 35, GREEN_DARK)
    g.rect(17, 24, 22, 30, RED)
    g.rect(16, 22, 23, 23, RED_DARK)


def rock_guitar(g):
    g.line(28, 4, 21, 26, LEATHER_DARK, 3)
    g.rect(26, 1, 31, 6, BLACK)
    g.disc(17, 33, 8, RED)
    g.disc(24, 26, 6, RED)
    g.disc(17, 33, 2, BLACK)
    g.rect(13, 36, 21, 37, GRAY_LIGHT)
    g.line(27, 6, 18, 33, GRAY_LIGHT, 1)


def superbike(g):
    g.disc(10, 33, 7, BLACK)
    g.disc(37, 33, 7, BLACK)
    g.disc(10, 33, 3, GRAY)
    g.disc(37, 33, 3, GRAY)
    g.rect(14, 24, 32, 30, ORANGE)
    g.line(14, 24, 24, 18, ORANGE, 3)
    g.line(32, 26, 38, 18, GRAY_DARK, 2)
    g.rect(35, 15, 41, 17, BLACK)
    g.rect(18, 21, 27, 23, BLACK)
    g.rect(20, 28, 28, 31, GRAY)


def sports_car(g):
    g.rect(3, 25, 44, 33, RED)
    for y in range(17, 25):
        inset = (25 - y)
        g.rect(12 + inset, y, 32 - inset // 2, y, RED)
    g.rect(16, 19, 29, 24, SKY)
    g.rect(22, 19, 23, 24, RED_DARK)
    g.disc(11, 34, 5, BLACK)
    g.disc(36, 34, 5, BLACK)
    g.disc(11, 34, 2, GRAY_LIGHT)
    g.disc(36, 34, 2, GRAY_LIGHT)
    g.rect(41, 26, 44, 28, GOLD_LIGHT)


def gold_bars(g):
    def bar(x, y):
        g.rect(x, y, x + 15, y + 6, GOLD_DARK)
        g.rect(x + 2, y - 2, x + 13, y, GOLD_LIGHT)
        g.rect(x + 1, y, x + 14, y + 5, GOLD)
    bar(6, 34)
    bar(24, 34)
    bar(15, 26)
    bar(15, 18)
    g.put(38, 14, WHITE)
    g.rect(37, 14, 39, 14, WHITE)
    g.rect(38, 13, 38, 15, WHITE)


def dino_skeleton(g):
    g.line(8, 34, 18, 22, BONE, 2)
    g.line(18, 22, 30, 22, BONE, 3)
    g.line(30, 22, 36, 12, BONE, 2)
    g.rect(34, 8, 43, 13, BONE)
    g.put(39, 10, BLACK)
    for x in range(19, 30, 3):
        g.line(x, 22, x, 28, BONE, 1)
    g.line(21, 24, 19, 38, BONE, 2)
    g.line(28, 24, 30, 38, BONE, 2)
    g.rect(4, 39, 43, 42, LEATHER_DARK)


def yacht(g):
    for y in range(28, 36):
        inset = (y - 28)
        g.rect(4 + inset, y, 43 - inset // 2, y, WHITE)
    g.rect(4, 28, 43, 29, GRAY_LIGHT)
    g.rect(14, 22, 34, 27, WHITE)
    g.rect(16, 23, 32, 25, BLUE)
    g.rect(20, 17, 30, 21, WHITE)
    g.rect(24, 6, 25, 16, GRAY)
    g.rect(2, 37, 45, 40, SEA)
    g.rect(6, 37, 12, 37, SKY)
    g.rect(30, 39, 38, 39, SKY)


def helicopter(g):
    g.rect(4, 8, 43, 9, GRAY_DARK)
    g.rect(23, 9, 24, 14, GRAY_DARK)
    g.rrect(12, 14, 32, 30, 6, BLUE)
    g.rrect(14, 16, 24, 24, 3, SKY)
    g.rect(32, 19, 44, 22, BLUE_DARK)
    g.rect(42, 15, 44, 24, GRAY_DARK)
    g.rect(14, 33, 32, 34, GRAY_DARK)
    g.rect(17, 30, 18, 33, GRAY_DARK)
    g.rect(27, 30, 28, 33, GRAY_DARK)


def private_jet(g):
    g.rrect(4, 20, 42, 28, 4, WHITE)
    g.rect(38, 21, 44, 26, GRAY_LIGHT)
    for x in range(12, 34, 4):
        g.rect(x, 22, x + 1, 23, SKY)
    g.line(18, 27, 26, 38, GRAY, 3)
    g.line(18, 21, 24, 12, GRAY, 2)
    g.line(6, 20, 3, 12, GOLD, 3)
    g.rect(4, 25, 30, 25, GOLD)


def royal_crown(g):
    g.rect(8, 26, 39, 36, GOLD)
    for i, x in enumerate((8, 16, 24, 32, 39)):
        top = 10 if i % 2 == 0 else 16
        g.line(x, 26, x, top, GOLD, 3)
        g.disc(x, top - 1, 2, GOLD_LIGHT)
    g.rect(8, 33, 39, 36, GOLD_DARK)
    g.disc(16, 30, 2, RED)
    g.disc(24, 30, 2, BLUE)
    g.disc(32, 30, 2, GREEN)


def space_ticket(g):
    g.rect(4, 14, 43, 35, GOLD)
    g.rect(6, 16, 41, 33, CREAM)
    g.rect(31, 16, 31, 33, GOLD_DARK)
    g.line(10, 30, 22, 20, GRAY, 3)
    g.rect(21, 18, 24, 21, RED)
    g.line(9, 32, 12, 29, ORANGE, 2)
    for x in (34, 37, 39):
        g.rect(x, 20, x, 29, BLACK)
    g.put(26, 30, GOLD_DARK)
    g.put(14, 19, GOLD_DARK)


def mansion(g):
    g.rect(5, 20, 42, 41, CREAM)
    for y in range(8, 20):
        inset = (y - 8) * 2
        g.rect(23 - inset, y, 24 + inset, y, RED_DARK)
    g.rect(5, 18, 42, 20, RED_DARK)
    for x in (9, 17, 28, 36):
        g.rect(x, 24, x + 3, 29, SKY)
        g.rect(x, 33, x + 3, 38, SKY)
    g.rect(21, 31, 26, 41, LEATHER_DARK)
    for x in (7, 40):
        g.rect(x, 20, x, 41, WHITE)


def private_island(g):
    g.rect(1, 32, 46, 44, SEA)
    g.rrect(8, 28, 39, 38, 5, SAND)
    g.rect(2, 34, 8, 34, SKY)
    g.rect(38, 40, 45, 40, SKY)
    g.line(24, 30, 28, 12, LEATHER, 2)
    for dx, dy in ((-9, -1), (9, 2), (-6, 5), (7, -4), (0, -5)):
        g.line(28, 12, 28 + dx, 12 + dy, GREEN, 2)
    g.disc(26, 14, 1, LEATHER_DARK)
    g.disc(30, 15, 1, LEATHER_DARK)
    g.rect(13, 30, 16, 31, PINK)


ITEMS = [
    ("golden_keyboard", golden_keyboard),
    ("vintage_computer", vintage_computer),
    ("signed_floppy", signed_floppy),
    ("startup_trophy", startup_trophy),
    ("robot_butler", robot_butler),
    ("arcade_cabinet", arcade_cabinet),
    ("diamond_mouse", diamond_mouse),
    ("pixel_painting", pixel_painting),
    ("rock_guitar", rock_guitar),
    ("superbike", superbike),
    ("sports_car", sports_car),
    ("gold_bars", gold_bars),
    ("dino_skeleton", dino_skeleton),
    ("yacht", yacht),
    ("helicopter", helicopter),
    ("private_jet", private_jet),
    ("royal_crown", royal_crown),
    ("space_ticket", space_ticket),
    ("mansion", mansion),
    ("private_island", private_island),
]


def sprite(draw):
    g = Grid()
    draw(g)
    g.bevel()
    g.outline()
    return g.to_image()


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    sheet = Image.new("RGBA", (64 * 10, 64 * 2), (60, 50, 80, 255))
    for index, (name, draw) in enumerate(ITEMS):
        art = sprite(draw)
        bounds = art.getbbox()
        art = art.crop(bounds)
        card = Image.open(TEMPLATE).convert("RGBA")
        scale = min(1.0, 44 / art.width, 44 / art.height)
        small = art if scale >= 1 else art.resize((max(1, round(art.width * scale)), max(1, round(art.height * scale))), Image.NEAREST)
        card.alpha_composite(small, ((64 - small.width) // 2, 52 - small.height))
        card.save(OUT / f"{name}_card.png")
        big = art.resize((art.width * 2, art.height * 2), Image.NEAREST)
        big.save(OUT / f"{name}.png")
        sheet.alpha_composite(card, ((index % 10) * 64, (index // 10) * 64))
    sheet.resize((sheet.width * 2, sheet.height * 2), Image.NEAREST).save(Path(__file__).resolve().parents[1] / "econ_sim" / "out" / "collection.png")
    print("saved", len(ITEMS))


if __name__ == "__main__":
    main()
