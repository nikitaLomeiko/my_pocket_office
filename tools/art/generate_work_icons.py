import math

from generate_ui_icons import (
    BLUE, BLUE_DARK, CLEAR, CREAM, CREAM_DARK, GOLD, GOLD_DARK, GOLD_LIGHT, GRAY, GRAY_DARK, GRAY_LIGHT,
    GREEN, GREEN_DARK, GREEN_LIGHT, ICON_DIR, OUTLINE, PURPLE, PURPLE_DARK, RED, SKY, WHITE, Grid, save,
)


def polygon(g, points, value):
    xs = [p[0] for p in points]
    ys = [p[1] for p in points]
    for y in range(min(ys), max(ys) + 1):
        for x in range(min(xs), max(xs) + 1):
            inside = False
            j = len(points) - 1
            for i in range(len(points)):
                xi, yi = points[i]
                xj, yj = points[j]
                if (yi > y + 0.5) != (yj > y + 0.5):
                    cross = xi + (y + 0.5 - yi) * (xj - xi) / (yj - yi)
                    if x + 0.5 < cross:
                        inside = not inside
                j = i
            if inside:
                g.put(x, y, value)


def ring(g, cx, cy, outer, inner, value):
    g.disc(cx, cy, outer, value)
    g.disc(cx, cy, inner, CLEAR)


def window(g, x0, y0, x1, y1, body, bar):
    g.rrect(x0, y0, x1, y1, 2, body)
    g.rect(x0 + 1, y0 + 1, x1 - 1, y0 + 6, bar)


def icon_order_development():
    g = Grid()
    window(g, 4, 7, 43, 40, BLUE_DARK, BLUE)
    for x in (8, 12, 16):
        g.rect(x, 3 + 7, x + 1, 4 + 7, WHITE)
    g.line(17, 18, 11, 24, WHITE, 3)
    g.line(11, 24, 17, 30, WHITE, 3)
    g.line(31, 18, 37, 24, WHITE, 3)
    g.line(37, 24, 31, 30, WHITE, 3)
    g.line(27, 17, 21, 31, GREEN_LIGHT, 3)
    return g


def icon_order_support():
    g = Grid()
    g.line(12, 36, 30, 18, GRAY, 7)
    g.disc(32, 15, 10, GRAY)
    g.rect(30, 3, 36, 14, CLEAR)
    g.line(31, 14, 37, 8, CLEAR, 5)
    g.disc(11, 37, 5, GRAY)
    g.disc(11, 37, 2, GRAY_DARK)
    g.line(14, 33, 26, 21, GRAY_LIGHT, 1)
    return g


def gear(g, cx, cy, body, tooth, teeth, value, hole):
    for y in range(cy - tooth - 1, cy + tooth + 2):
        for x in range(cx - tooth - 1, cx + tooth + 2):
            dx, dy = x - cx, y - cy
            radius = math.hypot(dx, dy)
            if radius <= hole or radius > tooth:
                continue
            if radius <= body:
                g.put(x, y, value)
                continue
            step = 360.0 / teeth
            angle = math.degrees(math.atan2(dy, dx)) % step
            if min(angle, step - angle) <= step * 0.22:
                g.put(x, y, value)



def icon_order_seo():
    g = Grid()
    ring(g, 19, 19, 15, 11, GRAY)
    g.disc(19, 19, 11, SKY)
    g.rect(12, 21, 15, 26, GREEN)
    g.rect(17, 17, 20, 26, GREEN)
    g.rect(22, 12, 25, 26, GREEN_LIGHT)
    g.line(30, 30, 41, 41, LEATHER_HANDLE, 7)
    return g


LEATHER_HANDLE = (176, 122, 74, 255)


def icon_project_web():
    g = Grid()
    window(g, 3, 6, 44, 41, CREAM, BLUE)
    for x in (7, 11, 15):
        g.rect(x, 9, x + 1, 10, WHITE)
    g.rect(8, 17, 39, 21, SKY)
    g.rect(8, 25, 21, 36, GREEN)
    g.rect(25, 25, 39, 27, CREAM_DARK)
    g.rect(25, 30, 39, 32, CREAM_DARK)
    g.rect(25, 35, 33, 36, CREAM_DARK)
    return g


def icon_project_mobile():
    g = Grid()
    g.rrect(13, 2, 34, 45, 4, GRAY_DARK)
    g.rect(16, 7, 31, 38, SKY)
    g.rect(21, 4, 26, 4, GRAY)
    g.disc(23, 42, 1, GRAY_LIGHT)
    g.rect(18, 10, 29, 13, WHITE)
    g.rect(18, 16, 23, 21, GREEN)
    g.rect(25, 16, 29, 21, GOLD)
    g.rect(18, 24, 29, 26, BLUE)
    g.rect(18, 29, 26, 31, BLUE)
    return g


def icon_project_desktop():
    g = Grid()
    g.rrect(3, 5, 44, 34, 2, GRAY_DARK)
    g.rect(6, 8, 41, 30, BLUE)
    g.rect(8, 10, 23, 18, SKY)
    g.rect(26, 10, 39, 12, WHITE)
    g.rect(26, 15, 36, 17, WHITE)
    g.rect(8, 21, 39, 28, BLUE_DARK)
    g.rect(20, 35, 27, 39, GRAY)
    g.rect(13, 40, 34, 43, GRAY_DARK)
    return g



def icon_project_software():
    g = Grid()
    g.rrect(5, 5, 42, 42, 2, BLUE)
    g.rect(13, 5, 34, 17, GRAY_LIGHT)
    g.rect(27, 7, 31, 15, GRAY_DARK)
    g.rect(10, 24, 37, 42, CREAM)
    g.rect(13, 28, 34, 29, CREAM_DARK)
    g.rect(13, 33, 34, 34, CREAM_DARK)
    g.rect(13, 38, 27, 39, CREAM_DARK)
    return g




def icon_reputation():
    g = Grid()
    points = []
    for k in range(10):
        angle = -math.pi / 2 + k * math.pi / 5
        radius = 21 if k % 2 == 0 else 9
        points.append((round(24 + radius * math.cos(angle)), round(25 + radius * math.sin(angle))))
    polygon(g, points, GOLD)
    g.disc(24, 25, 5, GOLD_LIGHT)
    g.put(18, 15, WHITE)
    g.put(19, 15, WHITE)
    return g


ICONS = {
    "order_development": icon_order_development,
    "order_support": icon_order_support,
    "order_seo": icon_order_seo,
    "project_web": icon_project_web,
    "project_mobile": icon_project_mobile,
    "project_desktop": icon_project_desktop,
    "project_software": icon_project_software,
    "reputation": icon_reputation,
}


def main():
    for name, factory in ICONS.items():
        grid = factory()
        grid.bevel()
        grid.outline()
        save(grid.to_image(), ICON_DIR / f"{name}.png")


if __name__ == "__main__":
    main()
