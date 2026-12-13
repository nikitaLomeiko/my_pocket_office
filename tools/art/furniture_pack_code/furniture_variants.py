"""Colored and new furniture for the shop. Same local coords as furniture.py."""
import random
from iso import adj
from furniture import DARK, WOOD_D, keyboard, mug, chair, sofa, beanbag, meeting_table, fridge, ping_pong

COLORS = {
    'black': ('Black', '#3a3a44'),
    'walnut': ('Walnut', '#6b4a2e'),
    'red': ('Red', '#c8423a'),
    'blue': ('Blue', '#3b6fd1'),
    'green': ('Green', '#3aa66a'),
    'yellow': ('Yellow', '#e8c23a'),
    'gray': ('Gray', '#9aa0ab'),
    'white': ('White', '#e9ecf1'),
    'pink': ('Pink', '#e07aa8'),
    'purple': ('Purple', '#7b55c7'),
    'orange': ('Orange', '#e8893a'),
    'teal': ('Teal', '#2fa5a8'),
}

SCREEN_LINES = ['#5ce08a', '#f2c84b', '#7fb2ff', '#e06a9a']
RGB = ['#e04848', '#e8893a', '#f2c84b', '#5ce08a', '#7fb2ff', '#7b55c7']


def table(L, top, a=64, d=32):
    leg = adj(top, 0.78)
    L.box(0, 0, 4, d, 0, 26, leg)
    L.box(4, 0, a - 4, 4, 8, 26, leg)
    L.box(a - 4, 0, a, d, 0, 26, leg)
    L.box(0, 0, a, d, 26, 30, top)


