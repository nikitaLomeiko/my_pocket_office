"""Empty isometric office rooms: floor + left wall + right (back) wall."""
import random
from iso import Layer, adj, col, outline

T = 32          # world units per tile
WALL_H = 128
TH = 8          # wall thickness
PAD = 6


def make_layer(N, M, H=WALL_H):
    w = (N + M) * T + 2 * PAD + 2 * TH
    h = H + (N + M) * T // 2 + TH + 2 * PAD + 8
    ox = PAD + TH + M * T
    oy = PAD + H + TH
    return Layer(w, h, ox, oy)


# ---------- floors ----------
def floor_wood(L, N, M, c1='#c08a55', c2='#a87444'):
    L.poly([(0, 0, 0), (N * T, 0, 0), (N * T, M * T, 0), (0, M * T, 0)], c1)
    rnd = random.Random(1)
    for b in range(0, M * T, 8):
        L.line((0, b, 0), (N * T, b, 0), c2)
        off = rnd.randint(0, 40)
        for a in range(off, N * T, 48):
            L.line((a, b, 0), (a, b + 8, 0), c2)
    for b in range(4, M * T, 16):
        L.poly([(0, b, 0), (N * T, b, 0), (N * T, b + 4, 0), (0, b + 4, 0)], adj(c1, 1.04))


