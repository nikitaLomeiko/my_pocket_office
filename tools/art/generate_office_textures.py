import random
from pathlib import Path

from PIL import Image

RESOURCES = Path(__file__).resolve().parents[2] / "PocketCompany" / "Assets" / "Resources"
WORLD_DIR = RESOURCES / "World"
TEXTURE_SIZE = 64


def color(hex_value):
    hex_value = hex_value.lstrip("#")
    return tuple(int(hex_value[i:i + 2], 16) for i in (0, 2, 4)) + (255,)


def floor_texture():
    rng = random.Random(7)
    plank_colors = [color("#c48d5a"), color("#b37c4d"), color("#a86f42")]
    grout = color("#7a4f2e")
    image = Image.new("RGBA", (TEXTURE_SIZE, TEXTURE_SIZE), grout)
    plank_height = 16
    joint_width = 32

    for row in range(TEXTURE_SIZE // plank_height):
        top = row * plank_height
        offset = (row % 2) * (joint_width // 2)
        for x in range(TEXTURE_SIZE):
            shade = plank_colors[(x + offset) // joint_width % len(plank_colors)]
            for y in range(top + 1, top + plank_height):
                image.putpixel((x, y), shade)

        for x in range(TEXTURE_SIZE):
            if (x + offset) % joint_width == 0:
                for y in range(top, top + plank_height):
                    image.putpixel((x, y), grout)

    for _ in range(90):
        x = rng.randrange(TEXTURE_SIZE)
        y = rng.randrange(TEXTURE_SIZE)
        if image.getpixel((x, y)) != grout:
            image.putpixel((x, y), color("#9a6a3c"))

    return image


def wall_texture():
    base = color("#6f6592")
    panel_line = color("#5e5486")
    speck = color("#7a71a0")
    rng = random.Random(11)
    image = Image.new("RGBA", (TEXTURE_SIZE, TEXTURE_SIZE), base)

    for x in range(0, TEXTURE_SIZE, 32):
        for y in range(TEXTURE_SIZE):
            image.putpixel((x, y), panel_line)

    for y in range(0, TEXTURE_SIZE, 32):
        for x in range(TEXTURE_SIZE):
            image.putpixel((x, y), panel_line)

    for _ in range(60):
        x = rng.randrange(TEXTURE_SIZE)
        y = rng.randrange(TEXTURE_SIZE)
        if image.getpixel((x, y)) == base:
            image.putpixel((x, y), speck)

    return image


def main():
    WORLD_DIR.mkdir(parents=True, exist_ok=True)
    floor_texture().save(WORLD_DIR / "floor_wood.png")
    wall_texture().save(WORLD_DIR / "wall_panel.png")
    print(f"saved {WORLD_DIR / 'floor_wood.png'}")
    print(f"saved {WORLD_DIR / 'wall_panel.png'}")


if __name__ == "__main__":
    main()
