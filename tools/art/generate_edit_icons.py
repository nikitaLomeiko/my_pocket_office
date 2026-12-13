import math

from generate_ui_icons import (
    GREEN, GREEN_LIGHT, ICON_DIR, LEATHER, LEATHER_DARK, RED, SKY, WHITE, Grid, save,
)


def icon_edit_rotate():
    g = Grid()
    for y in range(48):
        for x in range(48):
            distance = math.hypot(x - 23.5, y - 24.5)
            angle = math.degrees(math.atan2(y - 24.5, x - 23.5)) % 360
            if 11 <= distance <= 17 and not 280 <= angle <= 350:
                g.put(x, y, SKY)
    for x in range(24, 35):
        half = round((34 - x) * 8 / 10)
        g.rect(x, 11 - half, x, 11 + half, SKY)
    return g


def icon_edit_move():
    g = Grid()
    g.rect(22, 10, 25, 37, SKY)
    g.rect(10, 22, 37, 25, SKY)
    for i in range(7):
        g.rect(23 - i, 4 + i, 24 + i, 4 + i, SKY)
        g.rect(23 - i, 43 - i, 24 + i, 43 - i, SKY)
        g.rect(4 + i, 23 - i, 4 + i, 24 + i, SKY)
        g.rect(43 - i, 23 - i, 43 - i, 24 + i, SKY)
    return g


def icon_edit_store():
    g = Grid()
    g.rect(6, 24, 41, 43, LEATHER)
    g.rect(6, 24, 41, 27, LEATHER_DARK)
    g.rect(21, 30, 26, 34, LEATHER_DARK)
    g.rect(20, 3, 27, 14, RED)
    for y in range(14, 22):
        half = 21 - y
        g.rect(23 - half, y, 24 + half, y, RED)
    return g


def icon_edit_done():
    g = Grid()
    g.line(9, 25, 19, 35, GREEN, 7)
    g.line(19, 35, 39, 13, GREEN, 7)
    g.line(10, 24, 19, 33, GREEN_LIGHT, 1)
    g.line(19, 33, 38, 12, GREEN_LIGHT, 1)
    return g


ICONS = {
    "edit_rotate": icon_edit_rotate,
    "edit_move": icon_edit_move,
    "edit_store": icon_edit_store,
    "edit_done": icon_edit_done,
}


def main():
    for name, factory in ICONS.items():
        grid = factory()
        grid.bevel()
        grid.outline()
        save(grid.to_image(), ICON_DIR / f"{name}.png")


if __name__ == "__main__":
    main()
