"""Themed isometric rooms in the detailed style (thick floor slab, protruding windows/doors) + room icons."""
import os, random
from PIL import Image, ImageDraw
from iso import Layer, outline, crop, adj, col
from rooms import (floor_wood, floor_checker, floor_carpet, floor_concrete, floor_metal, floor_tiles_grid,
                   pat_brick, pat_server, T, TH, PAD)
from furniture import FURNITURE

FN = {n: (f, fp, h) for n, f, fp, h in FURNITURE}


class SL(Layer):
    def __init__(self, w, h, ox, oy, s=1.0):
        super().__init__(w, h, ox, oy)
        self.s = s

    def W(self, a, b, h):
        a += self.A
        b += self.B
        return (round(self.ox + (a - b) * self.s), round(self.oy + ((a + b) / 2 - h) * self.s))

    def ellipse(self, a, b, h, rx, ry, c):
        x, y = self.P(a, b, h)
        rx, ry = max(1, round(rx * self.s)), max(1, round(ry * self.s))
        self.d.ellipse([x - rx, y - ry, x + rx, y + ry], fill=col(c))


# ---------- wall finishes ----------
def lower_panels(L, N, M, c, H, wood):
    wood = col(wood)
    L._fb(0, 0, N * T, 6, 44, wood)
    L._fa(0, 0, M * T, 6, 44, adj(wood, 0.8))
    for a in range(16, N * T, 16):
        L.line((a, 0, 8), (a, 0, 42), adj(wood, 0.8))
    for b in range(16, M * T, 16):
        L.line((0, b, 8), (0, b, 42), adj(wood, 0.68))
    L._fb(0, 0, N * T, 44, 47, adj(wood, 1.2))
    L._fa(0, 0, M * T, 44, 47, adj(wood, 0.95))


def lower_stripe(L, N, M, c, H, stripe):
    L._fb(0, 0, N * T, 6, 44, adj(c, 0.88))
    L._fa(0, 0, M * T, 6, 44, adj(c, 0.72))
    L._fb(0, 0, N * T, 44, 47, stripe)
    L._fa(0, 0, M * T, 44, 47, adj(col(stripe), 0.85))


def full_panels(L, N, M, c, H, _=None):
    m = adj(c, 0.85)
    for a in range(16, N * T, 16):
        L.line((a, 0, 6), (a, 0, H - 8), m)
    for b in range(16, M * T, 16):
        L.line((0, b, 6), (0, b, H - 8), adj(m, 0.85))
    L._fb(0, 0, N * T, 48, 50, adj(c, 0.75))
    L._fa(0, 0, M * T, 48, 50, adj(c, 0.65))


def crown(L, N, M, c, H):
    L._fb(0, 0, N * T, H - 8, H - 6, adj(c, 0.88))
    L._fa(0, 0, M * T, H - 8, H - 6, adj(c, 0.72))


# ---------- protruding window / door ----------
def window3d(L, a0, a1, h0=40, h1=104, frame='#f4f4f4', sky='#8fd0f2', d=4, panes=2):
    L._fb(0, a0, a1, h0, h1, adj(col(sky), 0.8))
    L._fb(0, a0 + 2, a1 - 2, h0 + 2, h1 - 2, sky)
    for k in range(3):
        L.line((a0 + 8 + k * 4, 0, h1 - 8), (a0 + 18 + k * 4, 0, h1 - 20), adj(col(sky), 1.25))
    step = (a1 - a0) / panes
    for i in range(1, panes):
        x = int(a0 + i * step)
        x -= x % 2
        L._box(x - 2, 0, x + 2, 2, h0, h1, frame, edge=False)
    hm = (h0 + h1) // 2
    L._box(a0, 0, a1, 2, hm - 2, hm + 2, frame, edge=False)
    L._box(a0 - 4, 0, a0, d, h0 - 2, h1 + 4, frame)
    L._box(a1, 0, a1 + 4, d, h0 - 2, h1 + 4, frame)
    L._box(a0 - 4, 0, a1 + 4, d, h1, h1 + 4, frame)
    L._box(a0 - 6, 0, a1 + 6, d + 4, h0 - 4, h0, frame)


