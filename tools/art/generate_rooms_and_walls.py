import sys
from pathlib import Path

from PIL import Image, ImageDraw

sys.path.insert(0, str(Path(__file__).resolve().parent / "furniture_pack_code"))

import rooms_v2_lib as lib  # noqa: E402
from iso import Layer, adj, col, crop, outline  # noqa: E402
from rooms import T, TH, PAD  # noqa: E402

RESOURCES = Path(__file__).resolve().parents[2] / "PocketCompany" / "Assets" / "Resources" / "UI"
SHOP_ROOMS = RESOURCES / "Shop" / "Rooms"
SHOP_WALLS = RESOURCES / "Shop" / "Walls"
OFFICE_ROOMS = RESOURCES / "Office" / "Rooms"
OFFICE_WALLS = RESOURCES / "Office" / "Walls"

ROOM_SIZE = 7
FULL_WALL = 128
CUTAWAY_WALL = 16
SOURCE_SCALE = 2
LEFT_WALL_SHADE = 0.85

ROOM_IDS = {
    '01_garage': 'garage', '02_office': 'office', '03_meeting_room': 'meeting_room', '04_kitchen': 'kitchen',
    '05_server_room': 'server_room', '06_ceo_office': 'ceo_office', '07_game_room': 'game_room', '08_lounge': 'lounge',
}

WALL_ITEMS = {
    'window_white': ('back', 64, lambda L: lib.window3d(L, 6, 58)),
    'window_dark': ('back', 64, lambda L: lib.window3d(L, 6, 58, frame='#2a2a32')),
    'window_grey': ('back', 64, lambda L: lib.window3d(L, 6, 58, frame='#5a606c')),
    'window_panoramic': ('back', 160, lambda L: lib.big_window3d(L, 8, 152)),
    'door_wood': ('left', 48, lambda L: lib.door3d(L, 9, 30, '#8a5a32', '#b07a48')),
    'door_dark': ('left', 48, lambda L: lib.door3d(L, 9, 30, '#6b4a2e', '#3a2618')),
    'door_red': ('left', 48, lambda L: lib.door3d(L, 9, 30, '#d2504a', '#f4f4f4')),
    'door_glass': ('left', 48, lambda L: lib.door3d(L, 9, 30, '#6c7280', '#2e313b', glass=True)),
    'door_metal': ('left', 48, lambda L: lib.door3d(L, 9, 30, '#7c8aa3', '#5a606c')),
    'door_black': ('left', 48, lambda L: lib.door3d(L, 9, 30, '#2a2a32', '#5a606c')),
}


class Recorder(Layer):
    def __init__(self):
        super().__init__(1, 1, 0, 0)
        self.calls = []

    def _box(self, *args, **kwargs):
        self.calls.append(('_box', args, kwargs))

    def _fa(self, *args):
        self.calls.append(('_fa', args, {}))

    def _fb(self, *args):
        self.calls.append(('_fb', args, {}))

    def line(self, *args):
        self.calls.append(('line', args, {}))


def replay(calls, layer, swap, shade):
    for kind, args, kwargs in calls:
        if not swap:
            getattr(layer, kind)(*args, **kwargs)
            continue
        if kind == '_box':
            a0, b0, a1, b1, h0, h1, c = args[:7]
            layer._box(b0, a0, b1, a1, h0, h1, c, *args[7:], **kwargs)
        elif kind == '_fb':
            bv, a0, a1, h0, h1, c = args
            layer._fa(bv, a0, a1, h0, h1, adj(col(c), shade))
        elif kind == '_fa':
            av, b0, b1, h0, h1, c = args
            layer._fb(av, b0, b1, h0, h1, adj(col(c), shade))
        else:
            (a0, b0, h0), (a1, b1, h1), c = args
            layer.line((b0, a0, h0), (b1, a1, h1), adj(col(c), shade))


def record(draw):
    recorder = Recorder()
    draw(recorder)
    return recorder.calls


