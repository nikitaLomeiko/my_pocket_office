"""Office furniture. Each item draws in local coords; front = plane b=max (faces lower-left)."""
import random
from iso import adj

WOOD = '#b07a48'
WOOD_D = '#8a5a32'
METAL = '#8d95a3'
DARK = '#2e313b'


def desk(L, a=64, d=32):
    L.box(0, 0, 4, d, 0, 26, WOOD_D)
    L.box(4, 0, a - 4, 4, 8, 26, WOOD_D)
    L.box(a - 4, 0, a, d, 0, 26, WOOD_D)
    L.box(0, 0, a, d, 26, 30, WOOD)


def monitor_front(L, x=16):
    L.box(x + 12, 8, x + 20, 14, 30, 38, DARK)
    L.box(x, 6, x + 32, 10, 36, 58, '#1d2028')
    L.front(10, x + 2, x + 30, 38, 56, '#1f3b6e')
    rnd = random.Random(x)
    for i, h in enumerate(range(53, 40, -3)):
        w = rnd.randint(6, 20)
        c = ['#5ce08a', '#f2c84b', '#7fb2ff', '#e06a9a'][i % 4]
        L.front(10, x + 4 + (i % 2) * 3, x + 4 + (i % 2) * 3 + w, h - 1, h, c)


def monitor_back(L, x=16):
    L.box(x + 12, 18, x + 20, 24, 30, 38, DARK)
    L.box(x, 14, x + 32, 18, 36, 58, '#3a3e4a')
    L.front(18, x + 14, x + 18, 45, 49, '#8d95a3')


def keyboard(L, a0, b0):
    L.box(a0, b0, a0 + 24, b0 + 6, 30, 31, '#d9dce3')
    for i in range(4):
        L.front(b0 + 6, a0 + 2 + i * 6, a0 + 5 + i * 6, 30, 31, '#9aa3b5')


def mug(L, a0, b0, c='#ffffff'):
    L.box(a0, b0, a0 + 4, b0 + 4, 30, 36, c)


def desk_computer(L):
    desk(L)
    monitor_front(L)
    keyboard(L, 20, 18)
    mug(L, 52, 16, '#e04848')


def desk_computer_back(L):
    desk(L)
    keyboard(L, 20, 4)
    monitor_back(L)
    mug(L, 52, 6)


def desk_laptop(L):
    desk(L)
    L.box(18, 10, 42, 24, 30, 31, '#b9bfca')
    L.box(18, 8, 42, 10, 31, 48, '#b9bfca')
    L.front(10, 20, 40, 33, 46, '#2d6fd6')
    L.box(48, 8, 60, 22, 30, 32, '#f4f4f4')
    L.box(6, 18, 12, 24, 30, 36, '#3aa66a')


def chair(L, c='#3b6fd1'):
    L.box(8, 8, 24, 24, 0, 2, DARK)
    L.box(14, 14, 18, 18, 2, 12, '#555a66')
    L.box(4, 4, 28, 8, 14, 38, c)
    L.box(4, 6, 28, 28, 12, 17, c)
    L.box(2, 10, 6, 24, 17, 21, '#2a2a32')
    L.box(26, 10, 30, 24, 17, 21, '#2a2a32')


def bookshelf(L):
    L.box(0, 0, 48, 16, 0, 84, WOOD_D)
    rnd = random.Random(7)
    rows = [(4, 22), (26, 44), (48, 66), (70, 80)]
    colors = ['#d2504a', '#3b6fd1', '#3aa66a', '#f2c84b', '#7b55c7', '#e8893a', '#f4f4f4', '#2fa5a8']
    for h0, h1 in rows:
        L.front(16, 3, 45, h0, h1, '#4a2f1a')
        x = 4
        while x < 42:
            w = rnd.choice([2, 3, 4])
            if x + w > 44:
                break
            if rnd.random() < 0.15:
                x += w
                continue
            L.front(16, x, x + w, h0, h0 + rnd.randint(h1 - h0 - 7, h1 - h0 - 2), rnd.choice(colors))
            x += w