def big_window3d(L, a0, a1, h0=24, h1=112, frame='#2e313b', sky='#8fd0f2', d=4):
    L._fb(0, a0, a1, h0, h1, sky)
    rnd = random.Random(2)
    x = a0
    while x < a1 - 4:
        w = rnd.randint(6, 12)
        hh = rnd.randint(10, 36)
        L._fb(0, x, min(x + w, a1), h0, h0 + hh, adj(col(sky), 0.72))
        x += w + 1
    for x in range(a0 + 6, a1 - 10, 24):
        L.line((x, 0, h1 - 8), (x + 10, 0, h1 - 26), adj(col(sky), 1.25))
    for x in range(a0 + 24, a1 - 4, 24):
        L._box(x - 2, 0, x + 2, 2, h0, h1, frame, edge=False)
    L._box(a0 - 4, 0, a0, d, h0 - 2, h1 + 4, frame)
    L._box(a1, 0, a1 + 4, d, h0 - 2, h1 + 4, frame)
    L._box(a0 - 4, 0, a1 + 4, d, h1, h1 + 4, frame)
    L._box(a0 - 6, 0, a1 + 6, d + 4, h0 - 4, h0, frame)


def door3d(L, b0, w=30, c='#8a5a32', casing='#b07a48', d=4, glass=False):
    c = col(c)
    L._fa(0, b0, b0 + w, 0, 78, adj(c, 0.7))
    L._fa(0, b0 + 1, b0 + w - 1, 0, 77, c)
    if glass:
        L._fa(0, b0 + 5, b0 + w - 5, 30, 70, '#8fd0f2')
    else:
        for h0, h1 in ((8, 36), (44, 72)):
            L._box(0, b0 + 5, 1, b0 + w - 5, h0, h1, adj(c, 1.12), edge=False)
    L._box(0, b0 + w - 7, 3, b0 + w - 4, 38, 41, '#f2c84b', edge=False)
    L._box(0, b0 - 4, d, b0, 0, 82, casing)
    L._box(0, b0 + w, d, b0 + w + 4, 0, 82, casing)
    L._box(0, b0 - 4, d, b0 + w + 4, 78, 82, casing)
    L._box(0, b0 - 6, d + 2, b0 + w + 6, 82, 85, adj(col(casing), 1.15))


# ---------- room builder ----------
def build(spec, L, N, M, H, icon=False):
    FT = 10
    slab = spec['slab']
    L._box(-TH, -TH, N * T, M * T, -FT, 0, slab, top=adj(col(slab), 1.1), edge=False)
    if not icon:
        for a in range(-TH + 12, N * T, 12):
            L.line((a, M * T, -FT + 1), (a, M * T, -1), adj(col(slab), 0.85))
        for b in range(-TH + 12, M * T, 12):
            L.line((N * T, b, -FT + 1), (N * T, b, -1), adj(col(slab), 0.7))
    L.poly([(-TH, M * T, 0), (N * T, M * T, 0), (N * T, M * T, -2), (-TH, M * T, -2)], adj(col(slab), 1.25))
    L.poly([(N * T, -TH, 0), (N * T, M * T, 0), (N * T, M * T, -2), (N * T, -TH, -2)], adj(col(slab), 1.05))
    if icon:
        f1, f2 = spec['floor_cols']
        L.poly([(0, 0, 0), (N * T, 0, 0), (N * T, M * T, 0), (0, M * T, 0)], f1)
    else:
        spec['floor'](L, N, M)
    c = col(spec['wall'])
    L._box(-TH, -TH, N * T, 0, 0, H, c, top=adj(c, 1.25))
    L._box(-TH, 0, 0, M * T, 0, H, c, top=adj(c, 1.25))
    L._fb(0, 0, N * T, 0, 6, spec['base'])
    L._fa(0, 0, M * T, 0, 6, adj(col(spec['base']), 0.85))
    if spec.get('finish') and not icon:
        fn, arg = spec['finish']
        fn(L, N, M, c, H, arg)
    elif spec.get('finish') and icon:
        fn, arg = spec['finish']
        if fn in (lower_panels, lower_stripe):
            fn(L, N, M, c, H, arg)
    if not icon:
        crown(L, N, M, c, H)
        for w in spec.get('windows', []):
            (big_window3d if w[0] == 'big' else window3d)(L, w[1], w[2], **w[3] if len(w) > 3 else {})
        b0, dc, cas = spec['door'][:3]
        door3d(L, b0, 30, dc, cas, glass=spec['door'][3] if len(spec['door']) > 3 else False)


