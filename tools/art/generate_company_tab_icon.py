from pathlib import Path

from PIL import Image

ICON_PATH = Path(__file__).resolve().parents[2] / "PocketCompany" / "Assets" / "Resources" / "UI" / "Icons" / "tab_company.png"
SIZE = 32

OUTLINE = "#24182b"
WALL = "#7c8aa3"
WALL_LIGHT = "#a9b6cc"
WALL_SHADE = "#5d6a82"
WINDOW = "#7fb2ff"
WINDOW_LIT = "#f2d28a"
DOOR = "#8a5a32"
ROOF = "#d2504a"
GEAR = "#f2d28a"
GEAR_SHADE = "#c79a52"
GEAR_HOLE = "#24182b"


def hex_color(value):
    value = value.lstrip("#")
    return tuple(int(value[i:i + 2], 16) for i in (0, 2, 4)) + (255,)


class Canvas:
    def __init__(self):
        self.pixels = [[None] * SIZE for _ in range(SIZE)]

    def rect(self, x0, y0, x1, y1, value):
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                self.pixels[y][x] = value

    def disc(self, cx, cy, radius, value):
        for y in range(SIZE):
            for x in range(SIZE):
                if (x - cx) ** 2 + (y - cy) ** 2 <= radius * radius:
                    self.pixels[y][x] = value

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

    def save(self, path):
        image = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
        for y in range(SIZE):
            for x in range(SIZE):
                if self.pixels[y][x] is not None:
                    image.putpixel((x, y), hex_color(self.pixels[y][x]))
        image.save(path)


def draw_building(c):
    c.rect(6, 4, 19, 4, ROOF)
    c.rect(6, 5, 19, 27, WALL)
    c.rect(6, 5, 7, 27, WALL_LIGHT)
    c.rect(18, 5, 19, 27, WALL_SHADE)

    lit = {(0, 1), (2, 0), (1, 2), (0, 3)}
    for row in range(4):
        for col in range(3):
            x = 9 + col * 3
            y = 7 + row * 4
            c.rect(x, y, x + 1, y + 2, WINDOW_LIT if (col, row) in lit else WINDOW)

    c.rect(11, 24, 14, 27, DOOR)
    c.rect(13, 25, 13, 25, WINDOW_LIT)


def draw_gear(c):
    cx, cy = 23, 23
    for dx, dy in ((0, -6), (0, 6), (-6, 0), (6, 0), (-4, -4), (4, -4), (-4, 4), (4, 4)):
        c.rect(cx + dx - 1, cy + dy - 1, cx + dx + 1, cy + dy + 1, GEAR_SHADE)
    c.disc(cx, cy, 5, GEAR)
    c.disc(cx + 1, cy + 1, 4, GEAR_SHADE)
    c.disc(cx, cy, 4, GEAR)
    c.disc(cx, cy, 2, GEAR_HOLE)


def draw():
    c = Canvas()
    draw_building(c)
    c.outline()
    draw_gear(c)
    c.outline()
    c.save(ICON_PATH)
    print(f"saved {ICON_PATH}")


if __name__ == "__main__":
    draw()
