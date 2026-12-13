import math
from pathlib import Path

from PIL import Image, ImageDraw

ROOT = Path(__file__).resolve().parents[2] / "PocketCompany" / "Assets" / "Resources"
OUT = ROOT / "UI" / "Intro"
W, H = 320, 180

INK = (36, 24, 43)
BOSS = Image.open(ROOT / "Avatars" / "avatar_boss.png").convert("RGBA")
CHIEF = Image.open(ROOT / "Avatars" / "avatar_05_ceo_blazer.png").convert("RGBA")


def canvas(color):
    image = Image.new("RGBA", (W, H), color + (255,))
    return image, ImageDraw.Draw(image)


def box(d, x0, y0, x1, y1, fill, outline=INK):
    d.rectangle((x0, y0, x1, y1), fill=fill, outline=outline)


def paste(image, sprite, x, y, flip=False, scale=1):
    if flip:
        sprite = sprite.transpose(Image.FLIP_LEFT_RIGHT)
    if scale != 1:
        sprite = sprite.resize((sprite.width * scale, sprite.height * scale), Image.NEAREST)
    image.alpha_composite(sprite, (x, y))


def bubble(d, x, y, w, h, text_marks, color=(255, 255, 255)):
    box(d, x, y, x + w, y + h, color)
    d.polygon([(x + 8, y + h), (x + 14, y + h), (x + 6, y + h + 7)], fill=color, outline=INK)
    d.line((x + 9, y + h, x + 13, y + h), fill=color)
    for mx in text_marks:
        box(d, x + mx, y + 4, x + mx + 2, y + h - 8, (210, 70, 60), (210, 70, 60))
        box(d, x + mx, y + h - 6, x + mx + 2, y + h - 4, (210, 70, 60), (210, 70, 60))


def coin(d, cx, cy, r=4):
    d.ellipse((cx - r, cy - r, cx + r, cy + r), fill=(242, 193, 78), outline=INK)
    d.point((cx - 1, cy - 1), fill=(251, 231, 161))


def clock(d, cx, cy, hour_angle):
    d.ellipse((cx - 11, cy - 11, cx + 11, cy + 11), fill=(244, 244, 244), outline=INK)
    d.line((cx, cy, cx, cy - 8), fill=INK, width=2)
    tip = {0: (cx + 6, cy), 1: (cx + 4, cy + 5)}[hour_angle]
    d.line((cx, cy, tip[0], tip[1]), fill=(210, 70, 60), width=2)


def scene_office(frame):
    image, d = canvas((92, 104, 128))
    box(d, 0, 120, W, H, (70, 78, 96))
    for x in range(0, W, 40):
        d.line((x, 120, x - 20, H), fill=(60, 66, 82))
    box(d, 200, 20, 290, 80, (127, 178, 255))
    d.line((245, 20, 245, 80), fill=INK)
    d.line((200, 50, 290, 50), fill=INK)
    for i in range(10):
        x = 205 + (i * 23 + frame * 11) % 80
        y = 24 + (i * 17 + frame * 9) % 50
        d.line((x, y, x - 2, y + 5), fill=(90, 130, 200))
    clock(d, 160, 36, frame)
    paste(image, BOSS, 54, 66)
    box(d, 30, 112, 170, 120, (176, 122, 72))
    box(d, 36, 120, 44, 170, (138, 90, 50))
    box(d, 156, 120, 164, 170, (138, 90, 50))
    box(d, 104, 80, 140, 106, (58, 58, 68))
    box(d, 108, 84, 136, 102, (60, 160, 90) if frame == 0 else (80, 190, 110))
    box(d, 118, 106, 126, 112, (58, 58, 68))
    stack = 4 + frame * 3
    for i in range(stack):
        box(d, 40, 104 - i * 4, 66, 108 - i * 4, (244, 244, 244))
    paste(image, CHIEF, 220 - frame * 4, 72, flip=True)
    bubble(d, 196, 52, 30 if frame == 0 else 40, 20, [12, 18] if frame == 0 else [12, 18, 24, 30])
    return image