def plant(L, big=False):
    L.box(8, 8, 24, 24, 0, 14, '#c0683a')
    L.topr(14, 10, 10, 22, 22, '#4a2f1a')
    L.box(15, 15, 17, 17, 14, 24 if big else 20, '#2f7d46')
    rnd = random.Random(3 if big else 5)
    s = 1.35 if big else 1.0
    greens = ['#2f7d46', '#3aa66a', '#5cc47e']
    for i in range(16 if big else 10):
        a, b = 16 + rnd.randint(-6, 6), 16 + rnd.randint(-6, 6)
        h = 18 + int(rnd.randint(0, 18) * s)
        L.ellipse(a, b, h, int(rnd.randint(5, 7) * s), int(rnd.randint(4, 5) * s), greens[i % 3])


def water_cooler(L):
    L.box(8, 8, 26, 26, 0, 34, '#d9dce3')
    L.front(26, 11, 15, 22, 26, '#3b6fd1')
    L.front(26, 19, 23, 22, 26, '#e04848')
    L.front(26, 11, 23, 8, 10, '#8d95a3')
    L.box(10, 10, 24, 24, 34, 54, '#8fd0f2', top='#bfe6fa')
    L.box(14, 14, 20, 20, 54, 57, '#3b6fd1')


def kitchen_counter(L):
    L.box(0, 0, 64, 24, 0, 28, '#f4f4f4')
    for x0 in (2, 22, 42):
        L.front(24, x0, x0 + 18, 3, 25, '#e3e5ea')
        L.front(24, x0 + 8, x0 + 10, 18, 20, '#8d95a3')
    L.box(-2, -2, 66, 26, 28, 31, '#6c7280')
    # coffee machine
    L.box(4, 2, 22, 16, 31, 52, '#2a2a32')
    L.front(16, 7, 19, 44, 49, '#d2504a')
    L.front(16, 9, 17, 33, 40, '#1a1a20')
    L.box(11, 10, 15, 14, 31, 36, '#ffffff')
    # microwave
    L.box(30, 2, 58, 18, 31, 47, '#d9dce3')
    L.front(18, 32, 50, 34, 45, '#2a2a32')
    L.front(18, 52, 56, 36, 44, '#9aa3b5')


def sofa(L, c='#d2504a'):
    for a0, b0 in ((2, 2), (58, 2), (2, 22), (58, 22)):      # four legs
        L.box(a0, b0, a0 + 4, b0 + 4, 0, 4, DARK)
    L.box(0, 0, 64, 28, 4, 14, c)                            # base
    L.box(0, 0, 64, 9, 14, 34, c)                            # backrest, full width
    L.box(6, 9, 32, 26, 14, 18, adj(c, 1.08))                # cushions
    L.box(32, 9, 58, 26, 14, 18, adj(c, 1.08))
    L.box(0, 9, 6, 28, 14, 26, adj(c, 0.95))                 # arms in front of the backrest
    L.box(58, 9, 64, 28, 14, 26, adj(c, 0.95))


def meeting_table(L):
    for a0, b0 in ((4, 4), (88, 4), (4, 56), (88, 56)):
        L.box(a0, b0, a0 + 4, b0 + 4, 0, 26, '#5a3a22')
    L.box(0, 0, 96, 64, 26, 30, '#6b4a2e')
    L.box(30, 20, 50, 34, 30, 31, '#f4f4f4')
    L.box(58, 30, 62, 34, 30, 36, '#ffffff')
    L.box(18, 40, 22, 44, 30, 36, '#f2c84b')


