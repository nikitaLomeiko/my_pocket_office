from PIL import Image

import generate_avatars as av
import generate_avatar_poses as poses

NAME = 'avatar_super'

HERO = dict(
    name='super', build='normal', height='tall', top='hero', bottom='tights', hair='spiky', girl=0,
    col=dict(hair='black', B=('#2d6fd6', '#1f4fa0'), P=('#2d6fd6', '#1f4fa0'), A=('#d2504a', '#9c3530'),
             E=('#1d1f27', '#121318'), L=('#f2c84b',), O=('#d2504a', '#9c3530'), skin=0))


def o_hero(L, g, opt):
    av.arms(L, g)
    av.torso(L, g)
    av.neck(L, g)
    cx, tT, tB = g['cx'], g['tT'], g['tB']
    bolt = [(1, 0), (2, 0), (0, 1), (1, 1), (-1, 2), (0, 2), (-2, 3), (-1, 3), (0, 3), (1, 3), (2, 3),
            (1, 4), (0, 5), (1, 5), (-1, 6), (0, 6), (-1, 7)]
    av.px(L, [(cx + x, tT + 4 + y) for x, y in bolt], 'L')
    for x in range(g['x0'], g['x1'] + 1):
        if L[tB - 1][x] in 'Bb':
            L[tB - 1][x] = 'L'
    av.recolor(L, 0, tB - 1, 63, tB + 4, 'S', 'A')
    av.seams(L, g)


av.OUT['hero'] = o_hero
original_render = av.render


def add_mask(L, g, turned):
    top = 19 + g['dy']
    shift = 2 if turned else 0
    for y in range(top, top + 5):
        for x in range(21 + shift, 43 + shift):
            if L[y][x] in 'Ss':
                L[y][x] = 'E'


def add_cape(L, g, back):
    top = g['tT'] + 1
    bottom = g['legTop'] + 10
    left = g['x0'] - g['aw'] - 1
    right = g['x1'] + g['aw']
    chin = 31 + g['dy']
    for y in range(top, bottom + 1):
        spread = (y - top) // 6
        for x in range(left - spread, right + spread + 1):
            if not 0 <= x < av.W:
                continue
            if back and y > chin:
                inside = g['x0'] - 2 - spread <= x <= g['x1'] + 1 + spread
                if inside:
                    L[y][x] = 'a' if x in (g['x0'] - 2 - spread, g['x1'] + 1 + spread) or (x - g['cx']) % 6 == 0 else 'A'
                    continue
            if L[y][x] == '.':
                L[y][x] = 'a' if x in (left - spread, right + spread) else 'A'


def render(c, view='front'):
    L = original_render(c, view)
    if c['name'] != 'super':
        return L
    g = av.geom(c['build'], c['height'])
    if view != 'back':
        add_mask(L, g, view == 'turn')
    add_cape(L, g, view == 'back')
    return poses.reoutline(L)


av.render = render


def main():
    palette = av.palette(HERO)

    portrait = Image.new('RGBA', (av.W, av.H), (0, 0, 0, 0))
    av.paint(portrait, render(HERO), palette)
    portrait.save(av.OUT_DIR / f'{NAME}.png')

    frames = poses.sheet(HERO)
    sheet = Image.new('RGBA', (poses.W * len(frames), poses.H), (0, 0, 0, 0))
    for index, frame in enumerate(frames):
        av.paint(sheet, frame, palette, index * poses.W)
    sheet.save(poses.OUT_DIR / f'{NAME}.png')
    print('saved super hero avatar and pose sheet')


if __name__ == '__main__':
    main()
