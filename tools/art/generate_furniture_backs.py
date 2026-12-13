import random
import sys
from pathlib import Path

from PIL import Image

sys.path.insert(0, str(Path(__file__).resolve().parent / "furniture_pack_code"))

from iso import Layer, outline  # noqa: E402
from furniture import FURNITURE  # noqa: E402

OFFICE_DIR = Path(__file__).resolve().parents[2] / "PocketCompany" / "Assets" / "Resources" / "UI" / "Office"
SOURCE_SCALE = 2
ROUND_ITEMS = {'beanbag'}


def plant2(L, big=False):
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


FN = {n: (f, fp, h) for n, f, fp, h in FURNITURE}
FN['plant_big'] = (lambda L: plant2(L, True), (32, 32), 70)

ITEMS = ['desk_computer', 'desk_laptop', 'office_chair', 'bookshelf', 'plant_big', 'water_cooler', 'kitchen_counter',
         'sofa', 'whiteboard', 'server_rack', 'printer', 'filing_cabinet', 'vending_machine', 'beanbag', 'floor_lamp']


class Recorder:
    def __init__(self):
        self.calls = []

    def box(self, a0, b0, a1, b1, h0, h1, c, top=None, edge=True):
        self.calls.append(('box', (a0, b0, a1, b1, h0, h1, c), {'top': top, 'edge': edge}))

    def front(self, *args):
        self.calls.append(('front', args, {}))

    def side(self, *args):
        self.calls.append(('side', args, {}))

    def topr(self, hv, a0, b0, a1, b1, c):
        self.calls.append(('topr', (hv, a0, b0, a1, b1, c), {}))

    def ellipse(self, a, b, h, rx, ry, c):
        self.calls.append(('ellipse', (a, b, h, rx, ry, c), {}))


def rotate_half_turn(call, fa, fb):
    kind, args, kwargs = call
    if kind == 'box':
        a0, b0, a1, b1, h0, h1, c = args
        return kind, (fa - a1, fb - b1, fa - a0, fb - b0, h0, h1, c), kwargs
    if kind == 'topr':
        hv, a0, b0, a1, b1, c = args
        return kind, (hv, fa - a1, fb - b1, fa - a0, fb - b0, c), kwargs
    if kind == 'ellipse':
        a, b, h, rx, ry, c = args
        return kind, (fa - a, fb - b, h, rx, ry, c), kwargs
    return None


def bounds(call):
    kind, args, _ = call
    if kind == 'box':
        a0, b0, a1, b1, h0, h1, _ = args
        return a0, b0, a1, b1, h0, h1
    if kind == 'topr':
        hv, a0, b0, a1, b1, _ = args
        return a0, b0, a1, b1, hv, hv
    a, b, h = args[:3]
    return a, b, a, b, h, h


def is_behind(first, second):
    a0, b0, a1, b1, h0, h1 = bounds(first)
    c0, d0, c1, d1, g0, g1 = bounds(second)
    return a1 <= c0 or b1 <= d0 or h1 <= g0


def depth_sorted(calls):
    count = len(calls)
    after = [set() for _ in range(count)]
    incoming = [0] * count
    for i in range(count):
        for j in range(count):
            if i != j and is_behind(calls[i], calls[j]) and not is_behind(calls[j], calls[i]):
                if j not in after[i]:
                    after[i].add(j)
                    incoming[j] += 1
    ready = sorted(i for i in range(count) if incoming[i] == 0)
    order = []
    while ready:
        current = ready.pop(0)
        order.append(current)
        for nxt in sorted(after[current]):
            incoming[nxt] -= 1
            if incoming[nxt] == 0:
                ready.append(nxt)
                ready.sort()
    if len(order) != count:
        return calls
    return [calls[i] for i in order]


def render_back(name, swap):
    draw, (fa, fb), height = FN[name]
    recorder = Recorder()
    draw(recorder)
    if name in ROUND_ITEMS:
        calls = recorder.calls
    else:
        calls = [rotated for rotated in (rotate_half_turn(call, fa, fb) for call in recorder.calls) if rotated]
    wa, wb = (fb, fa) if swap else (fa, fb)
    layer = Layer(wa + wb + 24, height + (wa + wb) // 2 + 30, 12 + wb, 12 + height + 4)
    layer.swap = swap
    for kind, args, kwargs in depth_sorted(calls):
        getattr(layer, kind)(*args, **kwargs)
    image = outline(layer.im)
    x0, y0, x1, y1 = image.getbbox()
    cx0, cy0 = max(0, x0 - 1), max(0, y0 - 1)
    cropped = image.crop((cx0, cy0, min(image.width, x1 + 1), min(image.height, y1 + 1)))
    return cropped, (layer.ox - cx0, layer.oy - cy0)


def main():
    for name in ITEMS:
        anchors = []
        for swap, side in ((False, 'left'), (True, 'right')):
            sprite, anchor = render_back(name, swap)
            sprite.resize((sprite.width * SOURCE_SCALE, sprite.height * SOURCE_SCALE), Image.NEAREST).save(
                OFFICE_DIR / f"{name}_back_{side}.png")
            anchors.append(anchor)
        print(name, *anchors)


if __name__ == "__main__":
    main()
