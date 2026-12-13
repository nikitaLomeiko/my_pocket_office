from PIL import Image

from generate_ui_icons import (
    BLUE, BLUE_DARK, CLEAR, GOLD, GOLD_DARK, GOLD_LIGHT, GRAY, GRAY_DARK, GREEN_LIGHT, ICON_DIR, LEATHER, LEATHER_DARK, OUTLINE, SKY, WHITE,
    color, mix, save,
)

SIZE = 32
UPSCALE = 2
SCREEN = color("#2a4f9a")
FRAME = color("#3a3e4a")
PINK = color("#e06a9a")


class Canvas:
    def __init__(self):
        self.pixels = [[CLEAR] * SIZE for _ in range(SIZE)]

    def rect(self, x0, y0, x1, y1, value):
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                if 0 <= x < SIZE and 0 <= y < SIZE:
                    self.pixels[y][x] = value

    def opaque(self, x, y):
        return 0 <= x < SIZE and 0 <= y < SIZE and self.pixels[y][x] != CLEAR

    def bevel(self, x0, y0, x1, y1):
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                base = self.pixels[y][x]
                if base == CLEAR:
                    continue
                if y == y0 or x == x0:
                    self.pixels[y][x] = mix(base, WHITE, 0.35)
                elif y == y1 or x == x1:
                    self.pixels[y][x] = mix(base, OUTLINE, 0.3)

    def outline(self):
        result = [row[:] for row in self.pixels]
        for y in range(SIZE):
            for x in range(SIZE):
                if self.pixels[y][x] == CLEAR and any(self.opaque(x + dx, y + dy) for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1))):
                    result[y][x] = OUTLINE
        self.pixels = result

    def image(self):
        image = Image.new("RGBA", (SIZE, SIZE), CLEAR)
        for y in range(SIZE):
            for x in range(SIZE):
                image.putpixel((x, y), self.pixels[y][x])
        return image.resize((SIZE * UPSCALE, SIZE * UPSCALE), Image.NEAREST)


def workplace():
    c = Canvas()
    c.rect(8, 2, 23, 14, FRAME)
    c.bevel(8, 2, 23, 14)
    c.rect(10, 4, 21, 12, SCREEN)
    c.rect(11, 5, 16, 5, GREEN_LIGHT)
    c.rect(12, 7, 19, 7, GOLD)
    c.rect(11, 9, 15, 9, SKY)
    c.rect(13, 11, 18, 11, PINK)
    c.rect(14, 15, 17, 16, FRAME)
    c.rect(2, 17, 29, 19, LEATHER)
    c.bevel(2, 17, 29, 19)
    c.rect(3, 20, 5, 29, LEATHER_DARK)
    c.rect(26, 20, 28, 29, LEATHER_DARK)
    c.rect(11, 18, 20, 25, BLUE)
    c.bevel(11, 18, 20, 25)
    c.pixels[18][11] = CLEAR
    c.pixels[18][20] = CLEAR
    c.rect(9, 25, 22, 26, BLUE_DARK)
    c.rect(15, 27, 16, 28, GRAY)
    c.rect(11, 29, 20, 29, GRAY_DARK)
    c.outline()
    return c.image()


def level_star():
    import math
    c = Canvas()
    center = (15.5, 16.5)
    points = []
    for k in range(10):
        radius = 15 if k % 2 == 0 else 6.5
        angle = -math.pi / 2 + k * math.pi / 5
        points.append((center[0] + radius * math.cos(angle), center[1] + radius * math.sin(angle)))

    def inside(x, y):
        hit = False
        for i in range(len(points)):
            x0, y0 = points[i]
            x1, y1 = points[i - 1]
            if (y0 > y) != (y1 > y) and x < (x1 - x0) * (y - y0) / (y1 - y0) + x0:
                hit = not hit
        return hit

    for y in range(SIZE):
        for x in range(SIZE):
            if inside(x + 0.5, y + 0.5):
                c.pixels[y][x] = GOLD
    for y in range(SIZE):
        for x in range(SIZE):
            if c.pixels[y][x] == CLEAR:
                continue
            if not c.opaque(x, y - 1) or not c.opaque(x - 1, y):
                c.pixels[y][x] = GOLD_LIGHT
            elif not c.opaque(x, y + 1) or not c.opaque(x + 1, y):
                c.pixels[y][x] = GOLD_DARK
    c.outline()
    return c.image()


if __name__ == "__main__":
    save(workplace(), ICON_DIR / "workplace.png")
    save(level_star(), ICON_DIR / "level_star.png")
