import math
import random
from pathlib import Path

from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parents[2]
RES = ROOT / "PocketCompany" / "Assets" / "Resources"
OUT = ROOT / "tools" / "art" / "out" / "app_icons"
SIZE = 512
RADIUS = 96


def load(path):
    return Image.open(RES / path).convert("RGBA")


def frame(avatar, index):
    sheet = load(f"Poses/{avatar}.png")
    return sheet.crop((index * 64, 0, index * 64 + 64, 64))


def scaled(image, factor):
    return image.resize((round(image.width * factor), round(image.height * factor)), Image.NEAREST)


def gradient(top, bottom):
    image = Image.new("RGBA", (SIZE, SIZE))
    draw = ImageDraw.Draw(image)
    for y in range(SIZE):
        t = y / (SIZE - 1)
        color = tuple(round(top[i] + (bottom[i] - top[i]) * t) for i in range(3)) + (255,)
        draw.line([(0, y), (SIZE, y)], fill=color)
    return image


def radial(center, inner, outer, radius):
    image = Image.new("RGBA", (SIZE, SIZE))
    pixels = image.load()
    for y in range(SIZE):
        for x in range(SIZE):
            d = min(1.0, math.hypot(x - center[0], y - center[1]) / radius)
            pixels[x, y] = tuple(round(inner[i] + (outer[i] - inner[i]) * d) for i in range(3)) + (255,)
    return image


def paste(base, image, x, y):
    base.alpha_composite(image, (round(x), round(y)))


def shadow(base, cx, cy, width, height, alpha=90):
    layer = Image.new("RGBA", base.size)
    ImageDraw.Draw(layer).ellipse((cx - width / 2, cy - height / 2, cx + width / 2, cy + height / 2), fill=(0, 0, 0, alpha))
    base.alpha_composite(layer)


def sparkles(base, color, count, seed, area=(30, 30, 482, 482)):
    rng = random.Random(seed)
    draw = ImageDraw.Draw(base)
    for _ in range(count):
        x = rng.randrange(area[0], area[2]) // 4 * 4
        y = rng.randrange(area[1], area[3]) // 4 * 4
        s = rng.choice([4, 8, 8, 12])
        draw.rectangle((x - s, y, x + s + 3, y + 3), fill=color)
        draw.rectangle((x, y - s, x + 3, y + s + 3), fill=color)


def pixel_text(base, text, x, y, color, scale=8, outline=(30, 20, 40, 255)):
    font = ImageFont.load_default()
    box = font.getbbox(text)
    w, h = box[2] + 2, box[3] + 2
    small = Image.new("RGBA", (w + 2, h + 2))
    d = ImageDraw.Draw(small)
    for ox, oy in [(0, 1), (2, 1), (1, 0), (1, 2), (2, 2)]:
        d.text((ox, oy), text, font=font, fill=outline)
    d.text((1, 1), text, font=font, fill=color)
    big = scaled(small, scale)
    paste(base, big, x - big.width / 2, y - big.height / 2)


def finish(image, name, border=(25, 16, 36, 255)):
    mask = Image.new("L", (SIZE, SIZE), 0)
    ImageDraw.Draw(mask).rounded_rectangle((0, 0, SIZE - 1, SIZE - 1), RADIUS, fill=255)
    framed = Image.new("RGBA", (SIZE, SIZE))
    framed.paste(image, (0, 0), mask)
    ImageDraw.Draw(framed).rounded_rectangle((4, 4, SIZE - 5, SIZE - 5), RADIUS - 4, outline=border, width=8)
    OUT.mkdir(parents=True, exist_ok=True)
    framed.save(OUT / f"{name}.png")
    image.convert("RGB").save(OUT / f"{name}_full_bleed.png")
    return framed


def icon_gaming_desk():
    base = radial((256, 230), (120, 80, 200), (28, 18, 52), 380)
    sparkles(base, (255, 220, 120, 255), 10, 1, (30, 30, 482, 200))
    desk = scaled(load("UI/Office/desk_gaming_purple_left.png"), 2.3)
    hero = scaled(frame("avatar_09_gamer_hoodie", 0), 4.2)
    shadow(base, 256, 430, 400, 70)
    paste(base, desk, 256 - desk.width / 2 + 10, 470 - desk.height)
    paste(base, hero, 70, 455 - hero.height)
    coin = scaled(load("UI/Icons/coin_gold.png"), 2.2)
    paste(base, coin, 360, 40)
    return finish(base, "1_gaming_desk")