def scene_home(frame):
    image, d = canvas((38, 42, 78))
    box(d, 0, 128, W, H, (64, 48, 60))
    box(d, 30, 20, 120, 90, (20, 24, 52))
    d.line((75, 20, 75, 90), fill=INK)
    d.line((30, 55, 120, 55), fill=INK)
    d.ellipse((90, 28, 108, 46), fill=(250, 240, 200), outline=INK)
    for sx, sy in ((40, 30), (60, 70), (50, 42), (100, 72), (84, 62)):
        d.point((sx, sy + (frame if sx % 2 else 0)), fill=(255, 255, 255))
    box(d, 170, 122, 290, 130, (176, 122, 72))
    box(d, 180, 130, 186, 170, (138, 90, 50))
    box(d, 274, 130, 280, 170, (138, 90, 50))
    piggy(d, 214, 96)
    if frame == 1:
        for r in (30, 36):
            d.ellipse((230 - r, 108 - r, 230 + r, 108 + r), outline=(242, 193, 78))
    paste(image, BOSS, 120, 78)
    box(d, 138, 52, 156, 70, (255, 255, 255))
    d.polygon([(142, 70), (148, 70), (140, 76)], fill=(255, 255, 255), outline=INK)
    mark = (210, 70, 60) if frame == 1 else (60, 60, 70)
    box(d, 146, 56, 148, 63, mark, mark)
    box(d, 146, 65, 148, 67, mark, mark)
    return image


def piggy(d, x, y, cracked=False):
    pink, shade = (240, 150, 180), (210, 110, 150)
    d.ellipse((x, y, x + 34, y + 26), fill=pink, outline=INK)
    d.ellipse((x + 28, y + 8, x + 40, y + 18), fill=shade, outline=INK)
    d.point((x + 32, y + 12), fill=INK)
    d.point((x + 36, y + 12), fill=INK)
    d.polygon([(x + 8, y + 2), (x + 12, y - 5), (x + 16, y + 2)], fill=shade, outline=INK)
    box(d, x + 6, y + 23, x + 10, y + 30, shade)
    box(d, x + 24, y + 23, x + 28, y + 30, shade)
    box(d, x + 14, y - 1, x + 22, y + 1, INK, INK)
    d.point((x + 24, y + 8), fill=INK)
    if cracked:
        d.line((x + 10, y + 4, x + 16, y + 12, x + 12, y + 18, x + 18, y + 24), fill=INK)


def rotated(cx, cy, points, angle):
    rad = math.radians(angle)
    cos, sin = math.cos(rad), math.sin(rad)
    return [(round(cx + x * cos - y * sin), round(cy + x * sin + y * cos)) for x, y in points]


def hammer(d, cx, cy, angle):
    wood, wood_light, wood_dark = (176, 122, 72), (214, 160, 104), (120, 78, 44)
    steel, steel_light, steel_dark = (150, 160, 178), (206, 214, 228), (96, 104, 122)
    grip = (70, 52, 60)
    d.polygon(rotated(cx, cy, [(-4, 6), (4, 6), (4, 66), (-4, 66)], angle), fill=wood, outline=INK)
    d.line(rotated(cx, cy, [(-2, 8), (-2, 64)], angle), fill=wood_light)
    d.line(rotated(cx, cy, [(2, 8), (2, 64)], angle), fill=wood_dark)
    for offset in (48, 53, 58, 63):
        d.line(rotated(cx, cy, [(-4, offset), (4, offset + 2)], angle), fill=grip, width=2)
    d.polygon(rotated(cx, cy, [(-6, 3), (6, 3), (6, 9), (-6, 9)], angle), fill=steel_dark, outline=INK)
    d.polygon(rotated(cx, cy, [(-18, -8), (18, -8), (18, 6), (-18, 6)], angle), fill=steel, outline=INK)
    d.polygon(rotated(cx, cy, [(-17, -7), (17, -7), (17, -4), (-17, -4)], angle), fill=steel_light)
    d.polygon(rotated(cx, cy, [(-17, 3), (17, 3), (17, 5), (-17, 5)], angle), fill=steel_dark)
    d.polygon(rotated(cx, cy, [(-22, -10), (-16, -10), (-16, 8), (-22, 8)], angle), fill=steel_dark, outline=INK)
    d.polygon(rotated(cx, cy, [(16, -6), (21, -6), (21, 4), (16, 4)], angle), fill=steel_dark, outline=INK)


