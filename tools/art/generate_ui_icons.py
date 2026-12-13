import math
from pathlib import Path

from PIL import Image, ImageDraw

RESOURCES = Path(__file__).resolve().parents[2] / "PocketCompany" / "Assets" / "Resources"
UI_DIR = RESOURCES / "UI"
ICON_DIR = UI_DIR / "Icons"

GRID = 48
SCALE = 1
CLEAR = (0, 0, 0, 0)


def color(hex_value):
    hex_value = hex_value.lstrip("#")
    return tuple(int(hex_value[i:i + 2], 16) for i in (0, 2, 4)) + (255,)


OUTLINE = color("#24182b")
WHITE = color("#ffffff")
SKIN = color("#f2c29b")
SKIN_DARK = color("#d99a74")
HAIR = color("#5a3a22")
HAIR_LIGHT = color("#8a6040")
BLUE = color("#3b6fd1")
BLUE_DARK = color("#2a4f9a")
PURPLE = color("#7b55c7")
PURPLE_DARK = color("#56398f")
GREEN = color("#3aa66a")
GREEN_LIGHT = color("#7fe0a0")
GREEN_DARK = color("#27774b")
GOLD = color("#f2c84b")
GOLD_DARK = color("#c99a26")
GOLD_LIGHT = color("#ffe58a")
LEATHER = color("#b07a4a")
LEATHER_DARK = color("#7a4f2e")
RED = color("#e04848")
RED_DARK = color("#a02c2c")
CREAM = color("#f4ead2")
CREAM_DARK = color("#d8c9a8")
SKY = color("#7fc8ec")
GRAY = color("#9aa3b5")
GRAY_LIGHT = color("#c9cfdc")
GRAY_DARK = color("#5b6478")


class Grid:
    def __init__(self):
        self.pixels = [[CLEAR] * GRID for _ in range(GRID)]

    def put(self, x, y, value):
        if 0 <= x < GRID and 0 <= y < GRID:
            self.pixels[y][x] = value

    def rect(self, x0, y0, x1, y1, value):
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                self.put(x, y, value)

    def rrect(self, x0, y0, x1, y1, radius, value):
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                cx = min(max(x, x0 + radius), x1 - radius)
                cy = min(max(y, y0 + radius), y1 - radius)
                if (x - cx) ** 2 + (y - cy) ** 2 <= radius * radius:
                    self.put(x, y, value)

    def disc(self, cx, cy, radius, value):
        for y in range(max(0, cy - radius - 1), min(GRID, cy + radius + 2)):
            for x in range(max(0, cx - radius - 1), min(GRID, cx + radius + 2)):
                if (x - cx) ** 2 + (y - cy) ** 2 <= radius * radius + radius * 0.5:
                    self.put(x, y, value)

    def line(self, x0, y0, x1, y1, value, width):
        steps = max(abs(x1 - x0), abs(y1 - y0), 1)
        half = width // 2
        for step in range(steps + 1):
            t = step / steps
            x = round(x0 + (x1 - x0) * t)
            y = round(y0 + (y1 - y0) * t)
            self.rect(x - half, y - half, x + half, y + half, value)

    def bevel(self):
        opaque = [[self.pixels[y][x] != CLEAR for x in range(GRID)] for y in range(GRID)]

        def is_free(x, y):
            return not (0 <= x < GRID and 0 <= y < GRID) or not opaque[y][x]

        shaded = [row[:] for row in self.pixels]
        for y in range(GRID):
            for x in range(GRID):
                if not opaque[y][x] or self.pixels[y][x] == OUTLINE:
                    continue
                base = self.pixels[y][x]
                if is_free(x, y - 1) or is_free(x - 1, y):
                    shaded[y][x] = mix(base, WHITE, 0.45)
                elif is_free(x, y + 1) or is_free(x + 1, y):
                    shaded[y][x] = mix(base, OUTLINE, 0.35)
        self.pixels = shaded

    def outline(self):
        opaque = [[self.pixels[y][x] != CLEAR for x in range(GRID)] for y in range(GRID)]
        for y in range(GRID):
            for x in range(GRID):
                if opaque[y][x]:
                    continue
                for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                    nx, ny = x + dx, y + dy
                    if 0 <= nx < GRID and 0 <= ny < GRID and opaque[ny][nx]:
                        self.pixels[y][x] = OUTLINE
                        break

    def to_image(self):
        image = Image.new("RGBA", (GRID, GRID), CLEAR)
        for y in range(GRID):
            for x in range(GRID):
                image.putpixel((x, y), self.pixels[y][x])
        return image.resize((GRID * SCALE, GRID * SCALE), Image.NEAREST)


