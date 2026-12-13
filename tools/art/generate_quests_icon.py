from pathlib import Path

from PIL import Image

ICON_PATH = Path(__file__).resolve().parents[2] / "PocketCompany" / "Assets" / "Resources" / "UI" / "Icons" / "quests.png"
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
BOARD = "#b07a48"
BOARD_DARK = "#8a5a32"
CLIP = "#9aa3b5"
CLIP_DARK = "#6c7280"
CHECK = "#3aa66a"
LINE = "#9aa3b5"
STAR = "#f2c84b"


def draw():
    c = Canvas()
    c.rect(6, 4, 25, 29, BOARD)
    c.rect(6, 28, 25, 29, BOARD_DARK)
    c.rect(8, 7, 23, 26, PAPER)
    c.rect(8, 25, 23, 26, PAPER_SHADE)
    c.rect(12, 2, 19, 6, CLIP)
    c.rect(12, 5, 19, 6, CLIP_DARK)
    for row, done in ((10, True), (15, True), (20, False)):
        c.rect(10, row, 12, row + 2, PAPER_SHADE)
        if done:
            c.pixels[row + 1][10] = CHECK
            c.pixels[row + 2][11] = CHECK
            c.pixels[row + 1][12] = CHECK
            c.pixels[row][13] = CHECK
        c.rect(15, row + 1, 21, row + 1, LINE)
    c.outline()
    c.save(ICON_PATH)
    print(f"saved {ICON_PATH}")


if __name__ == "__main__":
    draw()