def monitor(L, x, w=32, screen='#1f3b6e', seed=0):
    L.box(x + w // 2 - 4, 8, x + w // 2 + 4, 14, 30, 38, DARK)
    L.box(x, 6, x + w, 10, 36, 58, '#1d2028')
    L.front(10, x + 2, x + w - 2, 38, 56, screen)
    rnd = random.Random(seed + x)
    for i, h in enumerate(range(53, 40, -3)):
        width = rnd.randint(4, max(5, w - 12))
        L.front(10, x + 4 + (i % 2) * 3, x + 4 + (i % 2) * 3 + width, h - 1, h, SCREEN_LINES[i % 4])


def desk_computer(top):
    def draw(L):
        table(L, top)
        monitor(L, 16)
        keyboard(L, 20, 18)
        mug(L, 52, 16, '#e04848')
    return draw


def desk_laptop(top):
    def draw(L):
        table(L, top)
        L.box(18, 10, 42, 24, 30, 31, '#b9bfca')
        L.box(18, 8, 42, 10, 31, 48, '#b9bfca')
        L.front(10, 20, 40, 33, 46, '#2d6fd6')
        L.box(48, 8, 60, 22, 30, 32, '#f4f4f4')
        L.box(6, 18, 12, 24, 30, 36, '#3aa66a')
    return draw


def desk_dual(top):
    def draw(L):
        table(L, top)
        monitor(L, 2, 28, seed=3)
        monitor(L, 34, 28, '#2a2f4a', seed=5)
        keyboard(L, 20, 18)
        mug(L, 54, 20, '#f4f4f4')
    return draw


def desk_gaming(top):
    def draw(L):
        table(L, top)
        for i, a0 in enumerate(range(2, 62, 10)):
            L.front(32, a0, a0 + 10, 24, 26, RGB[i % len(RGB)])
        monitor(L, 8, 48, '#2a1f4a', seed=9)
        L.box(18, 18, 46, 24, 30, 32, '#2a2a32')
        for i, a0 in enumerate(range(19, 45, 4)):
            L.front(24, a0, a0 + 3, 30, 31, RGB[i % len(RGB)])
        L.box(50, 18, 56, 24, 30, 32, '#2a2a32')
        L.box(4, 14, 10, 22, 30, 40, '#2a2a32')
        L.front(22, 5, 9, 33, 37, RGB[0])
    return draw


GAMING_BACK_TOP = 50


def gaming_chair(base, accent):
    def draw(L):
        L.box(8, 8, 24, 24, 0, 2, DARK)
        L.box(14, 14, 18, 18, 2, 12, '#555a66')
        L.box(4, 6, 28, 28, 12, 17, base)
        L.box(4, 4, 28, 8, 14, GAMING_BACK_TOP, base)
        L.front(8, 12, 20, 18, 46, accent)
        L.box(10, 8, 22, 10, 40, 46, accent)
        L.box(2, 10, 6, 24, 17, 22, accent)
        L.box(26, 10, 30, 24, 17, 22, accent)
    return draw


def colored_chair(c):
    return lambda L: chair(L, c)


def colored_sofa(c):
    return lambda L: sofa(L, c)


def colored_beanbag(c):
    return lambda L: beanbag(L, c)


def pouf(c):
    def draw(L):
        side = adj(c, 0.82)
        for h in range(0, 11):
            L.ellipse(16, 16, h, 11, 6, side)
        L.ellipse(16, 16, 11, 11, 6, adj(c, 1.12))
        L.ellipse(16, 16, 11, 3, 2, adj(c, 0.9))
    return draw


def filing_cabinet(c):
    def draw(L):
        L.box(0, 0, 24, 26, 0, 54, c)
        for h in (4, 20, 36):
            L.front(26, 2, 22, h, h + 14, adj(c, 0.9))
            L.front(26, 9, 15, h + 9, h + 11, '#c9ced8')
    return draw


def locker(c):
    def draw(L):
        L.box(0, 0, 32, 24, 0, 72, c)
        for a0 in (2, 17):
            L.front(24, a0, a0 + 13, 3, 69, adj(c, 0.92))
            for h in (58, 61, 64):
                L.front(24, a0 + 3, a0 + 10, h, h + 1, adj(c, 0.7))
            L.front(24, a0 + 10, a0 + 12, 34, 40, '#c9ced8')
    return draw


BOOK_COLORS = ['#d2504a', '#3b6fd1', '#3aa66a', '#f2c84b', '#7b55c7', '#e8893a', '#f4f4f4', '#2fa5a8']


def bookshelf(wood):
    def draw(L):
        L.box(0, 0, 48, 16, 0, 84, wood)
        rnd = random.Random(7)
        inner = adj(wood, 0.55)
        for h0, h1 in [(4, 22), (26, 44), (48, 66), (70, 80)]:
            L.front(16, 3, 45, h0, h1, inner)
            x = 4
            while x < 42:
                w = rnd.choice([2, 3, 4])
                if x + w > 44:
                    break
                if rnd.random() < 0.15:
                    x += w
                    continue
                L.front(16, x, x + w, h0, h0 + rnd.randint(h1 - h0 - 7, h1 - h0 - 2), rnd.choice(BOOK_COLORS))
                x += w
    return draw


def floor_lamp(shade, pole='#555a66'):
    def draw(L):
        L.box(10, 10, 22, 22, 0, 2, DARK)
        L.box(15, 15, 17, 17, 2, 60, pole)
        L.box(8, 8, 24, 24, 58, 74, shade, top=adj(shade, 1.25))
    return draw


def globe_lamp(glow):
    def draw(L):
        L.box(9, 9, 23, 23, 0, 3, DARK)
        L.box(15, 15, 17, 17, 3, 54, '#8d95a3')
        L.ellipse(16, 16, 62, 9, 9, glow)
        L.ellipse(14, 14, 65, 4, 3, adj(glow, 1.25))
    return draw


def pot(L, c='#c0683a', size=8, h=14):
    lo, hi = 16 - size, 16 + size
    L.box(lo, lo, hi, hi, 0, h, c)
    L.topr(h, lo + 2, lo + 2, hi - 2, hi - 2, '#4a2f1a')


def leafy(L, seed, count, spread, h0, h1, rx, ry, greens):
    rnd = random.Random(seed)
    for i in range(count):
        a, b = 16 + rnd.randint(-spread, spread), 16 + rnd.randint(-spread, spread)
        L.ellipse(a, b, rnd.randint(h0, h1), rx + rnd.randint(-1, 1), ry + rnd.randint(-1, 1), greens[i % len(greens)])


GREENS = ['#2f7d46', '#3aa66a', '#5cc47e']
DARK_GREENS = ['#1f5f36', '#2f7d46', '#3aa66a']


def plant_small(pot_color):
    def draw(L):
        pot(L, pot_color, 7, 12)
        L.box(15, 15, 17, 17, 12, 22, '#2f7d46')
        for i, (a, b, h, rx, ry) in enumerate(((10, 16, 18, 5, 2), (22, 16, 18, 5, 2), (16, 10, 20, 4, 2), (16, 22, 17, 4, 2),
                                                (12, 12, 24, 4, 2), (20, 20, 23, 4, 2), (20, 12, 26, 4, 2), (12, 20, 25, 4, 2),
                                                (16, 16, 29, 3, 2))):
            L.ellipse(a, b, h, rx, ry, GREENS[i % 3])
            L.ellipse(a, b, h + 1, max(1, rx - 2), 1, adj(GREENS[i % 3], 1.15))
    return draw

def cactus(pot_color):
    def draw(L):
        pot(L, pot_color, 7, 12)
        L.box(12, 12, 20, 20, 12, 44, '#3aa66a', top='#5cc47e')
        L.box(5, 14, 12, 18, 24, 28, '#3aa66a')
        L.box(5, 14, 9, 18, 28, 36, '#3aa66a', top='#5cc47e')
        L.box(20, 14, 26, 18, 30, 34, '#3aa66a')
        L.box(22, 14, 26, 18, 34, 40, '#3aa66a', top='#5cc47e')
        L.ellipse(16, 16, 46, 3, 2, '#e06a9a')
    return draw


def palm(pot_color):
    def draw(L):
        pot(L, pot_color, 8, 14)
        L.box(15, 15, 18, 18, 14, 52, '#8a5a32')
        for i in range(4):
            L.box(15, 15, 18, 18, 18 + i * 9, 19 + i * 9, '#5a3a22')
        for a, b, h in ((6, 16, 52), (26, 16, 52), (16, 6, 54), (16, 26, 50), (9, 9, 56), (23, 23, 50), (23, 9, 55), (9, 23, 51)):
            L.ellipse(a, b, h, 8, 3, GREENS[(a + b) % 3])
        L.ellipse(16, 16, 58, 6, 4, '#5cc47e')
    return draw


def flowers(pot_color, petals):
    def draw(L):
        pot(L, pot_color, 7, 12)
        leafy(L, 11, 7, 4, 14, 22, 5, 3, GREENS)
        rnd = random.Random(13)
        for i in range(7):
            a, b = 16 + rnd.randint(-5, 5), 16 + rnd.randint(-5, 5)
            h = rnd.randint(22, 30)
            L.ellipse(a, b, h, 3, 3, petals)
            L.ellipse(a, b, h, 1, 1, '#f2c84b' if petals != '#f2c84b' else '#e8893a')
    return draw


def succulents(pot_color):
    def draw(L):
        L.box(2, 6, 30, 26, 0, 8, pot_color)
        L.topr(8, 4, 8, 28, 24, '#4a2f1a')
        rnd = random.Random(17)
        for i in range(8):
            a, b = rnd.randint(7, 25), rnd.randint(10, 22)
            c = ['#5cc47e', '#7fbf9a', '#3aa66a', '#9bd18a'][i % 4]
            L.ellipse(a, b, 11, 4, 3, c)
            L.ellipse(a, b, 13, 2, 1, adj(c, 1.2))
    return draw


def bamboo(pot_color):
    def draw(L):
        pot(L, pot_color, 8, 12)
        stalks = ((11, 12, 64), (15, 10, 78), (19, 13, 70), (21, 18, 58), (13, 19, 52), (17, 17, 84), (10, 16, 46))
        for i, (a, b, h) in enumerate(stalks):
            L.box(a, b, a + 2, b + 2, 12, h, '#8cc860' if i % 2 else '#7fbf5a')
            for k in range(20, h, 10):
                L.box(a, b, a + 2, b + 2, k, k + 1, '#4f8a35')
        for i, (a, b, h) in enumerate(stalks):
            L.ellipse(a + 4, b - 1, h - 2, 6, 2, '#3aa66a')
            L.ellipse(a - 3, b + 2, h - 8, 5, 2, '#5cc47e')
            L.ellipse(a + 2, b + 3, h - 15, 4, 2, '#2f7d46')
    return draw

def ficus(pot_color):
    def draw(L):
        pot(L, pot_color, 9, 16)
        L.box(15, 15, 18, 18, 16, 50, '#6b4a2e')
        L.box(12, 15, 15, 17, 36, 44, '#6b4a2e')
        leafy(L, 21, 22, 9, 46, 76, 7, 6, DARK_GREENS)
        leafy(L, 23, 8, 6, 60, 78, 5, 4, ['#5cc47e'])
    return draw


def monstera(pot_color):
    def draw(L):
        pot(L, pot_color, 9, 14)
        rnd = random.Random(29)
        for i in range(10):
            a, b = 16 + rnd.randint(-10, 10), 16 + rnd.randint(-10, 10)
            h = rnd.randint(22, 46)
            L.box(15, 15, 17, 17, 14, h - 4, '#2f7d46')
            L.ellipse(a, b, h, 9, 6, DARK_GREENS[i % 3])
            L.ellipse(a + 2, b, h + 1, 2, 2, adj(DARK_GREENS[i % 3], 0.8))
    return draw


def monitor_at(L, x, base, w=32, screen='#1f3b6e', seed=0):
    L.box(x + w // 2 - 4, 8, x + w // 2 + 4, 14, base, base + 8, DARK)
    L.box(x, 6, x + w, 10, base + 6, base + 28, '#1d2028')
    L.front(10, x + 2, x + w - 2, base + 8, base + 26, screen)
    rnd = random.Random(seed + x)
    for i, h in enumerate(range(base + 23, base + 10, -3)):
        width = rnd.randint(4, max(5, w - 12))
        L.front(10, x + 4 + (i % 2) * 3, x + 4 + (i % 2) * 3 + width, h - 1, h, SCREEN_LINES[i % 4])


def standing_desk(top):
    def draw(L):
        for a0 in (6, 54):
            L.box(a0 - 2, 4, a0 + 6, 28, 0, 3, '#555a66')
            L.box(a0, 13, a0 + 4, 19, 3, 40, '#8d95a3')
        L.box(10, 14, 54, 18, 14, 17, '#8d95a3')
        L.box(0, 0, 64, 32, 40, 44, top)
        monitor_at(L, 16, 44)
        L.box(20, 18, 44, 24, 44, 45, '#d9dce3')
        L.box(52, 16, 56, 20, 44, 50, '#3aa66a')
    return draw


def coffee_table(top):
    def draw(L):
        leg = adj(top, 0.78)
        for a0, b0 in ((2, 2), (42, 2), (2, 26), (42, 26)):
            L.box(a0, b0, a0 + 4, b0 + 4, 0, 12, leg)
        L.box(0, 0, 48, 32, 12, 15, top)
        L.box(8, 8, 22, 18, 15, 17, '#3b6fd1')
        L.box(9, 9, 21, 17, 17, 18, '#e04848')
        L.box(32, 18, 37, 23, 15, 21, '#ffffff')
    return draw


def arcade(c):
    def draw(L):
        L.box(0, 0, 32, 26, 0, 84, c)
        L.front(26, 3, 29, 44, 70, '#1d2028')
        L.front(26, 5, 27, 46, 68, '#2a1f4a')
        for i, h in enumerate(range(64, 48, -4)):
            L.front(26, 7 + (i % 2) * 4, 18 + (i % 3) * 3, h, h + 2, SCREEN_LINES[i % 4])
        L.box(0, 20, 32, 34, 34, 40, adj(c, 0.7))
        L.box(6, 24, 9, 27, 40, 45, '#2a2a32')
        L.box(6, 24, 9, 27, 45, 47, '#e04848')
        for k, color in enumerate(('#f2c84b', '#5ce08a', '#7fb2ff')):
            L.box(16 + k * 5, 26, 19 + k * 5, 29, 40, 42, color)
        L.front(26, 3, 29, 74, 82, '#f2c84b')
        L.front(26, 6, 26, 76, 80, '#e04848')
        L.front(34, 6, 26, 10, 26, adj(c, 0.85))
    return draw


def foosball(L):
    for a0, b0 in ((2, 2), (58, 2), (2, 26), (58, 26)):
        L.box(a0, b0, a0 + 4, b0 + 4, 0, 24, WOOD_D)
    L.box(0, 0, 64, 32, 24, 34, '#b07a48')
    L.topr(33, 3, 3, 61, 29, '#3aa66a')
    L.topr(33, 31, 3, 33, 29, '#e8f0ea')
    for i, a in enumerate(range(9, 60, 8)):
        L.box(a, -4, a + 2, 36, 34, 36, '#c9ced8')
        team = '#e04848' if i % 2 == 0 else '#3b6fd1'
        for b in (9, 16, 23):
            L.box(a - 1, b, a + 3, b + 3, 30, 36, team)
        L.box(a - 1, -7, a + 3, -4, 33, 37, '#2a2a32')


def aquarium(L):
    L.box(0, 0, 48, 24, 0, 24, '#4f3420')
    L.front(24, 3, 22, 4, 20, '#5a3a22')
    L.front(24, 26, 45, 4, 20, '#5a3a22')
    L.box(0, 0, 48, 24, 24, 56, '#7fc8e8', top='#bfe6fa')
    L.front(24, 2, 46, 25, 30, '#e8d29a')
    for a, b, h, color in ((12, 22, 40, '#e8893a'), (30, 22, 46, '#f2c84b'), (22, 22, 34, '#e04848'), (38, 22, 38, '#7b55c7')):
        L.ellipse(a, b, h, 3, 2, color)
    for a in (6, 40):
        L.box(a, 20, a + 2, 22, 30, 44, '#2f7d46')
    L.box(0, 0, 48, 24, 56, 58, '#2a2a32')


def tv_stand(L):
    L.box(0, 0, 64, 24, 0, 18, '#6b4a2e')
    L.front(24, 3, 30, 3, 15, '#5a3a22')
    L.front(24, 34, 61, 3, 15, '#5a3a22')
    L.box(28, 8, 36, 14, 18, 24, DARK)
    L.box(2, 10, 62, 14, 22, 58, '#1d2028')
    L.front(14, 4, 60, 24, 56, '#2a4f9a')
    L.front(14, 8, 30, 44, 52, '#7fb2ff')
    L.front(14, 34, 56, 30, 34, '#5ce08a')
    L.box(40, 16, 54, 22, 18, 21, '#f4f4f4')


def air_conditioner(L):
    L.box(2, 2, 26, 22, 0, 70, '#eef0f4')
    for h in range(10, 46, 4):
        L.front(22, 5, 23, 10 + h - 10, 11 + h - 10, '#c9ced8')
    L.front(22, 5, 23, 52, 64, '#d9dce3')
    L.front(22, 8, 14, 58, 61, '#5ce08a')
    L.front(22, 16, 20, 58, 61, '#2a2a32')


def massage_chair(c):
    def draw(L):
        r, g, b = int(c[1:3], 16), int(c[3:5], 16), int(c[5:7], 16)
        pad = '#f1e4d0' if r * 0.3 + g * 0.59 + b * 0.11 < 90 else '#3a3a44'
        seam = adj(pad, 0.8)
        L.box(8, 6, 24, 28, 0, 3, '#2a2a32')
        L.box(9, 1, 23, 2, 12, 44, adj(c, 0.85))
        L.box(6, 2, 26, 8, 3, 48, c)
        L.box(9, 8, 23, 10, 14, 37, pad)
        L.front(10, 9, 23, 25, 26, seam)
        L.box(9, 8, 23, 10, 39, 47, pad)
        L.box(2, 8, 6, 26, 3, 21, c)
        L.box(2, 8, 6, 26, 21, 23, pad)
        L.box(6, 8, 26, 26, 3, 10, c)
        L.box(8, 10, 24, 24, 10, 13, pad)
        L.box(26, 8, 30, 26, 3, 21, c)
        L.box(26, 8, 30, 26, 21, 23, pad)
        L.box(9, 26, 23, 32, 1, 11, c)
        L.front(32, 10, 15, 3, 10, pad)
        L.front(32, 17, 22, 3, 10, pad)
    return draw


def printer_3d(L):
    L.box(2, 2, 30, 30, 0, 4, '#2a2a32')
    for a, b in ((2, 2), (26, 2), (2, 26), (26, 26)):
        L.box(a, b, a + 4, b + 4, 4, 44, '#555a66')
    L.box(2, 2, 30, 30, 44, 48, '#2a2a32')
    L.box(8, 8, 24, 24, 12, 14, '#8d95a3')
    L.box(12, 12, 20, 20, 14, 22, '#e8893a')
    L.box(13, 13, 19, 19, 22, 24, '#f2c84b')
    L.box(6, 14, 26, 18, 30, 32, '#8d95a3')
    L.box(14, 14, 18, 18, 26, 32, '#e04848')
    L.front(30, 22, 28, 20, 26, '#5ce08a')


def trash_bin2(L):
    L.box(9, 9, 23, 23, 0, 18, '#6c7280')
    for x in (11, 15, 19):
        L.front(23, x, x + 1, 2, 16, '#5d636f')
        L.side(23, x, x + 1, 2, 16, '#5d636f')
    L.box(8, 8, 24, 24, 18, 20, '#555a66')
    L.topr(20, 10, 10, 22, 22, '#2a2a32')
    L.ellipse(14, 15, 21, 3, 2, '#f4f4f4')
    L.ellipse(18, 13, 22, 2, 2, '#e3e5ea')


def coat_rack2(L):
    L.box(5, 14, 27, 18, 0, 2, '#2a2a32')
    L.box(14, 5, 18, 27, 0, 2, '#2a2a32')
    L.box(15, 15, 17, 17, 2, 70, '#8a5a32')
    L.box(14, 14, 18, 18, 70, 72, '#6b4a2e')
    for a0, b0, a1, b1 in ((17, 15, 21, 16), (11, 15, 15, 16), (15, 17, 16, 21), (15, 11, 16, 15)):
        L.box(a0, b0, a1, b1, 63, 64, '#6b4a2e')
    L.box(17, 13, 22, 19, 34, 63, '#3b6fd1')
    L.box(17, 13, 22, 19, 58, 63, '#2a4f9a')
    L.box(13, 17, 15, 22, 44, 63, '#d2504a')
    L.box(11, 11, 21, 21, 72, 73, '#2a2a32')
    L.box(13, 13, 19, 19, 73, 78, '#2a2a32')


def copier(L):
    L.box(0, 0, 40, 30, 0, 34, '#d9dce3')
    for h in (4, 14, 24):
        L.front(30, 3, 37, h, h + 8, '#c9ced8')
        L.front(30, 16, 24, h + 5, h + 6, '#8d95a3')
    L.box(2, 2, 38, 28, 34, 38, '#eef0f4')
    L.box(24, 20, 38, 30, 38, 40, '#2a2a32')
    L.front(30, 26, 34, 38, 40, '#5ce08a')
    L.box(4, 30, 22, 36, 26, 28, '#ffffff')


def armchair(c):
    def draw(L):
        light = adj(c, 1.12)
        for a0, b0 in ((5, 10), (25, 10), (5, 23), (25, 23)):
            L.box(a0, b0, a0 + 2, b0 + 2, 0, 4, '#4f3420')
        L.box(2, 3, 30, 8, 4, 30, c)
        L.box(3, 3, 29, 8, 30, 32, adj(c, 1.08))
        L.box(8, 8, 24, 10, 12, 28, light)
        L.box(2, 8, 7, 28, 4, 21, adj(c, 0.92))
        L.box(2, 8, 7, 28, 21, 23, light)
        L.box(7, 8, 25, 28, 4, 12, c)
        L.box(8, 10, 24, 27, 12, 16, light)
        L.box(25, 8, 30, 28, 4, 21, adj(c, 0.92))
        L.box(25, 8, 30, 28, 21, 23, light)
    return draw


def wardrobe(c):
    def draw(L):
        L.box(0, 0, 32, 24, 0, 80, c)
        for a0 in (2, 17):
            L.front(24, a0, a0 + 13, 4, 76, adj(c, 0.93))
            L.front(24, a0 + 2, a0 + 11, 8, 72, adj(c, 0.98))
        L.front(24, 13, 15, 36, 46, '#c9ced8')
        L.front(24, 17, 19, 36, 46, '#c9ced8')
        L.box(-1, -1, 33, 25, 80, 83, adj(c, 0.8))
    return draw


def drawers(c):
    def draw(L):
        L.box(0, 0, 32, 24, 0, 30, c)
        for h in (3, 12, 21):
            L.front(24, 2, 30, h, h + 7, adj(c, 0.92))
            L.front(24, 13, 19, h + 3, h + 4, '#c9ced8')
        L.box(6, 6, 14, 14, 30, 38, '#3b6fd1')
        L.box(20, 8, 26, 14, 30, 33, '#f4f4f4')
    return draw


def round_table(top):
    def draw(L):
        leg = adj(top, 0.78)
        L.ellipse(16, 16, 0, 10, 5, leg)
        L.box(14, 14, 18, 18, 0, 24, leg)
        L.ellipse(16, 16, 25, 20, 10, adj(top, 0.85))
        L.ellipse(16, 16, 27, 20, 10, top)
        L.ellipse(12, 12, 27, 5, 2, adj(top, 1.12))
        L.box(20, 18, 24, 22, 27, 33, '#ffffff')
    return draw


def flipchart(L):
    L.box(6, 14, 8, 16, 0, 56, '#8d95a3')
    L.box(24, 14, 26, 16, 0, 56, '#8d95a3')
    L.box(15, 8, 17, 10, 0, 50, '#8d95a3')
    L.box(4, 16, 28, 18, 22, 64, '#d9dce3')
    L.front(18, 5, 27, 24, 63, '#ffffff')
    for i, hh in enumerate((8, 14, 11, 20)):
        L.front(18, 8 + i * 5, 11 + i * 5, 30, 30 + hh, ['#3b6fd1', '#3aa66a', '#f2c84b', '#d2504a'][i])
    L.front(18, 8, 24, 56, 57, '#24182b')
    L.front(18, 8, 20, 53, 54, '#8d95a3')
    L.box(4, 16, 28, 20, 21, 23, '#8d95a3')


def globe(L):
    L.box(9, 9, 23, 23, 0, 3, '#6b4a2e')
    L.box(15, 15, 17, 17, 3, 22, '#8a5a32')
    L.ellipse(16, 16, 36, 12, 12, '#3b6fd1')
    L.ellipse(13, 15, 40, 5, 3, '#3aa66a')
    L.ellipse(19, 17, 31, 4, 4, '#3aa66a')
    L.ellipse(12, 13, 44, 3, 2, '#7fb2ff')
    L.box(15, 15, 17, 17, 48, 50, '#f2c84b')


def treadmill(L):
    L.box(4, 6, 28, 64, 0, 6, '#3a3e4a')
    L.box(7, 10, 25, 62, 6, 7, '#1d2028')
    for b0 in (16, 30, 44, 58):
        L.box(7, b0, 25, b0 + 1, 6, 7, '#2a2d36')
    for a0 in (4, 25):
        L.box(a0, 6, a0 + 3, 10, 6, 44, '#8d95a3')
        L.box(a0, 10, a0 + 3, 26, 34, 36, '#8d95a3')
    L.box(4, 4, 28, 12, 44, 50, '#2a2a32')
    L.front(12, 9, 23, 45, 49, '#5ce08a')


def punching_bag(c):
    def draw(L):
        L.box(4, 4, 28, 28, 0, 3, '#2a2a32')
        L.box(4, 14, 8, 18, 3, 78, '#555a66')
        L.box(4, 14, 22, 18, 74, 78, '#555a66')
        L.box(18, 15, 19, 16, 58, 74, '#8d95a3')
        for h in range(18, 58, 2):
            L.ellipse(19, 16, h, 7, 4, adj(c, 0.85))
        L.ellipse(19, 16, 58, 7, 4, adj(c, 1.1))
        L.ellipse(19, 16, 30, 7, 4, adj(c, 0.7))
        L.ellipse(19, 16, 46, 7, 4, adj(c, 0.7))
    return draw


def jukebox(L):
    L.box(0, 0, 32, 24, 0, 56, '#8a5a32')
    L.front(24, 3, 29, 6, 22, '#4a2f1a')
    for a0 in range(5, 28, 3):
        L.front(24, a0, a0 + 1, 8, 20, '#8a5a32')
    L.front(24, 3, 29, 26, 50, '#2a1f4a')
    for i, h in enumerate(range(28, 50, 3)):
        L.front(24, 4, 28, h, h + 1, RGB[i % len(RGB)])
    L.ellipse(16, 16, 62, 16, 9, '#e8893a')
    L.ellipse(16, 16, 62, 12, 6, '#f2c84b')
    L.front(24, 1, 3, 4, 54, '#f2c84b')
    L.front(24, 29, 31, 4, 54, '#f2c84b')


def standing_fan(L):
    L.ellipse(16, 16, 0, 9, 5, '#2a2a32')
    L.box(15, 15, 17, 17, 1, 46, '#8d95a3')
    L.box(13, 13, 19, 19, 44, 50, '#d9dce3')
    L.ellipse(16, 22, 56, 13, 13, '#c9ced8')
    L.ellipse(16, 22, 56, 11, 11, '#eef0f4')
    for dx, dy in ((-5, -3), (5, -3), (0, 5)):
        x, y = 16 + dx, 22
        L.ellipse(x, y, 56 + dy, 4, 3, '#7fb2ff')
    L.ellipse(16, 22, 56, 2, 2, '#555a66')


def trophy_cabinet(L):
    L.box(0, 0, 40, 20, 0, 72, '#6b4a2e')
    L.front(20, 3, 37, 4, 68, '#bfe6fa')
    for h in (24, 46):
        L.front(20, 3, 37, h, h + 2, '#8a5a32')
    for a0, h, w in ((7, 6, 6), (20, 6, 8), (29, 6, 5), (9, 26, 5), (22, 26, 7), (8, 48, 6), (24, 48, 6)):
        L.front(20, a0, a0 + w, h, h + 3, '#c9a227')
        L.front(20, a0 + 1, a0 + w - 1, h + 3, h + 12, '#f2c84b')
        L.front(20, a0 + 2, a0 + w - 2, h + 12, h + 15, '#ffe08a')
    L.box(-1, -1, 41, 21, 72, 75, '#4f3420')


def bench(c):
    def draw(L):
        for a0 in (4, 56):
            L.box(a0, 3, a0 + 4, 13, 0, 12, '#555a66')
        L.box(0, 0, 64, 16, 12, 15, c)
        for b0 in (4, 8, 12):
            L.box(0, b0, 64, b0 + 1, 15, 15, adj(c, 0.85))
    return draw


DESK_DESC = {
    'computer': 'A solid desk with a desktop PC. The main workplace for any developer.',
    'laptop': 'A light desk with a laptop. Cheaper than a full PC, a bit slower to work on.',
    'dual': 'Two monitors, twice the code on screen. Fewer tabs, faster work.',
    'gaming': 'An ultrawide screen, RGB lights and a mechanical keyboard. Peak focus.',
}


def build_variants():
    items = []

    def add(item_id, name, description, category, price, footprint, height, draw, bonuses,
            backrest_top=None, model=None, model_name=None, color=None):
        items.append(dict(id=item_id, name=f'{name} ({color[0]})' if color else name, description=description,
                          category=category, price=price, footprint=footprint, height=height, draw=draw, bonuses=bonuses,
                          backrest_top=backrest_top, model=model, model_name=model_name or name, color=color))

    def colors(model, name, keys, make, **kwargs):
        for key in keys:
            label, color = COLORS[key]
            add(f'{model}_{key}', name, draw=make(color), model=model, model_name=name, color=(label, color), **kwargs)

    all_colors = ['black', 'walnut', 'white', 'gray', 'red', 'blue', 'green', 'yellow', 'pink', 'purple', 'orange', 'teal']

    colors('desk_computer', 'Computer desk', all_colors, desk_computer, description=DESK_DESC['computer'], category='Desk',
           price=400, footprint=(64, 32), height=58, bonuses=[('Workplaces', 1), ('WorkSpeed', 10)])
    colors('desk_laptop', 'Laptop desk', all_colors, desk_laptop, description=DESK_DESC['laptop'], category='Desk',
           price=250, footprint=(64, 32), height=48, bonuses=[('Workplaces', 1), ('WorkSpeed', 5)])
    colors('desk_dual', 'Dual monitor desk', ['black', 'walnut', 'white', 'gray', 'blue', 'green'], desk_dual,
           description=DESK_DESC['dual'], category='Desk', price=650, footprint=(64, 32), height=58,
           bonuses=[('Workplaces', 1), ('WorkSpeed', 15)])
    colors('desk_gaming', 'Gaming desk', ['black', 'red', 'purple', 'white'], desk_gaming, description=DESK_DESC['gaming'],
           category='Desk', price=950, footprint=(64, 32), height=58, bonuses=[('Workplaces', 1), ('WorkSpeed', 20), ('Mood', 5)])
    colors('standing_desk', 'Standing desk', ['white', 'black', 'walnut', 'gray'], standing_desk,
           description='Work standing up, sit down when tired. Keeps energy high all day.', category='Desk', price=700,
           footprint=(64, 32), height=72, bonuses=[('Workplaces', 1), ('WorkSpeed', 12), ('Energy', 5)])

    colors('office_chair', 'Office chair', ['black', 'walnut', 'white', 'gray', 'red', 'green', 'yellow', 'pink', 'purple',
                                            'orange', 'teal'], colored_chair,
           description='An ergonomic chair. Backs stay healthy and long days feel shorter.', category='Chair', price=120,
           footprint=(32, 32), height=38, bonuses=[('Comfort', 10)], backrest_top=38)
    for key, base, accent in [('red', '#2a2a32', '#c8423a'), ('blue', '#2a2a32', '#3b6fd1'), ('green', '#2a2a32', '#3aa66a'),
                              ('pink', '#f4f4f4', '#e07aa8'), ('yellow', '#2a2a32', '#e8c23a')]:
        label = COLORS[key][0]
        add(f'gaming_chair_{key}', 'Gaming chair', 'A racing-style chair with a tall back. Hours fly by in comfort.',
            'Chair', 320, (32, 32), GAMING_BACK_TOP, gaming_chair(base, accent), [('Comfort', 20)],
            backrest_top=GAMING_BACK_TOP, model='gaming_chair', color=(label, accent))

    colors('sofa', 'Sofa', ['blue', 'green', 'yellow', 'gray', 'black', 'walnut', 'pink', 'purple', 'teal', 'orange', 'white'],
           colored_sofa, description='A soft sofa for short breaks. Tired people recover faster.', category='Sofa', price=300,
           footprint=(64, 28), height=36, bonuses=[('Rest', 15)])
    colors('massage_chair', 'Massage chair', ['black', 'walnut', 'red', 'white'], massage_chair,
           description='Ten minutes in it and the back pain is gone. Pure relax.', category='Sofa', price=850,
           footprint=(32, 32), height=56, bonuses=[('Rest', 20), ('Mood', 5)])

    colors('filing_cabinet', 'Filing cabinet', ['black', 'white', 'red', 'green', 'yellow', 'blue', 'walnut', 'pink'],
           filing_cabinet, description='Keeps documents in order. Less chaos, smoother teamwork.', category='Storage',
           price=100, footprint=(24, 26), height=54, bonuses=[('Teamwork', 5)])
    colors('locker', 'Locker', ['gray', 'blue', 'red', 'green', 'yellow', 'black'], locker,
           description='A tall two-door locker for bags and jackets. A tidy office feels calmer.', category='Storage',
           price=160, footprint=(32, 24), height=72, bonuses=[('Teamwork', 5), ('Mood', 3)])
    colors('bookshelf', 'Bookshelf', ['white', 'black', 'walnut', 'gray'], bookshelf,
           description='Shelves full of tech books. Juniors grow faster with a good library.', category='Storage',
           price=180, footprint=(48, 16), height=84, bonuses=[('Learning', 5)])

    for key, shade in [('white', '#f4f4f4'), ('red', '#e06060'), ('blue', '#7fb2ff'), ('green', '#7fd8a0'), ('pink', '#f5a0c0'),
                       ('purple', '#b59ae8'), ('teal', '#7fd8d8')]:
        add(f'floor_lamp_{key}', 'Floor lamp', 'Warm light for late evenings. Eyes get less tired.', 'Lamp', 70, (32, 32), 74,
            floor_lamp(shade), [('Comfort', 5)], model='floor_lamp', color=(COLORS[key][0], shade))
    for key, glow in [('yellow', '#fff3c4'), ('pink', '#ffd6e8'), ('blue', '#d6ecff'), ('green', '#dcffe4')]:
        add(f'globe_lamp_{key}', 'Globe lamp', 'A round glowing lamp. Soft light makes the office cozy.', 'Lamp', 90, (32, 32), 72,
            globe_lamp(glow), [('Comfort', 5), ('Mood', 3)], model='globe_lamp', color=(COLORS[key][0], glow))

    colors('beanbag', 'Beanbag', ['red', 'blue', 'green', 'yellow', 'pink', 'gray', 'orange', 'teal', 'black'], colored_beanbag,
           description='A cozy beanbag chair. Perfect for a quick rest or a brainstorm.', category='Pouf', price=110,
           footprint=(32, 32), height=26, bonuses=[('Rest', 5), ('Mood', 5)])
    colors('pouf', 'Pouf', ['red', 'blue', 'yellow', 'pink', 'purple', 'gray', 'green', 'walnut'], pouf,
           description='A soft round pouf. A seat for a quick chat or a coffee break.', category='Pouf', price=60,
           footprint=(32, 32), height=22, bonuses=[('Rest', 3), ('Mood', 3)])

    colors('armchair', 'Armchair', ['gray', 'blue', 'green', 'walnut', 'pink', 'yellow', 'teal', 'black'], armchair,
           description='A deep soft armchair. The best place to read docs or nap a little.', category='Sofa', price=220,
           footprint=(32, 32), height=34, bonuses=[('Rest', 10)])
    colors('bench', 'Bench', ['walnut', 'white', 'black', 'teal'], bench,
           description='A simple bench for quick breaks and chats.', category='Sofa', price=90,
           footprint=(64, 16), height=16, bonuses=[('Rest', 5)])
    colors('wardrobe', 'Wardrobe', ['white', 'walnut', 'black', 'gray', 'blue', 'green'], wardrobe,
           description='A tall wardrobe for coats, boxes and spare chargers.', category='Storage', price=240,
           footprint=(32, 24), height=84, bonuses=[('Teamwork', 5), ('Comfort', 3)])
    colors('drawers', 'Chest of drawers', ['white', 'walnut', 'black', 'gray', 'pink', 'yellow'], drawers,
           description='A low chest of drawers. Office supplies always at hand.', category='Storage', price=130,
           footprint=(32, 24), height=38, bonuses=[('Teamwork', 3), ('WorkSpeed', 2)])
    colors('coffee_table', 'Coffee table', ['walnut', 'white', 'black'], coffee_table,
           description='A low table for coffee and magazines. Breaks feel longer.', category='Other', price=140,
           footprint=(48, 32), height=24, bonuses=[('Rest', 5)])
    colors('round_table', 'Round table', ['walnut', 'white', 'black'], round_table,
           description='A round table for small talks. No head of the table, everyone is equal.', category='Other',
           price=260, footprint=(32, 32), height=34, bonuses=[('Teamwork', 8)])
    colors('arcade', 'Arcade machine', ['red', 'blue', 'purple', 'black'], arcade,
           description='Retro games for breaks. Nothing lifts the mood like a high score.', category='Fun', price=600,
           footprint=(32, 34), height=84, bonuses=[('Mood', 12)])
    colors('punching_bag', 'Punching bag', ['red', 'blue', 'black'], punching_bag,
           description='Hit it after a bad code review. Stress goes away.', category='Fun', price=280,
           footprint=(32, 32), height=78, bonuses=[('Mood', 8), ('Energy', 5)])
    singles = [
        ('meeting_table', 'Meeting table', 'A big table for meetings and plannings. The whole team at one table.', 'Other', 500,
         (96, 64), 36, meeting_table, [('Teamwork', 15)]),
        ('flipchart', 'Flipchart', 'Big paper and markers. Ideas look better when you draw them.', 'Other', 120,
         (32, 32), 64, flipchart, [('Teamwork', 6)]),
        ('globe', 'Globe', 'A desk globe on a wooden stand. Dream about clients all over the world.', 'Other', 150,
         (32, 32), 50, globe, [('Learning', 4), ('Mood', 3)]),
        ('trophy_cabinet', 'Trophy cabinet', 'Shiny awards for every shipped release. Pride in every glance.', 'Other', 420,
         (40, 20), 75, trophy_cabinet, [('Mood', 8), ('Reputation', 5)]),
        ('air_conditioner', 'Air conditioner', 'Cool air on hot days. Nobody wants to code in a sauna.', 'Other', 400,
         (28, 24), 70, air_conditioner, [('Comfort', 10), ('Energy', 5)]),
        ('standing_fan', 'Standing fan', 'A cheap breeze for hot afternoons.', 'Other', 80, (32, 32), 70, standing_fan,
         [('Comfort', 5)]),
        ('fridge', 'Fridge', 'Cold drinks and lunch boxes. Fewer trips outside.', 'Other', 320, (28, 28), 82, fridge,
         [('Energy', 10)]),
        ('coat_rack', 'Coat rack', 'A place for coats and umbrellas. A small thing that feels nice.', 'Other', 50, (32, 32), 78,
         coat_rack2, [('Comfort', 3)]),
        ('trash_bin', 'Trash bin', 'Keeps the floor clean. A clean office is a happy office.', 'Other', 20, (32, 32), 24,
         trash_bin2, [('Mood', 2)]),
        ('printer_3d', '3D printer', 'Prints prototypes and little toys for the team.', 'Other', 550, (32, 32), 48, printer_3d,
         [('WorkSpeed', 5), ('Learning', 3)]),
        ('copier', 'Copier', 'A big office copier. Scans, prints and copies in seconds.', 'Other', 260, (40, 36), 40, copier,
         [('WorkSpeed', 4)]),
        ('ping_pong_table', 'Ping pong table', 'Fast games between sprints. Great for team spirit.', 'Fun', 700, (96, 60), 33,
         ping_pong, [('Mood', 15), ('Teamwork', 5)]),
        ('foosball', 'Foosball table', 'Spin the rods and shout GOAL. The best way to settle arguments.', 'Fun', 450, (64, 32), 37,
         foosball, [('Mood', 10), ('Teamwork', 5)]),
        ('jukebox', 'Jukebox', 'Old songs, new code. Music makes the day go faster.', 'Fun', 480, (32, 24), 72, jukebox,
         [('Mood', 10)]),
        ('treadmill', 'Treadmill', 'A quick run between meetings. Fresh head, fresh ideas.', 'Fun', 520, (32, 64), 50, treadmill,
         [('Energy', 12)]),
        ('aquarium', 'Aquarium', 'Colorful fish swimming slowly. Watching them calms the mind.', 'Fun', 380, (48, 24), 58,
         aquarium, [('Mood', 10)]),
        ('tv_stand', 'TV stand', 'A big TV for demos and movie nights.', 'Fun', 520, (64, 24), 58, tv_stand,
         [('Rest', 10), ('Mood', 5)]),
    ]
    for item_id, name, desc, category, price, footprint, height, draw, bonuses in singles:
        add(item_id, name, desc, category, price, footprint, height, draw, bonuses)

    terracotta, white_pot = '#c0683a', '#e9ecf1'
    plant_rows = [
        ('plant_small', 'Small plant', 'A small green friend for any desk corner.', 50, 30, plant_small(terracotta), [('Mood', 3)]),
        ('cactus', 'Cactus', 'Needs almost no care. Perfect for busy developers.', 45, 46, cactus(terracotta), [('Mood', 3)]),
        ('palm', 'Palm', 'A little bit of vacation right in the office.', 130, 60, palm(terracotta), [('Mood', 8)]),
        ('ficus', 'Ficus tree', 'A big leafy tree. Fresh air for the whole room.', 180, 80, ficus(terracotta), [('Mood', 10)]),
        ('monstera', 'Monstera', 'Huge split leaves. The most stylish plant in town.', 150, 50, monstera(white_pot), [('Mood', 8)]),
    ]
    for item_id, name, desc, price, height, draw, bonuses in plant_rows:
        add(item_id, name, desc, 'Plant', price, (32, 32), height, draw, bonuses)
    for key, petals in [('red', '#e04848'), ('yellow', '#f2c84b'), ('pink', '#f5a0c0')]:
        add(f'flowers_{key}', 'Flowers', 'Bright flowers that make everyone smile.', 'Plant', 65, (32, 32), 32,
            flowers(white_pot, petals), [('Mood', 5)], model='flowers', color=(COLORS[key][0], petals))

    return items


VARIANTS = build_variants()
