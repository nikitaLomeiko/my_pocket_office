import sys
from collections import Counter, defaultdict
from pathlib import Path

from PIL import Image, ImageChops

sys.path.insert(0, str(Path(__file__).resolve().parent / "furniture_pack_code"))

import generate_furniture_backs as backs  # noqa: E402
from iso import Layer, outline, crop  # noqa: E402
from rooms_v2_lib import SL  # noqa: E402
from furniture_variants import VARIANTS  # noqa: E402

ROOT = Path(__file__).resolve().parents[2] / "PocketCompany" / "Assets"
OFFICE_DIR = backs.OFFICE_DIR
SHOP_DIR = ROOT / "Resources" / "UI" / "Shop" / "Furniture"
SCRIPTS_DIR = ROOT / "Scripts"
CARD_TEMPLATE = Path(__file__).resolve().parent / "assets" / "furniture_card_template.png"
FACINGS = [(False, False, "left"), (True, False, "right"), (False, True, "back_left"), (True, True, "back_right")]
CARD_BOX = (49, 46)
CARD_CENTER_X = 32
CARD_BOTTOM_Y = 53
SHADOW_TOP = 44
SHADOW_COLOR = (242, 210, 138, 255)


def render(draw, footprint, height, swap, back, keep=lambda call: True, round_item=False):
    fa, fb = footprint
    recorder = backs.Recorder()
    draw(recorder)
    calls = recorder.calls
    if back and not round_item:
        calls = [rotated for rotated in (backs.rotate_half_turn(call, fa, fb) for call in calls) if rotated]
        calls = backs.depth_sorted(calls)
    wa, wb = (fb, fa) if swap else (fa, fb)
    layer = Layer(wa + wb + 24, height + (wa + wb) // 2 + 30, 12 + wb, 12 + height + 4)
    layer.swap = swap
    if back:
        for kind, args, kwargs in calls:
            if keep((kind, args, kwargs)):
                getattr(layer, kind)(*args, **kwargs)
    else:
        draw(KeepLayer(layer, keep))
    return layer


class KeepLayer:
    def __init__(self, layer, keep):
        self._layer = layer
        self._keep = keep

    def __getattr__(self, kind):
        target = getattr(self._layer, kind)

        def call(*args, **kwargs):
            if self._keep((kind, args, kwargs)):
                target(*args, **kwargs)
        return call


def finish(layer, crop_from=None):
    image = outline(layer.im)
    source = outline(crop_from.im) if crop_from else image
    x0, y0, x1, y1 = source.getbbox()
    if x0 == 0 or y0 == 0 or x1 == source.width or y1 == source.height:
        print("  warning: sprite touches the canvas edge")
    cx0, cy0 = max(0, x0 - 1), max(0, y0 - 1)
    box = (cx0, cy0, min(source.width, x1 + 1), min(source.height, y1 + 1))
    return image.crop(box), (layer.ox - cx0, layer.oy - cy0)


def scaled(image):
    return image.resize((image.width * backs.SOURCE_SCALE, image.height * backs.SOURCE_SCALE), Image.NEAREST)


def scaled_render(draw, footprint, height, scale):
    fa, fb = footprint
    width = int((fa + fb + 24) * scale) + 8
    tall = int((height + (fa + fb) // 2 + 30) * scale) + 8
    layer = SL(width, tall, 4 + (12 + fb) * scale, 4 + (12 + height + 4) * scale, scale)
    draw(layer)
    return crop(outline(layer.im))


def card(draw, footprint, height):
    full = scaled_render(draw, footprint, height, 1.0)
    scale = min(CARD_BOX[0] / full.width, CARD_BOX[1] / full.height, 1.0)
    sprite = scaled_render(draw, footprint, height, scale)
    image = Image.open(CARD_TEMPLATE).convert("RGBA")
    image.alpha_composite(sprite, (CARD_CENTER_X - sprite.width // 2, CARD_BOTTOM_Y + 1 - sprite.height))
    return image


def recolor_map(base_draw, variant_draw, footprint, height):
    base, _ = finish(render(base_draw, footprint, height, False, False))
    variant, _ = finish(render(variant_draw, footprint, height, False, False))
    pairs = defaultdict(Counter)
    source = base.load()
    target = variant.load()
    for y in range(min(base.height, variant.height)):
        for x in range(min(base.width, variant.width)):
            if source[x, y][3] == 255 and target[x, y][3] == 255:
                pairs[source[x, y]][target[x, y]] += 1
    return {color: counts.most_common(1)[0][0] for color, counts in pairs.items()}


def recolored_card(base_id, base_draw, item):
    mapping = recolor_map(base_draw, item["draw"], item["footprint"], item["height"])
    image = Image.open(SHOP_DIR / f"{base_id}_card.png").convert("RGBA")
    template = Image.open(CARD_TEMPLATE).convert("RGBA").load()
    pixels = image.load()
    for y in range(image.height):
        for x in range(image.width):
            if y >= SHADOW_TOP and pixels[x, y] == SHADOW_COLOR:
                continue
            if pixels[x, y] != template[x, y] and pixels[x, y] in mapping:
                pixels[x, y] = mapping[pixels[x, y]]
    return image


def same(image, path):
    if not path.exists():
        return False
    existing = Image.open(path).convert("RGBA")
    return existing.size == image.size and ImageChops.difference(existing, image).getbbox() is None


def original_anchors():
    anchors = {}
    for name in backs.ITEMS:
        draw, footprint, height = backs.FN[name]
        round_item = name in backs.ROUND_ITEMS
        points = []
        for swap, back, suffix in FACINGS:
            sprite, anchor = finish(render(draw, footprint, height, swap, back, round_item=round_item))
            if not same(scaled(sprite), OFFICE_DIR / f"{name}_{suffix}.png"):
                sys.exit(f"{name}_{suffix}: regenerated sprite differs from the existing one")
            points.append(anchor)
        anchors[name] = points
    return anchors


def is_backrest(top):
    return lambda call: call[0] == "box" and call[1][5] == top


def generate_variant(item):
    points = []
    draw, footprint, height = item["draw"], item["footprint"], item["height"]
    for swap, back, suffix in FACINGS:
        layer = render(draw, footprint, height, swap, back)
        sprite, anchor = finish(layer)
        scaled(sprite).save(OFFICE_DIR / f"{item['id']}_{suffix}.png")
        points.append(anchor)
        if suffix == "left":
            sprite.save(SHOP_DIR / f"{item['id']}.png")
            card_image = (recolored_card(item["model"], backs.FN[item["model"]][0], item)
                          if item["model"] in backs.FN and item["model"] in backs.ITEMS
                          else card(draw, footprint, height))
            card_image.save(SHOP_DIR / f"{item['id']}_card.png")
        if back and item["backrest_top"]:
            rest = render(draw, footprint, height, swap, back, keep=is_backrest(item["backrest_top"]))
            rest_sprite, _ = finish(rest, crop_from=layer)
            scaled(rest_sprite).save(OFFICE_DIR / f"{item['id']}_{suffix}_backrest.png")
    return points


def csharp_string(text):
    return '"' + text.replace("\\", "\\\\").replace('"', '\\"') + '"'


def write_anchors(anchors):
    lines = [
        "using System.Collections.Generic;",
        "using UnityEngine;",
        "",
        "namespace PocketCompany.UI.Interior",
        "{",
        "    public static class FurnitureAnchors",
        "    {",
        "        public static readonly Dictionary<string, Vector2[]> All = new()",
        "        {",
    ]
    entries = []
    for name, points in anchors.items():
        values = ", ".join(f"new({x}, {y})" for x, y in points)
        entries.append(f"            [{csharp_string(name)}] = new Vector2[] {{ {values} }}")
    lines.append(",\n".join(entries))
    lines += ["        };", "    }", "}", ""]
    (SCRIPTS_DIR / "UI" / "Interior" / "FurnitureAnchors.cs").write_text("\n".join(lines))


def write_variants(items):
    blocks = []
    for item in items:
        args = [
            csharp_string(item["id"]),
            csharp_string(item["name"]),
            csharp_string(item["description"]),
            f"FurnitureCategory.{item['category']}",
            str(item["price"]),
            str(item["footprint"][0]),
            str(item["footprint"][1]),
        ]
        args += [f"new StatBonus(OfficeStat.{stat}, {value})" for stat, value in item["bonuses"]]
        body = ",\n".join(f"                {arg}" for arg in args)
        block = f"            new FurnitureItem(\n{body})"
        if item["color"]:
            label, hex_color = item["color"]
            variant = ", ".join(csharp_string(value) for value in (item["model"], item["model_name"], label, hex_color))
            block += f"\n                .Variant({variant})"
        blocks.append(block)
    lines = [
        "using System.Collections.Generic;",
        "",
        "namespace PocketCompany.Business",
        "{",
        "    public static class FurnitureVariants",
        "    {",
        "        public static readonly IReadOnlyList<FurnitureItem> All = new[]",
        "        {",
        ",\n".join(blocks),
        "        };",
        "    }",
        "}",
        "",
    ]
    (SCRIPTS_DIR / "Business" / "Office" / "FurnitureVariants.cs").write_text("\n".join(lines))


def main():
    anchors = original_anchors()
    print(f"originals verified: {len(anchors)}")
    for item in VARIANTS:
        if item["id"] in anchors:
            sys.exit(f"duplicate id {item['id']}")
        anchors[item["id"]] = generate_variant(item)
    write_anchors(anchors)
    write_variants(VARIANTS)
    print(f"variants generated: {len(VARIANTS)}")


if __name__ == "__main__":
    main()