def mix(a, b, amount):
    return tuple(round(a[i] + (b[i] - a[i]) * amount) for i in range(3)) + (255,)


def icon_pause():
    g = Grid()
    g.rrect(9, 8, 19, 40, 2, WHITE)
    g.rrect(29, 8, 39, 40, 2, WHITE)
    g.rect(13, 12, 13, 36, GRAY_LIGHT)
    g.rect(33, 12, 33, 36, GRAY_LIGHT)
    return g


def icon_play():
    g = Grid()
    for y in range(8, 41):
        right = round(38 - abs(y - 24) * 24 / 16)
        g.rect(12, y, right, y, WHITE)
    return g


def icon_sun():
    g = Grid()
    for k in range(8):
        angle = k * math.pi / 4
        inner = 16
        outer = 22 if k % 2 == 0 else 20
        g.line(
            24 + round(inner * math.cos(angle)),
            24 + round(inner * math.sin(angle)),
            24 + round(outer * math.cos(angle)),
            24 + round(outer * math.sin(angle)),
            GOLD,
            5 if k % 2 == 0 else 3)
    g.disc(24, 24, 12, GOLD)
    g.disc(24, 24, 9, GOLD_LIGHT)
    g.disc(21, 21, 3, WHITE)
    return g


def icon_moon():
    g = Grid()
    g.disc(24, 24, 18, GOLD)
    g.disc(33, 16, 15, CLEAR)
    g.disc(15, 30, 3, GOLD_DARK)
    g.disc(20, 37, 2, GOLD_DARK)
    return g


def icon_money():
    g = Grid()
    g.rrect(2, 10, 45, 37, 3, GREEN)
    g.rect(5, 13, 42, 13, GREEN_DARK)
    g.rect(5, 34, 42, 34, GREEN_DARK)
    g.rect(5, 13, 5, 34, GREEN_DARK)
    g.rect(42, 13, 42, 34, GREEN_DARK)
    g.disc(24, 24, 9, GREEN_DARK)
    g.disc(24, 24, 7, GREEN_LIGHT)
    g.disc(24, 24, 5, GREEN)
    g.rect(23, 20, 25, 28, WHITE)
    g.rect(21, 21, 27, 22, WHITE)
    g.rect(21, 26, 27, 27, WHITE)
    for x, y in ((9, 18), (38, 18), (9, 29), (38, 29)):
        g.disc(x, y, 1, GREEN_DARK)
    return g


def icon_gold_coin():
    g = Grid()
    g.disc(24, 24, 21, GOLD_DARK)
    g.disc(24, 24, 19, GOLD)
    g.disc(24, 24, 15, GOLD_DARK)
    g.disc(24, 24, 13, GOLD)
    g.rect(23, 14, 25, 34, GOLD_DARK)
    g.rect(19, 18, 29, 20, GOLD_DARK)
    g.rect(19, 28, 29, 30, GOLD_DARK)
    g.disc(15, 15, 2, WHITE)
    return g


def icon_close():
    g = Grid()
    g.line(14, 14, 34, 34, WHITE, 5)
    g.line(34, 14, 14, 34, WHITE, 5)
    return g


HUD_ICON_GRID = 32
GEAR_LIGHT = color("#e4e7ee")
GEAR_BASE = color("#a9b1c0")
GEAR_SHADE = color("#737c8e")
GEAR_HUB_LIGHT = color("#c4cad6")
GEAR_HUB = color("#868fa1")
GEAR_HUB_SHADE = color("#555d6e")
GEAR_CENTER = 15.5
GEAR_HOLE_RADIUS = 3.8
GEAR_HUB_RADIUS = 6.6
GEAR_BODY_RADIUS = 10.2
GEAR_TOOTH_RADIUS = 14.4
GEAR_TEETH = 8
GEAR_TOOTH_BASE_HALF_ANGLE = 17.0
GEAR_TOOTH_TIP_HALF_ANGLE = 11.0


def gear_mask(x, y):
    dx = x - GEAR_CENTER
    dy = y - GEAR_CENTER
    radius = math.hypot(dx, dy)
    if radius <= GEAR_HOLE_RADIUS or radius > GEAR_TOOTH_RADIUS:
        return False
    if radius <= GEAR_BODY_RADIUS:
        return True
    step = 360.0 / GEAR_TEETH
    angle = math.degrees(math.atan2(dy, dx)) % step
    offset = min(angle, step - angle)
    depth = (radius - GEAR_BODY_RADIUS) / (GEAR_TOOTH_RADIUS - GEAR_BODY_RADIUS)
    allowed = GEAR_TOOTH_BASE_HALF_ANGLE + (GEAR_TOOTH_TIP_HALF_ANGLE - GEAR_TOOTH_BASE_HALF_ANGLE) * depth
    return offset <= allowed