def scene_smash(frame):
    image, d = canvas((54, 40, 70))
    box(d, 0, 130, W, H, (176, 122, 72))
    d.line((0, 130, W, 130), fill=INK)
    box(d, 0, 131, W, 134, (196, 142, 92), (196, 142, 92))
    if frame == 0:
        piggy(d, 136, 100)
        hammer(d, 214, 40, -40)
        for i in range(3):
            d.arc((176 - i * 6, 14 - i * 6, 256 + i * 6, 94 + i * 6), 200, 250, fill=(120, 100, 140))
        return image
    for dx, dy in ((-34, -18), (-16, -36), (8, -44), (30, -28), (46, -10), (-46, -4), (20, -54)):
        coin(d, 152 + dx, 112 + dy)
    for points in (((136, 128), (124, 120), (146, 122)), ((166, 128), (182, 118), (174, 128)), ((150, 126), (142, 114), (158, 116))):
        d.polygon(points, fill=(240, 150, 180), outline=INK)
    for ang in range(0, 360, 40):
        x1 = 152 + math.cos(math.radians(ang)) * 40
        y1 = 112 + math.sin(math.radians(ang)) * 26
        x2 = 152 + math.cos(math.radians(ang)) * 54
        y2 = 112 + math.sin(math.radians(ang)) * 36
        if y2 < 129:
            d.line((x1, y1, x2, y2), fill=(242, 193, 78), width=2)
    hammer(d, 154, 106, -128)
    return image


def scene_coins(frame):
    image, d = canvas((60, 46, 80))
    box(d, 0, 118, W, H, (176, 122, 72))
    d.line((0, 118, W, 118), fill=INK)
    paste(image, BOSS, 128, 42, scale=1)
    for row in range(5):
        for col in range(9 - row):
            coin(d, 108 + col * 12 + row * 6, 140 - row * 7, 5)
    for i, x in enumerate((70, 220, 238)):
        box(d, x, 126 - i * 3, x + 30, 140 - i * 3, (95, 184, 106))
        box(d, x + 12, 126 - i * 3, x + 18, 140 - i * 3, (210, 80, 74))
    sparkles = ((100, 100), (210, 96), (160, 30)) if frame == 0 else ((120, 108), (196, 104), (180, 40))
    for sx, sy in sparkles:
        for dx, dy in ((0, 0), (1, 0), (-1, 0), (0, 1), (0, -1)):
            d.point((sx + dx, sy + dy), fill=(255, 255, 255))
    return image


def scene_garage(frame):
    image, d = canvas((140, 200, 240))
    d.ellipse((250, 14, 286, 50), fill=(255, 220, 120), outline=(240, 190, 80))
    box(d, 0, 140, W, H, (120, 120, 120))
    box(d, 60, 30, 260, 140, (186, 90, 70))
    for y in range(34, 140, 8):
        for x in range(60 + (y // 8 % 2) * 8, 246, 16):
            d.rectangle((x, y, x + 14, min(y + 6, 139)), outline=(150, 66, 52))
    box(d, 90, 70, 230, 140, (50, 52, 62))
    box(d, 90, 62, 230, 72, (150, 156, 170))
    for y in range(62, 72, 3):
        d.line((90, y, 230, y), fill=(110, 116, 130))
    box(d, 120, 38, 200, 56, (242, 210, 138))
    for x in (130, 146, 162, 178):
        box(d, x, 43, x + 10, 51, (59, 111, 209))
    paste(image, BOSS, 128, 82)
    key_x = 182
    box(d, key_x, 108, key_x + 10, 112, (242, 193, 78))
    d.ellipse((key_x + 8, 104, key_x + 16, 116), fill=(242, 193, 78), outline=INK)
    if frame == 1:
        for dx, dy in ((0, 0), (2, 0), (-2, 0), (0, 2), (0, -2)):
            d.point((key_x + 20 + dx, 100 + dy), fill=(255, 255, 255))
    return image


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    scenes = [scene_office, scene_home, scene_smash, scene_coins, scene_garage]
    for index, scene in enumerate(scenes):
        for frame in range(2):
            scene(frame).save(OUT / f"intro_{index}_{frame}.png")
    print("saved", len(scenes) * 2, "intro frames")


if __name__ == "__main__":
    main()
