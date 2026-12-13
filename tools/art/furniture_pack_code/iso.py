"""Isometric pixel-art engine: 1 tile = 32 world units = 64x32 screen pixels."""
from PIL import Image, ImageDraw
import numpy as np

OUT = (0x24, 0x18, 0x2b, 255)


def hexc(h):
    return (int(h[1:3], 16), int(h[3:5], 16), int(h[5:7], 16), 255)


def adj(c, f):
    if isinstance(c, str):
        c = hexc(c)
    return tuple(max(0, min(255, int(v * f))) for v in c[:3]) + (255,)


def col(c):
    return hexc(c) if isinstance(c, str) else c


class Layer:
    def __init__(self, w, h, ox, oy):
        self.im = Image.new('RGBA', (w, h), (0, 0, 0, 0))
        self.d = ImageDraw.Draw(self.im)
        self.ox, self.oy = ox, oy
        self.A = self.B = 0
        self.swap = False

    # world -> screen
    def W(self, a, b, h):
        a += self.A
        b += self.B
        return (self.ox + a - b, self.oy + (a + b) // 2 - h)

    # local -> screen
    def P(self, a, b, h):
        if self.swap:
            a, b = b, a
        return self.W(a, b, h)

    def poly(self, pts, c):
        self.d.polygon([self.W(*p) for p in pts], fill=col(c))

    def line(self, p, q, c):
        self.d.line([self.W(*p), self.W(*q)], fill=col(c))

    # world-space primitives
    def _box(self, a0, b0, a1, b1, h0, h1, c, top=None, edge=True):
        c = col(c)
        t = col(top) if top else adj(c, 1.14)
        self.poly([(a1, b0, h1), (a1, b1, h1), (a1, b1, h0), (a1, b0, h0)], adj(c, 0.78))
        self.poly([(a0, b1, h1), (a1, b1, h1), (a1, b1, h0), (a0, b1, h0)], c)
        self.poly([(a0, b0, h1), (a1, b0, h1), (a1, b1, h1), (a0, b1, h1)], t)
        if edge and (a1 - a0) > 2 and (b1 - b0) > 2:
            hl = adj(t, 1.12)
            self.line((a0, b1, h1), (a1, b1, h1), hl)
            self.line((a1, b0, h1), (a1, b1, h1), hl)

    def _fa(self, av, b0, b1, h0, h1, c):
        self.poly([(av, b0, h1), (av, b1, h1), (av, b1, h0), (av, b0, h0)], c)

    def _fb(self, bv, a0, a1, h0, h1, c):
        self.poly([(a0, bv, h1), (a1, bv, h1), (a1, bv, h0), (a0, bv, h0)], c)

    # local-space primitives (respect swap)
    def box(self, a0, b0, a1, b1, h0, h1, c, top=None, edge=True):
        if self.swap:
            a0, b0, a1, b1 = b0, a0, b1, a1
        self._box(a0, b0, a1, b1, h0, h1, c, top, edge)

    def front(self, bv, a0, a1, h0, h1, c):
        """rect on the local front plane b=bv (lower-left facing)"""
        if self.swap:
            self._fa(bv, a0, a1, h0, h1, adj(c, 0.82))
        else:
            self._fb(bv, a0, a1, h0, h1, c)

    def side(self, av, b0, b1, h0, h1, c):
        """rect on the local side plane a=av (lower-right facing)"""
        if self.swap:
            self._fb(av, b0, b1, h0, h1, adj(c, 1.2))
        else:
            self._fa(av, b0, b1, h0, h1, c)

    def topr(self, hv, a0, b0, a1, b1, c):
        if self.swap:
            a0, b0, a1, b1 = b0, a0, b1, a1
        self.poly([(a0, b0, hv), (a1, b0, hv), (a1, b1, hv), (a0, b1, hv)], c)

    def ellipse(self, a, b, h, rx, ry, c):
        x, y = self.P(a, b, h)
        self.d.ellipse([x - rx, y - ry, x + rx, y + ry], fill=col(c))


def outline(im, color=OUT):
    a = np.array(im)
    alpha = a[:, :, 3] > 0
    pad = np.pad(alpha, 1)
    nb = pad[:-2, 1:-1] | pad[2:, 1:-1] | pad[1:-1, :-2] | pad[1:-1, 2:]
    edge = nb & ~alpha
    a[edge] = color
    return Image.fromarray(a)


def crop(im, pad=1):
    bb = im.getbbox()
    if not bb:
        return im
    x0, y0, x1, y1 = bb
    return im.crop((max(0, x0 - pad), max(0, y0 - pad), min(im.width, x1 + pad), min(im.height, y1 + pad)))