def whiteboard(L):
    L.box(4, 14, 8, 22, 0, 22, METAL)
    L.box(56, 14, 60, 22, 0, 22, METAL)
    L.box(0, 12, 64, 16, 20, 66, '#c9ced8')
    L.front(16, 2, 62, 22, 64, '#ffffff')
    # bar chart + line
    for i, hh in enumerate((10, 18, 14, 26)):
        L.front(16, 8 + i * 7, 13 + i * 7, 28, 28 + hh, ['#3b6fd1', '#3aa66a', '#f2c84b', '#d2504a'][i])
    for i in range(5):
        L.front(16, 40 + i * 4, 43 + i * 4, 40 + i * 4, 42 + i * 4, '#d2504a')
    L.front(16, 40, 58, 30, 31, '#24182b')
    L.box(20, 16, 44, 20, 20, 22, '#8d95a3')


def server_rack(L):
    L.box(0, 0, 32, 32, 0, 100, '#2a2d36')
    rnd = random.Random(11)
    for i, h in enumerate(range(8, 92, 12)):
        L.front(32, 3, 29, h, h + 9, '#3a3e4a')
        L.front(32, 5, 20, h + 3, h + 5, '#1a1c22')
        for k in range(3):
            c = rnd.choice(['#5ce08a', '#5ce08a', '#7fb2ff', '#f2c84b', '#e04848'])
            L.front(32, 22 + k * 2, 23 + k * 2, h + 4, h + 6, c)
    L.side(32, 4, 28, 10, 90, '#23262e')
    for h in range(14, 90, 6):
        L.side(32, 8, 24, h, h + 1, '#1a1c22')


def printer(L):
    L.box(0, 0, 32, 28, 0, 24, '#6c7280')
    L.front(28, 3, 29, 4, 20, '#5d636f')
    L.front(28, 14, 18, 11, 13, '#c9ced8')
    L.box(2, 2, 30, 26, 24, 38, '#e3e5ea')
    L.front(26, 6, 26, 28, 30, '#2a2a32')
    L.box(6, 4, 26, 16, 38, 40, '#ffffff')
    L.front(26, 22, 27, 32, 36, '#5ce08a')


def filing_cabinet(L):
    L.box(0, 0, 24, 26, 0, 54, '#7c8aa3')
    for h in (4, 20, 36):
        L.front(26, 2, 22, h, h + 14, '#6c7a93')
        L.front(26, 9, 15, h + 9, h + 11, '#c9ced8')


def trash_bin(L):
    L.box(8, 8, 22, 22, 0, 16, '#6c7280', top='#3a3e4a')
    L.ellipse(15, 15, 18, 3, 2, '#f4f4f4')


def floor_lamp(L):
    L.box(10, 10, 22, 22, 0, 2, DARK)
    L.box(15, 15, 17, 17, 2, 60, '#555a66')
    L.box(8, 8, 24, 24, 58, 74, '#f2d28a', top='#fff3c4')


def vending_machine(L):
    L.box(0, 0, 40, 30, 0, 92, '#d2504a')
    L.front(30, 3, 27, 22, 86, '#bfe6fa')
    rnd = random.Random(4)
    for h in range(26, 84, 12):
        L.front(30, 4, 26, 23 + (h - 26), 24 + (h - 26), '#8d95a3')
        for x in range(5, 25, 5):
            L.front(30, x, x + 3, h, h + 7, rnd.choice(['#f2c84b', '#3aa66a', '#7b55c7', '#e8893a', '#3b6fd1']))
    L.front(30, 29, 37, 50, 80, '#a83a35')
    L.front(30, 31, 35, 70, 76, '#2a2a32')
    L.front(30, 5, 25, 6, 14, '#2a2a32')


def fridge(L):
    L.box(0, 0, 28, 28, 0, 82, '#eef0f4')
    L.front(28, 1, 27, 54, 55, '#9aa3b5')
    L.front(28, 22, 24, 60, 72, '#8d95a3')
    L.front(28, 22, 24, 30, 48, '#8d95a3')
    L.front(28, 6, 12, 64, 70, '#f2c84b')


