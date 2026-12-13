from generate_bonus_icons import Canvas, OUTLINE, SPARK

GLASS = "#cfe7f5"
GLASS_SHADE = "#9cc3da"
SAND = "#f2c84b"
WOOD = "#8a5a32"
WOOD_LIGHT = "#b07a48"
BOLT = "#5ce08a"
BOLT_LIGHT = "#b8f5c8"
POTION = "#9b59d6"
POTION_LIGHT = "#c79af0"
POTION_DARK = "#6c3a9e"
CORK = "#b07a48"
CAN = "#2d6fd6"
CAN_LIGHT = "#7fb2ff"
CAN_DARK = "#1f4fa0"
METAL = "#c8ccd6"
METAL_DARK = "#8a8f9c"
STAR = "#f2c84b"


def draw_boost():
    c = Canvas()
    c.rect(10, 6, 34, 9, WOOD)
    c.rect(10, 6, 34, 6, WOOD_LIGHT)
    c.rect(10, 38, 34, 41, WOOD)
    c.rect(10, 38, 34, 38, WOOD_LIGHT)
    for y in range(10, 38):
        half = abs(y - 24)
        width = max(2, half * 11 // 14)
        c.rect(22 - width, y, 22 + width, y, GLASS)
        c.put(22 - width, y, GLASS_SHADE)
    for y in range(12, 20):
        half = abs(y - 24)
        width = max(1, half * 11 // 14 - 2)
        c.rect(22 - width, y, 22 + width, y, SAND)
    for y in range(31, 37):
        width = (y - 30) * 2
        c.rect(22 - width, y, 22 + width, y, SAND)
    c.rect(22, 20, 22, 30, SAND)
    c.rect(11, 10, 12, 37, WOOD)
    c.rect(32, 10, 33, 37, WOOD)
    c.outline()
    bolt = [(38, 14), (39, 14), (40, 14), (37, 15), (38, 15), (39, 15), (36, 16), (37, 16), (38, 16),
            (35, 17), (36, 17), (37, 17), (38, 17), (39, 17), (40, 17), (41, 17), (39, 18), (40, 18),
            (38, 19), (39, 19), (37, 20), (38, 20), (36, 21), (37, 21)]
    for x, y in bolt:
        c.put(x, y, BOLT)
    c.put(38, 14, BOLT_LIGHT)
    c.put(37, 15, BOLT_LIGHT)
    c.outline()
    c.save("item_boost.png")


def draw_elixir():
    c = Canvas()
    c.rect(20, 6, 27, 10, CORK)
    c.rect(21, 11, 26, 17, GLASS)
    c.ellipse(23, 30, 13, 12, GLASS)
    c.ellipse(23, 32, 11, 9, POTION)
    c.rect(13, 25, 33, 28, POTION)
    c.ellipse(23, 26, 10, 2, POTION_LIGHT)
    c.ellipse(28, 36, 5, 3, POTION_DARK)
    c.rect(16, 21, 18, 26, GLASS_SHADE)
    c.put(19, 30, SPARK)
    c.put(26, 33, SPARK)
    c.outline()
    for dx, dy in ((0, 0), (-1, 0), (1, 0), (0, -1), (0, 1)):
        c.put(38 + dx, 12 + dy, STAR)
    c.sparkle(8, 16)
    c.save("item_elixir.png")


def draw_energy():
    c = Canvas()
    c.rect(14, 8, 33, 11, METAL)
    c.rect(14, 8, 33, 8, METAL_DARK)
    c.rect(13, 12, 34, 40, CAN)
    c.rect(13, 12, 16, 40, CAN_LIGHT)
    c.rect(31, 12, 34, 40, CAN_DARK)
    c.rect(14, 41, 33, 43, METAL)
    bolt = [(25, 16), (26, 16), (24, 17), (25, 17), (23, 18), (24, 18), (22, 19), (23, 19), (24, 19), (25, 19), (26, 19),
            (25, 20), (24, 21), (25, 21), (23, 22), (24, 22), (22, 23), (23, 23)]
    for x, y in bolt:
        c.put(x, y, BOLT)
    c.rect(19, 28, 28, 30, METAL)
    c.rect(19, 33, 28, 34, CAN_LIGHT)
    c.rect(20, 5, 24, 7, METAL_DARK)
    c.outline()
    c.sparkle(39, 10)
    c.save("item_energy.png")


if __name__ == "__main__":
    draw_boost()
    draw_elixir()
    draw_energy()
