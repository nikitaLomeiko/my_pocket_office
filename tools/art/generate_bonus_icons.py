from pathlib import Path

from PIL import Image

ICON_DIR = Path(__file__).resolve().parents[2] / "PocketCompany" / "Assets" / "Resources" / "UI" / "Icons"
SIZE = 48

OUTLINE = "#24182b"
GOLD = "#f2c14e"
GOLD_LIGHT = "#fbe7a1"
GOLD_SHADE = "#c98f2a"
GOLD_DARK = "#9a6a1c"
BILL = "#5fb86a"
BILL_LIGHT = "#9ad89f"
BILL_SHADE = "#3f8a4a"
BAND = "#d2504a"
BAND_LIGHT = "#f07a6e"
BAG = "#b9895a"
BAG_LIGHT = "#d9ad7c"
BAG_SHADE = "#8a5f38"
ROPE = "#6b4528"
SPARK = "#ffffff"


def hex_color(value):
    value = value.lstrip("#")
    return tuple(int(value[i:i + 2], 16) for i in (0, 2, 4)) + (255,)


class Canvas:
    def __init__(self):
        self.pixels = [[None] * SIZE for _ in range(SIZE)]

    def put(self, x, y, value):
        if 0 <= x < SIZE and 0 <= y < SIZE:
            self.pixels[y][x] = value

    def rect(self, x0, y0, x1, y1, value):
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                self.put(x, y, value)

    def ellipse(self, cx, cy, rx, ry, value):
        for y in range(SIZE):
            for x in range(SIZE):
                if ((x - cx) / rx) ** 2 + ((y - cy) / ry) ** 2 <= 1.0:
                    self.put(x, y, value)

    def outline(self):
        filled = [[self.pixels[y][x] is not None for x in range(SIZE)] for y in range(SIZE)]
        for y in range(SIZE):
            for x in range(SIZE):
                if filled[y][x]:
                    continue
                for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                    nx, ny = x + dx, y + dy
                    if 0 <= nx < SIZE and 0 <= ny < SIZE and filled[ny][nx] and self.pixels[ny][nx] != OUTLINE:
                        self.pixels[y][x] = OUTLINE
                        break

    def sparkle(self, x, y):
        self.put(x, y, SPARK)
        self.put(x - 1, y, SPARK)
        self.put(x + 1, y, SPARK)
        self.put(x, y - 1, SPARK)
        self.put(x, y + 1, SPARK)

    def save(self, name):
        image = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
        for y in range(SIZE):
            for x in range(SIZE):
                if self.pixels[y][x] is not None:
                    image.putpixel((x, y), hex_color(self.pixels[y][x]))
        path = ICON_DIR / name
        image.save(path)
        print(f"saved {path}")


def coin_layer(c, cx, y):
    c.ellipse(cx, y + 2, 9, 3, GOLD_SHADE)
    c.rect(cx - 9, y - 1, cx + 9, y + 2, GOLD_SHADE)
    c.ellipse(cx, y - 1, 9, 3, GOLD)
    c.ellipse(cx - 2, y - 2, 4, 1, GOLD_LIGHT)
    for x in range(cx - 8, cx + 9, 3):
        c.put(x, y + 2, GOLD_DARK)


def draw_small():
    c = Canvas()
    for index, y in enumerate((36, 31, 26, 21)):
        coin_layer(c, 24 + (1 if index % 2 else 0), y)
    c.outline()
    c.sparkle(36, 12)
    c.save("bonus_small.png")


def bill(c, x0, y0, x1, y1):
    c.rect(x0, y0, x1, y1, BILL)
    c.rect(x0, y0, x1, y0, BILL_LIGHT)
    c.rect(x0, y1, x1, y1, BILL_SHADE)
    c.rect(x0 + 2, y0 + 2, x1 - 2, y1 - 2, BILL_LIGHT)
    c.rect(x0 + 3, y0 + 3, x1 - 3, y1 - 3, BILL)
    cx = (x0 + x1) // 2
    cy = (y0 + y1) // 2
    c.ellipse(cx, cy, 3, 3, BILL_SHADE)
    c.rect(cx, cy - 2, cx, cy + 2, BILL_LIGHT)


def draw_medium():
    c = Canvas()
    for offset in (8, 4, 0):
        bill(c, 6 + offset // 2, 16 + offset, 41 + offset // 2, 32 + offset)
    c.rect(20, 16, 27, 40, BAND)
    c.rect(20, 16, 21, 40, BAND_LIGHT)
    c.outline()
    coin_layer(c, 38, 40)
    c.outline()
    c.sparkle(10, 10)
    c.save("bonus_medium.png")


def draw_large():
    c = Canvas()
    c.ellipse(24, 30, 15, 13, BAG)
    c.ellipse(20, 26, 7, 6, BAG_LIGHT)
    c.ellipse(28, 38, 10, 4, BAG_SHADE)
    c.rect(19, 10, 29, 16, BAG)
    c.rect(17, 7, 31, 10, BAG)
    c.rect(18, 15, 30, 17, ROPE)
    dollar = (
        "..X..",
        ".XXXX",
        "X.X..",
        "X.X..",
        ".XXX.",
        "..X.X",
        "..X.X",
        "XXXX.",
        "..X..",
    )
    for row, line in enumerate(dollar):
        for col, mark in enumerate(line):
            if mark == "X":
                c.rect(19 + col * 2, 21 + row * 2, 20 + col * 2, 22 + row * 2, GOLD)
    c.outline()
    coin_layer(c, 10, 41)
    coin_layer(c, 38, 42)
    c.outline()
    c.sparkle(39, 9)
    c.sparkle(8, 17)
    c.save("bonus_large.png")


if __name__ == "__main__":
    draw_small()
    draw_medium()
    draw_large()