def beanbag(L, c='#7b55c7'):
    L.ellipse(16, 16, 8, 16, 11, adj(c, 0.85))
    L.ellipse(14, 14, 12, 13, 9, c)
    L.ellipse(10, 10, 15, 6, 4, adj(c, 1.2))


def coat_rack(L):
    L.box(10, 10, 22, 22, 0, 2, DARK)
    L.box(15, 15, 17, 17, 2, 70, WOOD_D)
    L.ellipse(14, 18, 52, 5, 9, '#3b6fd1')
    L.ellipse(19, 13, 56, 4, 7, '#d2504a')


def ping_pong(L):
    for a0, b0 in ((6, 6), (86, 6), (6, 50), (86, 50)):
        L.box(a0, b0, a0 + 4, b0 + 4, 0, 24, DARK)
    L.box(0, 0, 96, 60, 24, 27, '#2f7d46')
    L.topr(27, 47, 0, 49, 60, '#ffffff')
    L.topr(27, 0, 29, 96, 31, '#e8f0ea')
    L.box(47, -2, 49, 62, 27, 33, '#f4f4f4', edge=False)


def wall_tv(L):
    L.box(0, 12, 56, 16, 40, 74, '#1d2028')
    L.front(16, 2, 54, 42, 72, '#1f3b6e')
    for i, (w, c) in enumerate([(30, '#5ce08a'), (18, '#f2c84b'), (40, '#7fb2ff'), (24, '#e06a9a')]):
        L.front(16, 6, 6 + w, 66 - i * 6, 68 - i * 6, c)


def wall_clock(L):
    L.box(0, 14, 16, 16, 60, 76, '#ffffff')
    L.front(16, 7, 8, 68, 74, '#24182b')
    L.front(16, 8, 12, 67, 68, '#24182b')


def poster(L, c='#f2c84b'):
    L.front(16, 0, 28, 44, 80, '#24182b')
    L.front(16, 1, 27, 45, 79, c)
    L.front(16, 6, 22, 60, 72, '#ffffff')
    L.front(16, 9, 19, 63, 69, '#3b6fd1')
    L.front(16, 4, 24, 50, 54, '#24182b')


FURNITURE = [
    # name, function, footprint (a, b) in world units, height
    ('desk', desk, (64, 32), 30),
    ('desk_computer', desk_computer, (64, 32), 58),
    ('desk_computer_back', desk_computer_back, (64, 32), 58),
    ('desk_laptop', desk_laptop, (64, 32), 48),
    ('office_chair', chair, (32, 32), 38),
    ('bookshelf', bookshelf, (48, 16), 84),
    ('plant_small', plant, (32, 32), 50),
    ('plant_big', lambda L: plant(L, True), (32, 32), 72),
    ('water_cooler', water_cooler, (32, 32), 58),
    ('kitchen_counter', kitchen_counter, (64, 26), 52),
    ('sofa', sofa, (64, 28), 36),
    ('meeting_table', meeting_table, (96, 64), 36),
    ('whiteboard', whiteboard, (64, 22), 66),
    ('server_rack', server_rack, (32, 32), 100),
    ('printer', printer, (32, 28), 40),
    ('filing_cabinet', filing_cabinet, (24, 26), 54),
    ('trash_bin', trash_bin, (32, 32), 20),
    ('floor_lamp', floor_lamp, (32, 32), 74),
    ('vending_machine', vending_machine, (40, 30), 92),
    ('fridge', fridge, (28, 28), 82),
    ('beanbag', beanbag, (32, 32), 26),
    ('coat_rack', coat_rack, (32, 32), 70),
    ('ping_pong_table', ping_pong, (96, 60), 33),
    ('wall_tv', wall_tv, (56, 16), 74),
    ('wall_clock', wall_clock, (16, 16), 76),
    ('wall_poster', poster, (28, 16), 80),
]
