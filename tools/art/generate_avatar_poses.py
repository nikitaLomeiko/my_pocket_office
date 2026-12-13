from pathlib import Path
from PIL import Image
import generate_avatars as av

W = H = 64
FRAMES = 14
OUT_DIR = Path(__file__).resolve().parents[2] / 'PocketCompany' / 'Assets' / 'Resources' / 'Poses'


def copy(G):
    return [row[:] for row in G]


def shift(G, x0, x1, y0, y1, dx=0, dy=0, floor_y=0):
    cells = [(x, y, G[y][x]) for y in range(y0, y1 + 1) for x in range(x0, x1 + 1) if G[y][x] != '.']
    for x, y, _ in cells:
        G[y][x] = '.'
    for x, y, ch in cells:
        nx, ny = x + dx, y + dy
        if 0 <= nx < W and floor_y <= ny < H:
            G[ny][nx] = ch


def reoutline(G):
    out = copy(G)
    for y in range(H):
        for x in range(W):
            if G[y][x] != '.':
                continue
            for ddx, ddy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                xx, yy = x + ddx, y + ddy
                if 0 <= xx < W and 0 <= yy < H and G[yy][xx] not in '.K':
                    out[y][x] = 'K'
                    break
    return out


def leg_start(c, g):
    lt = g['legTop']
    return {'skirt': lt + 9, 'dress': lt + 11}.get(c['bottom'], lt + 4)


def arms_shift(G, g, left, right):
    top, bottom = g['tT'] + 1, g['tB'] + 6
    if left:
        shift(G, 0, g['x0'] - 1, top, bottom, dy=left)
    if right:
        shift(G, g['x1'] + 1, W - 1, top, bottom, dy=right)


def walk(base, c, g, phase):
    G = copy(base)
    ls, cx = leg_start(c, g), g['cx']
    if phase in (0, 2):
        left_up = phase == 0
        x0, x1 = (0, cx - 1) if left_up else (cx, W - 1)
        shift(G, x0, x1, ls, H - 1, dy=-3, floor_y=ls)
        arms_shift(G, g, 1 if left_up else -1, -1 if left_up else 1)
    else:
        shift(G, 0, cx - 1, ls, H - 1, dx=-1, floor_y=ls)
        shift(G, cx, W - 1, ls, H - 1, dx=1, floor_y=ls)
    return reoutline(G)


def sit(base, c, g, typing, back):
    G = copy(base)
    ls = leg_start(c, g)
    if back:
        for y in range(ls, H):
            for x in range(W):
                G[y][x] = '.'
    shift(G, 0, W - 1, 0, ls - 1, dy=3)
    arms_shift(G, g, -2 if typing == 0 else -1, -1 if typing == 0 else -2)
    return reoutline(G)


def sheet(c):
    g = av.geom(c['build'], c['height'])
    front = av.render(c, 'turn')
    back = av.render(c, 'back')
    frames = [front]
    frames += [walk(front, c, g, phase) for phase in range(4)]
    frames += [back]
    frames += [walk(back, c, g, phase) for phase in range(4)]
    frames += [sit(front, c, g, typing, False) for typing in range(2)]
    frames += [sit(back, c, g, typing, True) for typing in range(2)]
    return frames


def main():
    OUT_DIR.mkdir(parents=True, exist_ok=True)
    for i, c in enumerate(av.chars[:av.AVATAR_COUNT]):
        frames = sheet(c)
        assert len(frames) == FRAMES
        palette = av.palette(c)
        im = Image.new('RGBA', (W * FRAMES, H), (0, 0, 0, 0))
        for index, frame in enumerate(frames):
            av.paint(im, frame, palette, index * W)
        im.save(OUT_DIR / f'{av.file_stem(i, c)}.png')
    print(f'done: {av.AVATAR_COUNT} pose sheets -> {OUT_DIR}')


if __name__ == '__main__':
    main()
