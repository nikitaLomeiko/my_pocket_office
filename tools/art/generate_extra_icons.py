from generate_ui_icons import (
    color,
    PURPLE, PURPLE_DARK, CREAM, GOLD, GOLD_DARK, GOLD_LIGHT, GRAY_DARK, GREEN, GREEN_LIGHT, ICON_DIR, OUTLINE, RED, SKY, WHITE, Grid, save,
)


def icon_clock():
    g = Grid()
    g.disc(24, 24, 19, SKY)
    g.disc(24, 24, 15, CREAM)
    for x, y in [(24, 11), (24, 37), (11, 24), (37, 24)]:
        g.rect(x - 1, y - 1, x, y, GRAY_DARK)
    g.rect(23, 13, 24, 25, OUTLINE)
    g.line(24, 24, 32, 29, RED, 2)
    g.disc(24, 24, 2, OUTLINE)
    return g


def icon_sell():
    g = Grid()
    g.disc(20, 26, 14, GOLD)
    g.disc(20, 26, 10, GOLD_LIGHT)
    g.rect(18, 19, 21, 33, GOLD_DARK)
    g.rect(15, 21, 24, 23, GOLD_DARK)
    g.rect(15, 29, 24, 31, GOLD_DARK)
    g.rect(34, 12, 37, 30, GREEN)
    for i in range(7):
        g.rect(35 - i, 4 + i, 36 + i, 4 + i, GREEN)
    g.rect(35, 13, 35, 29, GREEN_LIGHT)
    return g


def icon_market():
    g = Grid()
    g.rrect(4, 6, 43, 41, 4, CREAM)
    points = [(8, 34), (15, 27), (21, 31), (28, 19), (34, 23), (40, 11)]
    for (x0, y0), (x1, y1) in zip(points, points[1:]):
        g.line(x0, y0, x1, y1, GREEN, 3)
    for i in range(5):
        g.rect(39 - i, 9 + i, 41 + i, 9 + i, GREEN)
    g.rect(8, 37, 39, 38, GRAY_DARK)
    return g


def icon_lucky():
    g = Grid()
    g.rect(5, 18, 42, 42, PURPLE)
    g.rect(3, 12, 44, 19, color("#a98be6"))
    g.rect(21, 12, 26, 42, GOLD)
    g.rect(3, 15, 44, 16, GOLD_DARK)
    g.disc(17, 8, 5, GOLD)
    g.disc(30, 8, 5, GOLD)
    g.disc(24, 11, 3, GOLD_LIGHT)
    g.rect(10, 24, 17, 26, GOLD_LIGHT)
    g.rect(15, 26, 17, 30, GOLD_LIGHT)
    g.rect(12, 30, 16, 31, GOLD_LIGHT)
    g.rect(12, 34, 14, 36, GOLD_LIGHT)
    return g


def icon_ad():
    g = Grid()
    g.rrect(3, 9, 44, 38, 5, RED)
    for y in range(15, 33):
        half = (y - 15) if y < 24 else (32 - y)
        g.rect(19, y, 19 + half, y, WHITE)
    return g


ICONS = {
    "ad": icon_ad,
    "lucky": icon_lucky,
    "market": icon_market,
    "clock": icon_clock,
    "sell": icon_sell,
}


def main():
    for name, factory in ICONS.items():
        grid = factory()
        grid.bevel()
        grid.outline()
        save(grid.to_image(), ICON_DIR / f"{name}.png")


if __name__ == "__main__":
    main()