def icon_settings_hud():
    size = HUD_ICON_GRID
    image = Image.new("RGBA", (size, size), CLEAR)

    def solid(x, y):
        return 0 <= x < size and 0 <= y < size and gear_mask(x, y)

    def is_hub(x, y):
        return math.hypot(x - GEAR_CENTER, y - GEAR_CENTER) <= GEAR_HUB_RADIUS

    for y in range(size):
        for x in range(size):
            if solid(x, y):
                lit = not solid(x - 1, y) or not solid(x, y - 1) or not solid(x - 1, y - 1)
                shaded = not solid(x + 1, y) or not solid(x, y + 1) or not solid(x + 1, y + 1)
                if is_hub(x, y):
                    if not solid(x - 1, y) or not solid(x, y - 1):
                        shade = GEAR_HUB_LIGHT
                    elif not solid(x + 1, y) or not solid(x, y + 1):
                        shade = GEAR_HUB_SHADE
                    else:
                        shade = GEAR_HUB
                elif lit:
                    shade = GEAR_LIGHT
                elif shaded:
                    shade = GEAR_SHADE
                else:
                    shade = GEAR_BASE
                image.putpixel((x, y), shade)
            elif any(solid(x + dx, y + dy) for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1))):
                image.putpixel((x, y), OUTLINE)
    return image

ICONS = {
    "pause": icon_pause,
    "play": icon_play,
    "moon": icon_moon,
    "sun": icon_sun,
    "money": icon_money,
    "coin_gold": icon_gold_coin,
    "close": icon_close,
}


def bevel_frame(fill, light, dark, size=32):
    image = Image.new("RGBA", (size, size), CLEAR)
    draw = ImageDraw.Draw(image)
    draw.rectangle([0, 0, size - 1, size - 1], fill=OUTLINE)
    draw.rectangle([1, 1, size - 2, size - 2], fill=fill)
    draw.rectangle([2, 2, size - 3, 2], fill=light)
    draw.rectangle([2, 2, 2, size - 3], fill=light)
    draw.rectangle([2, size - 3, size - 3, size - 3], fill=dark)
    draw.rectangle([size - 3, 2, size - 3, size - 3], fill=dark)
    for x, y in ((0, 0), (size - 1, 0), (0, size - 1), (size - 1, size - 1)):
        image.putpixel((x, y), CLEAR)
    return image


DOCK_BUTTON_WIDTH = 38
DOCK_BUTTON_HEIGHT = 41
DOCK_CORNER_RADIUS = 5


def rounded_inside(x, y, left, top, right, bottom, radius):
    if not (left <= x <= right and top <= y <= bottom):
        return False
    corner_x = left + radius if x < left + radius else right - radius if x > right - radius else None
    corner_y = top + radius if y < top + radius else bottom - radius if y > bottom - radius else None
    if corner_x is None or corner_y is None:
        return True
    return (x - corner_x) ** 2 + (y - corner_y) ** 2 <= radius * radius + radius * 0.6


def dock_button(pressed):
    image = Image.new("RGBA", (DOCK_BUTTON_WIDTH, DOCK_BUTTON_HEIGHT), CLEAR)
    top = 2 if pressed else 0
    bottom = DOCK_BUTTON_HEIGHT - 1
    right = DOCK_BUTTON_WIDTH - 1
    lip_height = 1 if pressed else 3

    face = color("#3b2d52") if pressed else color("#4a3a66")
    light = color("#2e2446") if pressed else color("#7a66a3")
    side_shadow = color("#2e2446")
    lip = color("#1f1830")

    def inside(x, y):
        return rounded_inside(x, y, 0, top, right, bottom, DOCK_CORNER_RADIUS)

    for y in range(DOCK_BUTTON_HEIGHT):
        for x in range(DOCK_BUTTON_WIDTH):
            if not inside(x, y):
                continue
            edge = any(not inside(x + dx, y + dy) for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)))
            below_edge = not inside(x, y + lip_height + 1)
            if edge:
                image.putpixel((x, y), OUTLINE)
            elif below_edge:
                image.putpixel((x, y), lip)
            elif not inside(x, y - 2) or not inside(x - 2, y):
                image.putpixel((x, y), light)
            elif not inside(x + 2, y):
                image.putpixel((x, y), side_shadow)
            else:
                image.putpixel((x, y), face)
    return image


def dock_button_flash():
    image = dock_button(False)
    for y in range(image.height):
        for x in range(image.width):
            if image.getpixel((x, y))[3] > 0:
                image.putpixel((x, y), WHITE)
    return image