def render_wall_item(item_id, wall, scale=None):
    native, _, draw = WALL_ITEMS[item_id]
    swap = native != wall
    shade = LEFT_WALL_SHADE if wall == 'left' else 1 / LEFT_WALL_SHADE
    if scale is None:
        layer = Layer(480, 420, 240, 300)
    else:
        layer = lib.SL(480, 420, 240, 300, scale)
    replay(record(draw), layer, swap, shade)
    image = layer.im
    x0, y0, x1, y1 = image.getbbox()
    cropped = image.crop((x0, y0, x1, y1))
    return cropped, (layer.ox - x0, layer.oy - y0)


def room_spec(spec, windows, door, finish=True):
    result = dict(spec, N=ROOM_SIZE, M=ROOM_SIZE)
    if not windows:
        result['windows'] = []
    if not finish:
        result['finish'] = None
    return result, door


def render_room(spec, height, with_door):
    original_door = lib.door3d
    if not with_door:
        lib.door3d = lambda *args, **kwargs: None
    try:
        n = m = ROOM_SIZE
        w = (n + m) * T + 2 * PAD + 2 * TH
        h = height + (n + m) * T // 2 + TH + 2 * PAD + 20
        layer = Layer(w, h, PAD + TH + m * T, PAD + height + TH)
        lib.build(spec, layer, n, m, height)
        image = outline(layer.im)
        image.alpha_composite(lib.ao(layer, n, m))
        return crop(image)
    finally:
        lib.door3d = original_door


def upscale(image):
    return image.resize((image.width * SOURCE_SCALE, image.height * SOURCE_SCALE), Image.NEAREST)


def card(sprite):
    size = 64
    image = Image.new('RGBA', (size, size), (0, 0, 0, 0))
    draw = ImageDraw.Draw(image)
    draw.rounded_rectangle([0, 0, size - 1, size - 1], radius=6, fill=col('#24182b'))
    draw.rounded_rectangle([1, 1, size - 2, size - 2], radius=5, fill=col('#8a5a32'))
    draw.rounded_rectangle([1, 1, size - 2, size - 3], radius=5, fill=col('#b07a48'))
    draw.rounded_rectangle([4, 4, size - 5, size - 6], radius=3, fill=col('#fbe7b5'))
    draw.rectangle([6, 5, size - 7, 6], fill=col('#fff6dc'))
    image.alpha_composite(sprite, ((size - sprite.width) // 2, (size - 3 - sprite.height) // 2 + 1))
    return image


def card_sprite(item_id):
    for scale in (0.5, 0.42, 0.36, 0.3, 0.25, 0.2):
        sprite, _ = render_wall_item(item_id, 'back', scale)
        if sprite.width <= 50 and sprite.height <= 48:
            return outlined(sprite)
    return outlined(sprite)


def outlined(sprite):
    padded = Image.new('RGBA', (sprite.width + 2, sprite.height + 2), (0, 0, 0, 0))
    padded.alpha_composite(sprite, (1, 1))
    return outline(padded)


def main():
    for folder in (SHOP_ROOMS, SHOP_WALLS, OFFICE_ROOMS, OFFICE_WALLS):
        folder.mkdir(parents=True, exist_ok=True)

    for spec in lib.ROOMS:
        room_id = ROOM_IDS[spec['name']]
        furnished = dict(spec, N=ROOM_SIZE, M=ROOM_SIZE)
        bare = dict(furnished, windows=[])
        cutaway = dict(bare, finish=None)
        upscale(render_room(furnished, FULL_WALL, True)).save(SHOP_ROOMS / f"{room_id}.png")
        upscale(render_room(bare, FULL_WALL, False)).save(OFFICE_ROOMS / f"{room_id}_walls.png")
        upscale(render_room(cutaway, CUTAWAY_WALL, False)).save(OFFICE_ROOMS / f"{room_id}_cutaway.png")

    for item_id, (_, length, _) in WALL_ITEMS.items():
        anchors = []
        for wall in ('back', 'left'):
            sprite, anchor = render_wall_item(item_id, wall)
            upscale(sprite).save(OFFICE_WALLS / f"{item_id}_{wall}.png")
            anchors.append(anchor)
        card(card_sprite(item_id)).save(SHOP_WALLS / f"{item_id}_card.png")
        print(item_id, length, *anchors)


if __name__ == "__main__":
    main()
