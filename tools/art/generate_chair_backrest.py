import sys
from pathlib import Path

from PIL import Image, ImageChops

import generate_furniture_backs as backs
from iso import Layer, outline

CHAIR = 'office_chair'
BACKREST_TOP = 38


def is_backrest(call):
    kind, args, _ = call
    return kind == 'box' and args[5] == BACKREST_TOP


def render(swap, keep):
    draw, (fa, fb), height = backs.FN[CHAIR]
    recorder = backs.Recorder()
    draw(recorder)
    calls = [rotated for rotated in (backs.rotate_half_turn(call, fa, fb) for call in recorder.calls) if rotated]
    wa, wb = (fb, fa) if swap else (fa, fb)
    layer = Layer(wa + wb + 24, height + (wa + wb) // 2 + 30, 12 + wb, 12 + height + 4)
    layer.swap = swap
    for kind, args, kwargs in backs.depth_sorted(calls):
        if keep((kind, args, kwargs)):
            getattr(layer, kind)(*args, **kwargs)
    return outline(layer.im)


def crop_like(full, part):
    x0, y0, x1, y1 = full.getbbox()
    box = (max(0, x0 - 1), max(0, y0 - 1), min(full.width, x1 + 1), min(full.height, y1 + 1))
    return full.crop(box), part.crop(box)


def scaled(image):
    return image.resize((image.width * backs.SOURCE_SCALE, image.height * backs.SOURCE_SCALE), Image.NEAREST)


def main():
    for swap, side in ((False, 'left'), (True, 'right')):
        full, backrest = crop_like(render(swap, lambda call: True), render(swap, is_backrest))
        existing = Image.open(backs.OFFICE_DIR / f'{CHAIR}_back_{side}.png').convert('RGBA')
        if ImageChops.difference(scaled(full), existing).getbbox() is not None:
            sys.exit(f'{CHAIR}_back_{side}: generator output differs from the existing sprite')
        scaled(backrest).save(backs.OFFICE_DIR / f'{CHAIR}_back_{side}_backrest.png')
        print(f'{CHAIR}_back_{side}_backrest.png')


if __name__ == '__main__':
    main()