def floor_checker(L, N, M, c1='#eae4d6', c2='#c9c1ae', step=16):
    for i in range(0, N * T, step):
        for j in range(0, M * T, step):
            c = c1 if ((i + j) // step) % 2 == 0 else c2
            L.poly([(i, j, 0), (i + step, j, 0), (i + step, j + step, 0), (i, j + step, 0)], c)


def floor_carpet(L, N, M, c1='#5d6b85', dot='#6a7893'):
    L.poly([(0, 0, 0), (N * T, 0, 0), (N * T, M * T, 0), (0, M * T, 0)], c1)
    for i in range(2, N * T, 6):
        for j in range(2, M * T, 6):
            if (i // 6 + j // 6) % 2 == 0:
                x, y = L.W(i, j, 0)
                L.d.point((x, y), fill=col(dot))


def floor_concrete(L, N, M, c1='#9a9a96', c2='#888884'):
    L.poly([(0, 0, 0), (N * T, 0, 0), (N * T, M * T, 0), (0, M * T, 0)], c1)
    for k in range(T, N * T, 2 * T):
        L.line((k, 0, 0), (k, M * T, 0), c2)
    for k in range(T, M * T, 2 * T):
        L.line((0, k, 0), (N * T, k, 0), c2)
    rnd = random.Random(9)
    for _ in range(6):
        a, b = rnd.randint(10, N * T - 20), rnd.randint(10, M * T - 20)
        L.ellipse(a, b, 0, rnd.randint(4, 9), rnd.randint(2, 4), adj(c1, 0.9))


def floor_metal(L, N, M, c1='#6f7684', c2='#5a606c'):
    for i in range(0, N * T, 16):
        for j in range(0, M * T, 16):
            L.poly([(i, j, 0), (i + 16, j, 0), (i + 16, j + 16, 0), (i, j + 16, 0)], c1)
            L.line((i, j, 0), (i + 16, j, 0), c2)
            L.line((i, j, 0), (i, j + 16, 0), c2)
            for di, dj in ((3, 3), (13, 3), (3, 13), (13, 13)):
                x, y = L.W(i + di, j + dj, 0)
                L.d.point((x, y), fill=col('#9aa1ae'))


def floor_tiles_grid(L, N, M, c1, c2):
    L.poly([(0, 0, 0), (N * T, 0, 0), (N * T, M * T, 0), (0, M * T, 0)], c1)
    for k in range(T, N * T, T):
        L.line((k, 0, 0), (k, M * T, 0), c2)
    for k in range(T, M * T, T):
        L.line((0, k, 0), (N * T, k, 0), c2)


# ---------- walls ----------
def walls(L, N, M, c, H=WALL_H, pattern=None, base='#4a4a56'):
    c = col(c)
    # back-right wall (along a, at b<0) and left wall (along b, at a<0)
    L._box(-TH, -TH, N * T, 0, 0, H, c, top=adj(c, 1.25))
    L._box(-TH, 0, 0, M * T, 0, H, c, top=adj(c, 1.25))
    # baseboards
    L._fb(0, 0, N * T, 0, 6, base)
    L._fa(0, 0, M * T, 0, 6, adj(base, 0.85))
    if pattern:
        pattern(L, N, M, c, H)


def pat_brick(L, N, M, c, H):
    m = adj(c, 0.82)
    for h in range(14, H, 10):
        L.line((0, 0, h), (N * T, 0, h), m)
        L.line((0, 0, h), (0, M * T, h), adj(m, 0.85))
    for k, h in enumerate(range(6, H - 4, 10)):
        off = 0 if k % 2 == 0 else 10
        for a in range(off + 4, N * T, 20):
            L.line((a, 0, h), (a, 0, h + 8), m)
        for b in range(off + 4, M * T, 20):
            L.line((0, b, h), (0, b, h + 8), adj(m, 0.85))


def pat_panels(L, N, M, c, H):
    m = adj(c, 0.85)
    for a in range(16, N * T, 16):
        L.line((a, 0, 6), (a, 0, H), m)
    for b in range(16, M * T, 16):
        L.line((0, b, 6), (0, b, H), adj(m, 0.85))
    L._fb(0, 0, N * T, 48, 50, adj(c, 0.75))
    L._fa(0, 0, M * T, 48, 50, adj(c, 0.65))


def pat_stripe(L, N, M, c, H, stripe='#ffffff'):
    L._fb(0, 0, N * T, 6, 44, adj(c, 0.88))
    L._fa(0, 0, M * T, 6, 44, adj(c, 0.72))
    L._fb(0, 0, N * T, 44, 47, stripe)
    L._fa(0, 0, M * T, 44, 47, adj(col(stripe), 0.85))


def pat_server(L, N, M, c, H):
    m = adj(c, 1.25)
    for h in (30, 70, 110):
        L._fb(0, 0, N * T, h, h + 2, m)
        L._fa(0, 0, M * T, h, h + 2, adj(m, 0.85))


# ---------- wall decor ----------
def window_r(L, a0, a1, h0=40, h1=104, frame='#f4f4f4', sky='#8fd0f2'):
    L._fb(0, a0, a1, h0, h1, frame)
    L._fb(0, a0 + 3, a1 - 3, h0 + 4, h1 - 4, sky)
    mid = (a0 + a1) // 2
    L._fb(0, mid - 1, mid + 1, h0 + 4, h1 - 4, frame)
    L._fb(0, a0 + 3, a1 - 3, (h0 + h1) // 2 - 1, (h0 + h1) // 2 + 1, frame)
    for k in range(3):
        L.line((a0 + 6 + k * 4, 0, h1 - 8), (a0 + 14 + k * 4, 0, h1 - 18), adj(col(sky), 1.25))
    L._box(a0 - 2, 0, a1 + 2, 4, h0 - 4, h0, frame)


def window_l(L, b0, b1, h0=40, h1=104, frame='#f4f4f4', sky='#8fd0f2'):
    f2 = adj(col(frame), 0.82)
    L._fa(0, b0, b1, h0, h1, f2)
    L._fa(0, b0 + 3, b1 - 3, h0 + 4, h1 - 4, adj(col(sky), 0.85))
    mid = (b0 + b1) // 2
    L._fa(0, mid - 1, mid + 1, h0 + 4, h1 - 4, f2)
    L._fa(0, b0 + 3, b1 - 3, (h0 + h1) // 2 - 1, (h0 + h1) // 2 + 1, f2)
    L._box(0, b0 - 2, 4, b1 + 2, h0 - 4, h0, frame)


def door_l(L, b0, w=28, c='#8a5a32'):
    L._fa(0, b0 - 2, b0 + w + 2, 0, 80, '#3a2a20')
    L._fa(0, b0, b0 + w, 0, 78, c)
    L._fa(0, b0 + 3, b0 + w - 3, 44, 72, adj(col(c), 1.1))
    L._fa(0, b0 + 3, b0 + w - 3, 6, 38, adj(col(c), 1.1))
    L._fa(0, b0 + w - 6, b0 + w - 4, 38, 42, '#f2c84b')


def door_r(L, a0, w=28, c='#8a5a32'):
    L._fb(0, a0 - 2, a0 + w + 2, 0, 80, '#3a2a20')
    L._fb(0, a0, a0 + w, 0, 78, c)
    L._fb(0, a0 + 3, a0 + w - 3, 44, 72, adj(col(c), 1.1))
    L._fb(0, a0 + 3, a0 + w - 3, 6, 38, adj(col(c), 1.1))
    L._fb(0, a0 + w - 6, a0 + w - 4, 38, 42, '#f2c84b')


def big_window_r(L, a0, a1, h0=24, h1=116, frame='#2e313b', sky='#8fd0f2'):
    L._fb(0, a0, a1, h0, h1, frame)
    for x in range(a0 + 3, a1 - 3, 24):
        L._fb(0, x, min(x + 21, a1 - 3), h0 + 3, h1 - 3, sky)
        L.line((x + 3, 0, h1 - 8), (x + 12, 0, h1 - 26), adj(col(sky), 1.25))
    # city skyline silhouettes
    rnd = random.Random(2)
    x = a0 + 3
    while x < a1 - 6:
        w = rnd.randint(6, 12)
        hh = rnd.randint(10, 34)
        L._fb(0, x, min(x + w, a1 - 3), h0 + 3, h0 + 3 + hh, adj(col(sky), 0.72))
        x += w + 1
    for x in range(a0 + 24, a1 - 3, 24):
        L._fb(0, x - 3, x, h0 + 3, h1 - 3, frame)


ROOMS = {}


def room(name, N, M, floor, wall_c, pattern=None, decor=None, base='#4a4a56'):
    def build():
        L = make_layer(N, M)
        floor(L, N, M)
        walls(L, N, M, wall_c, pattern=pattern, base=base)
        if decor:
            decor(L)
        return L, outline(L.im)
    ROOMS[name] = (build, N, M)


room('01_garage_start', 5, 5, floor_concrete, '#b65a42', pat_brick,
     lambda L: (window_r(L, 52, 100, 56, 100, frame='#5a606c'), door_l(L, 90, 40, '#7c8aa3')),
     base='#5a3a30')
room('02_small_office', 5, 5, lambda L, N, M: floor_wood(L, N, M), '#e9dcc4', None,
     lambda L: (window_r(L, 40, 96), door_l(L, 100)))
room('03_open_space', 8, 8, lambda L, N, M: floor_wood(L, N, M, '#c9a173', '#b08a5e'), '#d7dde6',
     lambda L, N, M, c, H: pat_stripe(L, N, M, c, H, '#3b6fd1'),
     lambda L: (window_r(L, 32, 96), window_r(L, 128, 192), window_r(L, 160 + 64, 160 + 128),
                window_l(L, 40, 104), door_l(L, 180)))
room('04_meeting_room', 6, 6, lambda L, N, M: floor_carpet(L, N, M), '#3d8f8a', pat_panels,
     lambda L: (big_window_r(L, 24, 168), door_l(L, 140, 28, '#6b4a2e')), base='#24323a')
room('05_kitchen_lounge', 6, 6, lambda L, N, M: floor_checker(L, N, M), '#f2d28a',
     lambda L, N, M, c, H: pat_stripe(L, N, M, c, H, '#d2504a'),
     lambda L: (window_r(L, 100, 160), door_l(L, 130, 28, '#d2504a')))
room('06_server_room', 5, 5, floor_metal, '#3a3e4a', pat_server,
     lambda L: door_l(L, 110, 32, '#6c7280'), base='#1a1c22')
room('07_ceo_office', 7, 7, lambda L, N, M: floor_carpet(L, N, M, '#8a2f35', '#9a3a40'), '#6b4a2e',
     pat_panels, lambda L: (big_window_r(L, 32, 200), door_l(L, 160, 34, '#3a2618')), base='#2a1a10')
room('08_game_room', 6, 6, lambda L, N, M: floor_tiles_grid(L, N, M, '#3a3f5c', '#4a5070'), '#7b55c7',
     lambda L, N, M, c, H: pat_stripe(L, N, M, c, H, '#5ce08a'),
     lambda L: (window_r(L, 120, 170, frame='#2a2a32'), door_l(L, 40, 28, '#2a2a32')), base='#24182b')