PIXEL_BUTTON_SIZE = 12
PIXEL_BUTTON_CUT = 2
PIXEL_BUTTON_SCALES = (2, 3, 4, 5)
PIXEL_BUTTON_THEMES = {
    "normal": (color("#4a3a66"), color("#7a66a3"), color("#2e2446"), False),
    "pressed": (color("#3b2d52"), color("#2e2446"), color("#3b2d52"), True),
    "selected": (color("#2f8f9d"), color("#5fd0dc"), color("#1d5f69"), False),
}


def pixel_button(face, light, lip, pressed, scale):
    size = PIXEL_BUTTON_SIZE
    last = size - 1
    lip_rows = 0 if pressed else 2
    image = Image.new("RGBA", (size, size), CLEAR)

    def inside(x, y):
        if not (0 <= x <= last and 0 <= y <= last):
            return False
        return min(x, last - x) + min(y, last - y) >= PIXEL_BUTTON_CUT

    for y in range(size):
        for x in range(size):
            if not inside(x, y):
                continue
            if any(not inside(x + dx, y + dy) for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1))):
                image.putpixel((x, y), OUTLINE)
            elif lip_rows and not inside(x, y + lip_rows + 1):
                image.putpixel((x, y), lip)
            elif not inside(x, y - 2) or not inside(x - 2, y):
                image.putpixel((x, y), light)
            else:
                image.putpixel((x, y), face)
    return image.resize((size * scale, size * scale), Image.NEAREST)


PIXEL_CARD_SIZE = 16
PIXEL_CARD_RADIUS = 4
PIXEL_PHOTO_SIZE = 12
PIXEL_PHOTO_RADIUS = 3


def rounded_panel(size, radius, fill, light, shadow, scale):
    last = size - 1
    image = Image.new("RGBA", (size, size), CLEAR)

    def inside(x, y):
        return rounded_inside(x, y, 0, 0, last, last, radius)

    for y in range(size):
        for x in range(size):
            if not inside(x, y):
                continue
            if any(not inside(x + dx, y + dy) for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1))):
                image.putpixel((x, y), OUTLINE)
            elif not inside(x, y - 2) or not inside(x - 2, y):
                image.putpixel((x, y), light)
            elif not inside(x, y + 2) or not inside(x + 2, y):
                image.putpixel((x, y), shadow)
            else:
                image.putpixel((x, y), fill)
    return image.resize((size * scale, size * scale), Image.NEAREST)


PANELS = {
    "panel": bevel_frame(color("#2b2140"), color("#3f3159"), color("#1a1428")),
    "button": bevel_frame(color("#4a3a66"), color("#6e5a94"), color("#2e2446")),
    "button_pressed": bevel_frame(color("#362a4d"), color("#2e2446"), color("#6e5a94")),
    "tab_selected": bevel_frame(color("#2f8f9d"), color("#5fd0dc"), color("#1d5f69")),
    "bar_background": bevel_frame(color("#15101f"), color("#15101f"), color("#2b2140"), 16),
    "bar_fill": bevel_frame(color("#3aa66a"), color("#7fe0a0"), color("#27774b"), 16),
    "bar_fill_white": bevel_frame(color("#e6e6e6"), color("#ffffff"), color("#b4b4b4"), 16),
    "modal_background": Image.new("RGBA", (8, 8), color("#171121")),
    "dock_button": dock_button(False),
    "dock_button_pressed": dock_button(True),
    "dock_button_flash": dock_button_flash(),
}


def save(image, path):
    path.parent.mkdir(parents=True, exist_ok=True)
    image.save(path)
    print(f"saved {path}")


def main():
    for name, factory in ICONS.items():
        grid = factory()
        grid.bevel()
        grid.outline()
        save(grid.to_image(), ICON_DIR / f"{name}.png")

    save(icon_settings_hud(), ICON_DIR / "settings.png")

    for theme, (face, light, lip, pressed) in PIXEL_BUTTON_THEMES.items():
        for scale in PIXEL_BUTTON_SCALES:
            save(pixel_button(face, light, lip, pressed, scale), UI_DIR / f"pixel_button_{theme}_x{scale}.png")

    for scale in PIXEL_BUTTON_SCALES:
        card = rounded_panel(PIXEL_CARD_SIZE, PIXEL_CARD_RADIUS, color("#2b2140"), color("#3f3159"), color("#1f1830"), scale)
        photo = rounded_panel(PIXEL_PHOTO_SIZE, PIXEL_PHOTO_RADIUS, color("#3a2f52"), color("#4a3d66"), color("#2e2446"), scale)
        save(card, UI_DIR / f"pixel_card_x{scale}.png")
        save(photo, UI_DIR / f"pixel_photo_x{scale}.png")

    for name, image in PANELS.items():
        save(image, UI_DIR / f"{name}.png")


if __name__ == "__main__":
    main()