def icon_portrait():
    base = gradient((60, 200, 190), (20, 70, 110))
    sparkles(base, (255, 255, 255, 200), 8, 2)
    shadow(base, 256, 470, 330, 60)
    hero = scaled(frame("avatar_01_dev_hoodie", 0), 6.5)
    paste(base, hero, 256 - hero.width / 2, 500 - hero.height)
    bubble = Image.new("RGBA", (SIZE, SIZE))
    d = ImageDraw.Draw(bubble)
    d.rounded_rectangle((270, 40, 480, 160), 20, fill=(255, 255, 255, 255), outline=(30, 20, 40, 255), width=8)
    d.polygon([(320, 156), (360, 156), (318, 200)], fill=(30, 20, 40, 255))
    d.polygon([(330, 150), (352, 150), (326, 184)], fill=(255, 255, 255, 255))
    base.alpha_composite(bubble)
    code = ImageDraw.Draw(base)
    green = (40, 170, 90, 255)
    code.line([(340, 76), (312, 100), (340, 124)], fill=green, width=12, joint="curve")
    code.line([(388, 70), (362, 130)], fill=green, width=12)
    code.line([(410, 76), (438, 100), (410, 124)], fill=green, width=12, joint="curve")
    coin = scaled(load("UI/Icons/coin_gold.png"), 2)
    paste(base, coin, 30, 40)
    return finish(base, "2_portrait_code")


def iso_room(base, cx, top, half, wall, floor_a, floor_b, wall_left, wall_right):
    d = ImageDraw.Draw(base)
    left = (cx - half * 2, top + half)
    right = (cx + half * 2, top + half)
    bottom = (cx, top + half * 2)
    d.polygon([(cx, top), right, bottom, left], fill=floor_a)
    tiles = 6
    for i in range(tiles):
        for j in range(tiles):
            if (i + j) % 2:
                continue
            def p(a, b):
                return (cx + (a - b) * half * 2 / tiles, top + (a + b) * half / tiles)
            d.polygon([p(i, j), p(i + 1, j), p(i + 1, j + 1), p(i, j + 1)], fill=floor_b)
    d.polygon([left, (cx, top), (cx, top - wall), (left[0], left[1] - wall)], fill=wall_left)
    d.polygon([(cx, top), right, (right[0], right[1] - wall), (cx, top - wall)], fill=wall_right)
    d.line([left, (left[0], left[1] - wall), (cx, top - wall), (right[0], right[1] - wall), right, bottom, left], fill=(30, 20, 40, 255), width=6)
    d.line([(cx, top), (cx, top - wall)], fill=(30, 20, 40, 120), width=4)
    win = [(cx + 40, top + 20 - wall + 50), (cx + 120, top + 60 - wall + 50), (cx + 120, top + 60 - wall + 120), (cx + 40, top + 20 - wall + 120)]
    d.polygon(win, fill=(150, 220, 255, 255), outline=(30, 20, 40, 255), width=5)


def icon_pocket_room():
    base = gradient((255, 190, 90), (230, 100, 80))
    sparkles(base, (255, 250, 220, 255), 8, 3, (30, 20, 482, 140))
    iso_room(base, 256, 230, 105, 150, (190, 160, 120, 255), (170, 138, 100, 255), (120, 150, 200, 255), (95, 120, 175, 255))
    desk = scaled(load("UI/Office/desk_computer_left.png"), 1.25)
    paste(base, desk, 215 - desk.width / 2, 395 - desk.height)
    plant = scaled(load("UI/Office/plant_big_left.png"), 1.1) if (RES / "UI/Office/plant_big_left.png").exists() else None
    if plant:
        paste(base, plant, 320, 380 - plant.height)
    hero = scaled(frame("avatar_04_designer_dress", 0), 2.4)
    paste(base, hero, 270, 425 - hero.height)
    return finish(base, "3_pocket_office")