def ao(L, N, M):
    o = Layer(L.im.width, L.im.height, L.ox, L.oy)
    if isinstance(L, SL):
        o = SL(L.im.width, L.im.height, L.ox, L.oy, L.s)
    o.poly([(0, 0, 0), (N * T, 0, 0), (N * T, 8, 0), (0, 8, 0)], (36, 24, 43, 45))
    o.poly([(0, 0, 0), (8, 0, 0), (8, M * T, 0), (0, M * T, 0)], (36, 24, 43, 60))
    return o.im


def wrap(fn, *a):
    return lambda L, N, M: fn(L, N, M, *a)


ROOMS = [
    dict(name='01_garage', title='Гараж', N=5, M=5,
         floor=floor_concrete, floor_cols=('#9a9a96', '#888884'), slab='#7c7c78',
         wall='#b65a42', base='#5a3a30', finish=(lambda L, N, M, c, H, _: pat_brick(L, N, M, c, H), None),
         windows=[('n', 56, 104, dict(frame='#5a606c'))], door=(96, '#7c8aa3', '#5a606c'), item=('desk_laptop', 28, 22)),
    dict(name='02_office', title='Офис', N=7, M=7,
         floor=wrap(floor_wood, '#c99460', '#b07a48'), floor_cols=('#c99460', '#b07a48'), slab='#b07a48',
         wall='#f2d28a', base='#8a5a32', finish=(lower_panels, '#b07a48'),
         windows=[('n', 64, 120), ('n', 152, 208)], door=(150, '#8a5a32', '#b07a48'), item=('desk_computer', 28, 22)),
    dict(name='03_meeting_room', title='Переговорная', N=6, M=6,
         floor=wrap(floor_carpet, '#5d6b85', '#6a7893'), floor_cols=('#5d6b85', '#6a7893'), slab='#4a4a56',
         wall='#3d8f8a', base='#24323a', finish=(full_panels, None),
         windows=[('big', 24, 168)], door=(140, '#6b4a2e', '#3a2618'), item=('meeting_table', 8, 8)),
    dict(name='04_kitchen', title='Кухня', N=6, M=6,
         floor=wrap(floor_checker, '#eae4d6', '#c9c1ae'), floor_cols=('#eae4d6', '#c9c1ae'), slab='#a8a090',
         wall='#f2c84b', base='#8a5a32', finish=(lower_stripe, '#d2504a'),
         windows=[('n', 100, 156)], door=(130, '#d2504a', '#f4f4f4'), item=('kitchen_counter', 28, 4)),
    dict(name='05_server_room', title='Серверная', N=5, M=5,
         floor=floor_metal, floor_cols=('#6f7684', '#5a606c'), slab='#3a3e4a',
         wall='#3a3e4a', base='#1a1c22', finish=(lambda L, N, M, c, H, _: pat_server(L, N, M, c, H), None),
         windows=[], door=(100, '#6c7280', '#2e313b', True), item=('server_rack', 16, 4)),
    dict(name='06_ceo_office', title='Кабинет CEO', N=7, M=7,
         floor=wrap(floor_carpet, '#8a2f35', '#9a3a40'), floor_cols=('#8a2f35', '#9a3a40'), slab='#5a3a22',
         wall='#6b4a2e', base='#2a1a10', finish=(full_panels, None),
         windows=[('big', 32, 200)], door=(160, '#3a2618', '#8a5a32'), item=('bookshelf', 28, 4)),
    dict(name='07_game_room', title='Игровая', N=6, M=6,
         floor=wrap(floor_tiles_grid, '#3a3f5c', '#4a5070'), floor_cols=('#3a3f5c', '#4a5070'), slab='#2a2d40',
         wall='#7b55c7', base='#24182b', finish=(lower_stripe, '#5ce08a'),
         windows=[('n', 120, 170, dict(frame='#2a2a32'))], door=(40, '#2a2a32', '#5a606c'), item=('ping_pong_table', 0, 2)),
    dict(name='08_lounge', title='Лаунж', N=6, M=6,
         floor=wrap(floor_wood, '#d9b07a', '#c49660'), floor_cols=('#d9b07a', '#c49660'), slab='#b07a48',
         wall='#e8dcc8', base='#6b4a2e', finish=(lower_panels, '#6b8f6e'),
         windows=[('n', 40, 96), ('n', 120, 176)], door=(140, '#6b4a2e', '#c49660'), item=('sofa', 0, 16)),
]


