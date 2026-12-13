from pathlib import Path

from PIL import Image

ICON_PATH = Path(__file__).resolve().parents[2] / "PocketCompany" / "Assets" / "Resources" / "UI" / "Icons" / "tab_projects.png"
SIZE = 32

OUTLINE = "#24182b"
FOLDER_BACK = "#d9b46a"
FOLDER_FRONT = "#f2d28a"
FOLDER_LIGHT = "#fbe7b5"
FOLDER_SHADE = "#c79a52"
PAPER = "#f4f4f4"
PAPER_SHADE = "#d9dce3"
BAR_BLUE = "#3b6fd1"
BAR_SKY = "#7fb2ff"
BAR_GREEN = "#3aa66a"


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


def draw():
    c = Canvas()

    c.rect(5, 8, 13, 10, FOLDER_BACK)
    c.rect(5, 10, 26, 25, FOLDER_BACK)

    c.rect(8, 5, 23, 17, OUTLINE)
    c.rect(9, 6, 22, 17, PAPER)
    c.rect(9, 16, 22, 17, PAPER_SHADE)
    c.rect(11, 12, 12, 15, BAR_SKY)
    c.rect(14, 10, 15, 15, BAR_BLUE)
    c.rect(17, 8, 18, 15, BAR_GREEN)
    c.rect(20, 8, 20, 8, BAR_GREEN)

    c.rect(4, 15, 27, 15, OUTLINE)
    c.rect(4, 16, 27, 26, FOLDER_FRONT)
    c.rect(4, 16, 27, 16, FOLDER_LIGHT)
    c.rect(4, 25, 27, 26, FOLDER_SHADE)
    c.rect(25, 17, 27, 24, FOLDER_BACK)

    c.rect(11, 18, 20, 23, OUTLINE)
    c.rect(12, 19, 19, 22, BAR_BLUE)
    c.rect(12, 19, 19, 19, BAR_SKY)
    c.rect(13, 21, 18, 21, PAPER)

    c.outline()
    c.save(ICON_PATH)
    print(f"saved {ICON_PATH}")


if __name__ == "__main__":
    draw()
