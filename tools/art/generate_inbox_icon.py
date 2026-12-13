from pathlib import Path

from PIL import Image

ICON_PATH = Path(__file__).resolve().parents[2] / "PocketCompany" / "Assets" / "Resources" / "UI" / "Icons" / "inbox.png"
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


PAPER = "#f4f4f4"
PAPER_SHADE = "#d9dce3"
FLAP = "#e6e8ee"
SEAL = "#d2504a"
SEAL_LIGHT = "#f07a6e"


def line(c, x0, y0, x1, y1, value):
    steps = max(abs(x1 - x0), abs(y1 - y0))
    for i in range(steps + 1):
        x = round(x0 + (x1 - x0) * i / steps)
        y = round(y0 + (y1 - y0) * i / steps)
        c.pixels[y][x] = value


def draw():
    c = Canvas()
    c.rect(3, 8, 28, 24, PAPER)
    c.rect(3, 22, 28, 24, PAPER_SHADE)
    for y in range(8, 17):
        inset = y - 8
        c.rect(3 + inset + 1, y, 28 - inset - 1, y, FLAP)
    line(c, 3, 8, 15, 17, OUTLINE)
    line(c, 28, 8, 16, 17, OUTLINE)
    line(c, 3, 24, 12, 15, PAPER_SHADE)
    line(c, 28, 24, 19, 15, PAPER_SHADE)
    c.disc(15, 17, 3, SEAL)
    c.rect(14, 16, 15, 16, SEAL_LIGHT)
    c.outline()
    c.save(ICON_PATH)
    print(f"saved {ICON_PATH}")


if __name__ == "__main__":
    draw()