def icon_coin():
    base = radial((256, 256), (70, 55, 120), (18, 12, 32), 360)
    rng = random.Random(4)
    d = ImageDraw.Draw(base)
    for _ in range(24):
        x, y = rng.randrange(20, 490), rng.randrange(20, 490)
        d.rectangle((x, y, x + 7, y + 7), fill=(255, 230, 140, rng.randrange(60, 200)))
    coin = scaled(load("UI/Icons/coin_gold.png"), 5.4)
    paste(base, coin, 230 - coin.width / 2, 215 - coin.height / 2)
    shadow(base, 360, 478, 170, 34)
    hero = scaled(frame("avatar_09_gamer_hoodie", 0), 3.2)
    paste(base, hero, 360 - hero.width / 2, 492 - hero.height)
    sparkles(base, (255, 255, 255, 255), 5, 5)
    return finish(base, "4_golden_coin")


def icon_team_growth():
    base = gradient((40, 50, 90), (20, 24, 48))
    d = ImageDraw.Draw(base)
    for i in range(1, 6):
        d.line([(0, i * 85), (SIZE, i * 85)], fill=(255, 255, 255, 18), width=2)
    points = [(40, 250), (130, 210), (200, 225), (290, 150), (370, 165), (450, 80)]
    d.line(points, fill=(30, 20, 40, 255), width=26, joint="curve")
    d.line(points, fill=(100, 230, 120, 255), width=16, joint="curve")
    d.polygon([(470, 52), (478, 118), (414, 88)], fill=(100, 230, 120, 255), outline=(30, 20, 40, 255))
    shadow(base, 256, 475, 430, 50)
    for avatar, x, s in [("avatar_03_manager_tie", 120, 3.6), ("avatar_06_qa_sweater", 392, 3.6), ("avatar_05_ceo_blazer", 256, 4.6)]:
        hero = scaled(frame(avatar, 0), s)
        paste(base, hero, x - hero.width / 2, 495 - hero.height)
    coin = scaled(load("UI/Icons/coin_gold.png"), 1.6)
    paste(base, coin, 30, 30)
    return finish(base, "5_team_growth")


def icon_phone_office():
    base = gradient((250, 110, 150), (120, 60, 200))
    sparkles(base, (255, 255, 255, 220), 9, 6)
    d = ImageDraw.Draw(base)
    d.rounded_rectangle((40, 140, 472, 390), 44, fill=(30, 20, 40, 255))
    d.rounded_rectangle((84, 158, 452, 372), 18, fill=(70, 200, 210, 255))
    d.rounded_rectangle((84, 300, 452, 372), 18, fill=(200, 170, 130, 255))
    d.rectangle((84, 300, 452, 320), fill=(200, 170, 130, 255))
    d.ellipse((54, 254, 70, 270), fill=(80, 70, 100, 255))
    d.rounded_rectangle((452, 230, 462, 300), 4, fill=(60, 50, 80, 255))
    desk = scaled(load("UI/Office/desk_gaming_black_left.png"), 1.1)
    paste(base, desk, 330 - desk.width / 2, 366 - desk.height)
    hero = scaled(frame("avatar_08_junior_tshirt", 0), 2.2)
    paste(base, hero, 110, 370 - hero.height)
    for x, y in [(420, 80), (90, 450)]:
        coin = scaled(load("UI/Icons/coin_gold.png"), 1.5)
        paste(base, coin, x - coin.width / 2, y - coin.height / 2)
    return finish(base, "6_phone_office")


def main():
    icons = [icon_gaming_desk(), icon_portrait(), icon_pocket_room(), icon_coin(), icon_team_growth(), icon_phone_office()]
    sheet = Image.new("RGBA", (3 * 540 + 20, 2 * 600 + 20), (235, 235, 240, 255))
    d = ImageDraw.Draw(sheet)
    font = ImageFont.load_default()
    for i, icon in enumerate(icons):
        x = 20 + (i % 3) * 540
        y = 20 + (i // 3) * 600
        sheet.alpha_composite(icon, (x, y))
        label = Image.new("RGBA", (40, 14))
        ImageDraw.Draw(label).text((1, 1), str(i + 1), font=font, fill=(40, 30, 60, 255))
        sheet.alpha_composite(scaled(label, 4), (x + 230, y + 520))
    sheet.save(OUT / "contact_sheet.png")
    for i, icon in enumerate(icons):
        icon.resize((96, 96), Image.LANCZOS).save(OUT / f"{i + 1}_preview_96.png")


if __name__ == "__main__":
    main()