def render_room(spec):
    N, M, H = spec['N'], spec['M'], 128
    w = (N + M) * T + 2 * PAD + 2 * TH
    h = H + (N + M) * T // 2 + TH + 2 * PAD + 20
    L = Layer(w, h, PAD + TH + M * T, PAD + H + TH)
    build(spec, L, N, M, H)
    im = outline(L.im)
    im.alpha_composite(ao(L, N, M))
    return crop(im)


# ---------- icon: mini room (2x2) with the signature item, scaled into a card ----------
CARD = 64


def mini_room(spec, s=0.42):
    N = M = 2
    H = 72
    name, A, B = spec['item']
    f, (fa, fb), _ = FN[name]
    N = max(2, (fa + A + T - 1) // T)
    M = max(2, (fb + B + T - 1) // T)
    w = int(((N + M) * T + 2 * TH + 16) * s) + 8
    h = int((H + (N + M) * T / 2 + TH + 24) * s) + 8
    ox, oy = 4 + (TH + M * T + 4) * s, 4 + (H + TH + 4) * s
    L = SL(w, h, ox, oy, s)
    build(spec, L, N, M, H, icon=True)
    room = outline(L.im)
    it = SL(w, h, ox, oy, s)
    it.A, it.B = A, B
    f(it)
    room.alpha_composite(outline(it.im))
    return crop(room)


def card(sprite):
    im = Image.new('RGBA', (CARD, CARD), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle([0, 0, CARD - 1, CARD - 1], radius=6, fill=col('#24182b'))
    d.rounded_rectangle([1, 1, CARD - 2, CARD - 2], radius=5, fill=col('#2a4f9a'))
    d.rounded_rectangle([1, 1, CARD - 2, CARD - 3], radius=5, fill=col('#3b6fd1'))
    d.rounded_rectangle([4, 4, CARD - 5, CARD - 6], radius=3, fill=col('#dfe8f8'))
    d.rectangle([6, 5, CARD - 7, 6], fill=col('#f4f8ff'))
    im.alpha_composite(sprite, ((CARD - sprite.width) // 2, (CARD - 3 - sprite.height) // 2 + 1))
    return im


def fit_icon(spec):
    for s in (0.42, 0.38, 0.34, 0.3, 0.27, 0.24):
        m = mini_room(spec, s)
        if m.width <= 54 and m.height <= 50:
            return m
    return m


