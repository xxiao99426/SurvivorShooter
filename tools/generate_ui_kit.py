from __future__ import annotations

from pathlib import Path
from typing import Iterable, Sequence

from PIL import Image, ImageChops, ImageDraw, ImageFilter


OUT_DIR = Path("Assets/Sprites/UI/Kit")


PALETTE = {
    "black": (0x0E, 0x0E, 0x16, 255),
    "glass": (0x16, 0x18, 0x2A, 224),
    "glass_dark": (0x12, 0x14, 0x22, 235),
    "glass_soft": (0x16, 0x18, 0x2A, 176),
    "rim": (0x2B, 0x2F, 0x4A, 255),
    "cyan": (0x2D, 0xE2, 0xE6, 255),
    "magenta": (0xFF, 0x2E, 0x97, 255),
    "amber": (0xFF, 0xC4, 0x4D, 255),
    "green": (0x39, 0xFF, 0x7A, 255),
    "red": (0xFF, 0x4D, 0x4D, 255),
    "white": (0xEA, 0xEA, 0xF2, 255),
    "muted": (0x8A, 0x90, 0xA8, 255),
}


def rgba(color: Sequence[int], alpha: int | None = None) -> tuple[int, int, int, int]:
    if alpha is None:
        return (color[0], color[1], color[2], color[3])
    return (color[0], color[1], color[2], alpha)


def lerp_color(a: Sequence[int], b: Sequence[int], t: float) -> tuple[int, int, int, int]:
    return tuple(int(round(a[i] + (b[i] - a[i]) * t)) for i in range(4))


def make_canvas(size: tuple[int, int]) -> Image.Image:
    return Image.new("RGBA", size, (0, 0, 0, 0))


def alpha_from_mask(mask: Image.Image, color: Sequence[int], alpha_scale: float = 1.0) -> Image.Image:
    blurred = mask
    if alpha_scale != 1.0:
        blurred = blurred.point(lambda p: max(0, min(255, int(p * alpha_scale))))
    layer = Image.new("RGBA", mask.size, rgba(color, 0))
    layer.putalpha(blurred)
    return layer


def add_glow(
    target: Image.Image,
    mask: Image.Image,
    color: Sequence[int],
    blur_radius: float,
    alpha_scale: float = 0.65,
) -> None:
    glow = alpha_from_mask(mask.filter(ImageFilter.GaussianBlur(blur_radius)), color, alpha_scale)
    target.alpha_composite(glow)


def rounded_rect_mask(size: tuple[int, int], box: tuple[int, int, int, int], radius: int) -> Image.Image:
    mask = Image.new("L", size, 0)
    draw = ImageDraw.Draw(mask)
    draw.rounded_rectangle(box, radius=radius, fill=255)
    return mask


def rect_outline_mask(
    size: tuple[int, int],
    box: tuple[int, int, int, int],
    radius: int,
    width: int,
) -> Image.Image:
    mask = Image.new("L", size, 0)
    draw = ImageDraw.Draw(mask)
    draw.rounded_rectangle(box, radius=radius, outline=255, width=width)
    return mask


def vertical_gradient(size: tuple[int, int], top: Sequence[int], bottom: Sequence[int]) -> Image.Image:
    width, height = size
    img = Image.new("RGBA", size)
    px = img.load()
    for y in range(height):
        t = y / max(1, height - 1)
        color = lerp_color(top, bottom, t)
        for x in range(width):
            px[x, y] = color
    return img


def horizontal_gradient(size: tuple[int, int], left: Sequence[int], right: Sequence[int]) -> Image.Image:
    width, height = size
    img = Image.new("RGBA", size)
    px = img.load()
    for x in range(width):
        t = x / max(1, width - 1)
        color = lerp_color(left, right, t)
        for y in range(height):
            px[x, y] = color
    return img


def paste_masked(base: Image.Image, src: Image.Image, mask: Image.Image) -> None:
    tmp = Image.new("RGBA", base.size, (0, 0, 0, 0))
    tmp.paste(src, (0, 0), mask)
    base.alpha_composite(tmp)


def inner_shadow(
    target: Image.Image,
    box: tuple[int, int, int, int],
    radius: int,
    thickness: int,
    alpha: int,
) -> None:
    outer = rounded_rect_mask(target.size, box, radius)
    inner_box = (box[0] + thickness, box[1] + thickness, box[2] - thickness, box[3] - thickness)
    inner = rounded_rect_mask(target.size, inner_box, max(0, radius - thickness))
    ring = ImageChops.subtract(outer, inner)
    add_glow(target, ring, rgba(PALETTE["black"], alpha), blur_radius=3, alpha_scale=0.5)


def add_top_sheen(target: Image.Image, box: tuple[int, int, int, int], radius: int, alpha: int = 90) -> None:
    width = box[2] - box[0]
    height = box[3] - box[1]
    grad = vertical_gradient(
        target.size,
        (255, 255, 255, alpha),
        (255, 255, 255, 0),
    )
    fade = Image.new("L", target.size, 0)
    draw = ImageDraw.Draw(fade)
    draw.rounded_rectangle((box[0] + 3, box[1] + 3, box[2] - 3, box[1] + max(8, int(height * 0.42))), radius=max(0, radius - 4), fill=255)
    paste_masked(target, grad, fade.filter(ImageFilter.GaussianBlur(4)))


def line_mask(size: tuple[int, int], points: Iterable[tuple[int, int]], width: int) -> Image.Image:
    mask = Image.new("L", size, 0)
    draw = ImageDraw.Draw(mask)
    draw.line(list(points), fill=255, width=width, joint="curve")
    return mask


def polygon_mask(size: tuple[int, int], points: Iterable[tuple[int, int]]) -> Image.Image:
    mask = Image.new("L", size, 0)
    ImageDraw.Draw(mask).polygon(list(points), fill=255)
    return mask


def ellipse_mask(size: tuple[int, int], box: tuple[int, int, int, int]) -> Image.Image:
    mask = Image.new("L", size, 0)
    ImageDraw.Draw(mask).ellipse(box, fill=255)
    return mask


def draw_neon_line(target: Image.Image, points: Iterable[tuple[int, int]], color: Sequence[int], width: int, glow: float) -> None:
    mask = line_mask(target.size, points, width)
    add_glow(target, mask, color, blur_radius=glow, alpha_scale=0.6)
    layer = Image.new("RGBA", target.size, (0, 0, 0, 0))
    draw = ImageDraw.Draw(layer)
    draw.line(list(points), fill=rgba(color), width=width, joint="curve")
    target.alpha_composite(layer)


def draw_neon_polygon(target: Image.Image, points: Iterable[tuple[int, int]], color: Sequence[int], glow: float) -> None:
    mask = polygon_mask(target.size, points)
    add_glow(target, mask, color, blur_radius=glow, alpha_scale=0.5)
    layer = Image.new("RGBA", target.size, (0, 0, 0, 0))
    draw = ImageDraw.Draw(layer)
    draw.polygon(list(points), fill=rgba(color))
    target.alpha_composite(layer)


def draw_neon_ring(target: Image.Image, box: tuple[int, int, int, int], color: Sequence[int], width: int, glow: float) -> None:
    mask = Image.new("L", target.size, 0)
    draw = ImageDraw.Draw(mask)
    draw.ellipse(box, outline=255, width=width)
    add_glow(target, mask, color, blur_radius=glow, alpha_scale=0.6)
    layer = Image.new("RGBA", target.size, (0, 0, 0, 0))
    ImageDraw.Draw(layer).ellipse(box, outline=rgba(color), width=width)
    target.alpha_composite(layer)


def glass_panel(
    size: tuple[int, int],
    box: tuple[int, int, int, int],
    radius: int,
    border_color: Sequence[int],
    fill_color: Sequence[int] = PALETTE["glass"],
    border_width: int = 3,
    glow: float = 7,
    top_sheen: bool = True,
) -> Image.Image:
    img = make_canvas(size)
    mask = rounded_rect_mask(size, box, radius)
    fill = Image.new("RGBA", size, rgba(fill_color))
    paste_masked(img, fill, mask)
    inner_shadow(img, box, radius, thickness=max(4, border_width + 2), alpha=160)

    outline = rect_outline_mask(size, box, radius, border_width)
    add_glow(img, outline, border_color, blur_radius=glow, alpha_scale=0.75)
    layer = Image.new("RGBA", size, (0, 0, 0, 0))
    ImageDraw.Draw(layer).rounded_rectangle(box, radius=radius, outline=rgba(border_color), width=border_width)
    img.alpha_composite(layer)

    inner_box = (box[0] + 5, box[1] + 5, box[2] - 5, box[3] - 5)
    inner = rect_outline_mask(size, inner_box, max(0, radius - 5), 2)
    inner_layer = alpha_from_mask(inner, rgba(PALETTE["rim"], 180))
    img.alpha_composite(inner_layer)

    if top_sheen:
        add_top_sheen(img, box, radius, alpha=80)
    return img


def draw_corner_brackets(
    img: Image.Image,
    box: tuple[int, int, int, int],
    inset: int,
    length: int,
    color: Sequence[int],
    width: int,
) -> None:
    x1, y1, x2, y2 = box
    corners = [
        [(x1 + inset, y1 + inset + length), (x1 + inset, y1 + inset), (x1 + inset + length, y1 + inset)],
        [(x2 - inset - length, y1 + inset), (x2 - inset, y1 + inset), (x2 - inset, y1 + inset + length)],
        [(x1 + inset, y2 - inset - length), (x1 + inset, y2 - inset), (x1 + inset + length, y2 - inset)],
        [(x2 - inset - length, y2 - inset), (x2 - inset, y2 - inset), (x2 - inset, y2 - inset - length)],
    ]
    for pts in corners:
        draw_neon_line(img, pts, color, width, glow=6)


def save(img: Image.Image, name: str) -> None:
    path = OUT_DIR / name
    path.parent.mkdir(parents=True, exist_ok=True)
    img.save(path)
    print(path)


def gen_panel_frame() -> Image.Image:
    size = (192, 192)
    box = (12, 12, 180, 180)
    img = glass_panel(size, box, radius=26, border_color=PALETTE["cyan"], border_width=3, glow=8)
    draw_corner_brackets(img, box, inset=12, length=18, color=PALETTE["cyan"], width=3)
    return img


def gen_primary_button(pressed: bool) -> Image.Image:
    size = (240, 88)
    box = (8, 10, 232, 78)
    img = make_canvas(size)
    mask = rounded_rect_mask(size, box, radius=32)
    if pressed:
        grad = vertical_gradient(size, rgba(PALETTE["magenta"], 215), rgba((170, 22, 88, 255), 235))
    else:
        grad = vertical_gradient(size, rgba((255, 92, 173, 255), 240), rgba(PALETTE["magenta"], 245))
    paste_masked(img, grad, mask)
    add_glow(img, rect_outline_mask(size, box, 32, 3), PALETTE["magenta"], blur_radius=9, alpha_scale=0.8)
    layer = Image.new("RGBA", size, (0, 0, 0, 0))
    ImageDraw.Draw(layer).rounded_rectangle(box, radius=32, outline=rgba((255, 182, 222, 255)), width=2)
    img.alpha_composite(layer)
    if pressed:
        inner_shadow(img, box, 32, thickness=5, alpha=170)
    else:
        add_top_sheen(img, box, 32, alpha=95)
        glow_strip = rounded_rect_mask(size, (box[0] + 12, box[1] + 6, box[2] - 12, box[1] + 24), 18)
        strip = Image.new("RGBA", size, (255, 255, 255, 32))
        paste_masked(img, strip, glow_strip)
    return img


def gen_secondary_button(pressed: bool) -> Image.Image:
    size = (240, 88)
    box = (8, 10, 232, 78)
    border = PALETTE["cyan"]
    fill = PALETTE["glass"]
    img = glass_panel(size, box, radius=32, border_color=border, fill_color=fill, border_width=3, glow=7, top_sheen=not pressed)
    if pressed:
        cyan_fill = Image.new("RGBA", size, rgba(border, 32))
        paste_masked(img, cyan_fill, rounded_rect_mask(size, (box[0] + 5, box[1] + 5, box[2] - 5, box[3] - 5), 28))
        inner_shadow(img, box, 32, thickness=5, alpha=190)
    return img


def gen_slot(selected: bool) -> Image.Image:
    size = (144, 144)
    box = (12, 12, 132, 132)
    border = PALETTE["magenta"] if selected else PALETTE["cyan"]
    img = glass_panel(size, box, radius=18, border_color=border, fill_color=PALETTE["glass_dark"], border_width=3, glow=7, top_sheen=False)
    draw_corner_brackets(img, box, inset=9, length=14, color=border, width=3)
    recess_box = (box[0] + 12, box[1] + 12, box[2] - 12, box[3] - 12)
    recess = rounded_rect_mask(size, recess_box, 12)
    paste_masked(img, Image.new("RGBA", size, rgba(PALETTE["black"], 220)), recess)
    inner_shadow(img, recess_box, 12, thickness=4, alpha=170)
    return img


def gen_close() -> Image.Image:
    size = (96, 96)
    box = (10, 10, 86, 86)
    img = glass_panel(size, box, radius=38, border_color=PALETTE["cyan"], fill_color=PALETTE["glass"], border_width=3, glow=7)
    draw_neon_line(img, [(32, 32), (64, 64)], PALETTE["cyan"], 7, glow=6)
    draw_neon_line(img, [(64, 32), (32, 64)], PALETTE["cyan"], 7, glow=6)
    return img


def gen_bar_frame() -> Image.Image:
    size = (360, 56)
    img = make_canvas(size)
    box = (4, 8, 356, 48)
    outer = rounded_rect_mask(size, box, 20)
    inner = rounded_rect_mask(size, (14, 16, 346, 40), 12)
    track = ImageChops.subtract(outer, inner)
    shell = Image.new("RGBA", size, rgba(PALETTE["glass_soft"]))
    paste_masked(img, shell, outer)
    add_glow(img, rect_outline_mask(size, box, 20, 3), PALETTE["cyan"], blur_radius=7, alpha_scale=0.7)
    outline = Image.new("RGBA", size, (0, 0, 0, 0))
    ImageDraw.Draw(outline).rounded_rectangle(box, radius=20, outline=rgba(PALETTE["cyan"]), width=3)
    img.alpha_composite(outline)
    inner_shadow(img, box, 20, thickness=8, alpha=175)
    cut = Image.new("RGBA", size, (0, 0, 0, 0))
    cut.putalpha(inner.point(lambda p: int(p * 0.08)))
    img = Image.alpha_composite(img, cut)
    return img


def gen_bar_fill() -> Image.Image:
    size = (352, 48)
    box = (4, 4, 348, 44)
    img = make_canvas(size)
    mask = rounded_rect_mask(size, box, 18)
    grad = vertical_gradient(size, (255, 255, 255, 250), (205, 215, 235, 255))
    paste_masked(img, grad, mask)
    add_glow(img, mask, (255, 255, 255, 255), blur_radius=7, alpha_scale=0.45)
    add_top_sheen(img, box, 18, alpha=80)
    return img


def gen_coin() -> Image.Image:
    size = (128, 128)
    img = make_canvas(size)
    ring = (22, 20, 106, 104)
    add_glow(img, ellipse_mask(size, ring), PALETTE["amber"], blur_radius=10, alpha_scale=0.6)
    layer = Image.new("RGBA", size, (0, 0, 0, 0))
    draw = ImageDraw.Draw(layer)
    draw.ellipse(ring, fill=rgba((170, 110, 25, 255), 255), outline=rgba(PALETTE["amber"]), width=4)
    draw.ellipse((30, 28, 98, 96), fill=rgba((255, 196, 77, 255), 255))
    draw.ellipse((38, 36, 90, 88), fill=rgba((255, 220, 110, 255), 255))
    img.alpha_composite(layer)
    draw_neon_ring(img, (30, 28, 98, 96), rgba(PALETTE["amber"], 180), 2, glow=4)
    add_glow(img, ellipse_mask(size, (74, 28, 92, 46)), PALETTE["cyan"], blur_radius=6, alpha_scale=0.55)
    ImageDraw.Draw(img).ellipse((78, 30, 88, 40), fill=rgba(PALETTE["cyan"], 220))
    return img


def gen_fragment() -> Image.Image:
    size = (128, 128)
    img = make_canvas(size)
    poly = [(62, 14), (94, 40), (88, 94), (54, 116), (28, 80), (34, 36)]
    cyan_side = polygon_mask(size, [(62, 14), (94, 40), (80, 68), (48, 54)])
    magenta_side = polygon_mask(size, [(48, 54), (80, 68), (88, 94), (54, 116), (28, 80), (34, 36)])
    paste_masked(img, Image.new("RGBA", size, rgba(PALETTE["cyan"], 230)), cyan_side)
    paste_masked(img, Image.new("RGBA", size, rgba(PALETTE["magenta"], 220)), magenta_side)
    draw_neon_polygon(img, poly, rgba(PALETTE["white"], 220), glow=7)
    draw_neon_line(img, [(62, 16), (54, 114)], rgba(PALETTE["white"], 160), 2, glow=3)
    draw_neon_line(img, [(34, 38), (88, 94)], rgba(PALETTE["white"], 130), 2, glow=3)
    return img


def gen_weapon_hud_frame() -> Image.Image:
    size = (220, 120)
    box = (8, 10, 212, 110)
    img = glass_panel(size, box, radius=18, border_color=PALETTE["cyan"], border_width=3, glow=7)
    draw_corner_brackets(img, box, inset=10, length=16, color=PALETTE["cyan"], width=3)
    divider = line_mask(size, [(128, 22), (128, 98)], 3)
    add_glow(img, divider, PALETTE["cyan"], blur_radius=5, alpha_scale=0.5)
    divider_layer = Image.new("RGBA", size, (0, 0, 0, 0))
    ImageDraw.Draw(divider_layer).line((128, 22, 128, 98), fill=rgba(PALETTE["cyan"]), width=3)
    img.alpha_composite(divider_layer)
    return img


def gen_joystick_base() -> Image.Image:
    size = (256, 256)
    img = make_canvas(size)
    outer = (24, 24, 232, 232)
    inner = (56, 56, 200, 200)
    shell = ellipse_mask(size, outer)
    hole = ellipse_mask(size, inner)
    ring = ImageChops.subtract(shell, hole)
    paste_masked(img, Image.new("RGBA", size, rgba(PALETTE["glass_soft"])), shell)
    add_glow(img, ring, rgba(PALETTE["white"], 220), blur_radius=10, alpha_scale=0.45)
    draw_neon_ring(img, outer, rgba(PALETTE["white"], 215), 3, glow=7)
    draw_neon_ring(img, inner, rgba(PALETTE["rim"], 215), 2, glow=2)
    center = (116, 116, 140, 140)
    ImageDraw.Draw(img).ellipse(center, fill=rgba(PALETTE["rim"], 180))
    for i in range(8):
        angle = i * 45
        import math

        x1 = 128 + int(math.cos(math.radians(angle)) * 78)
        y1 = 128 + int(math.sin(math.radians(angle)) * 78)
        x2 = 128 + int(math.cos(math.radians(angle)) * 92)
        y2 = 128 + int(math.sin(math.radians(angle)) * 92)
        draw_neon_line(img, [(x1, y1), (x2, y2)], rgba(PALETTE["white"], 160), 2, glow=3)
    return img


def gen_joystick_knob() -> Image.Image:
    size = (128, 128)
    img = make_canvas(size)
    box = (20, 20, 108, 108)
    paste_masked(img, Image.new("RGBA", size, rgba(PALETTE["glass"], 235)), ellipse_mask(size, box))
    draw_neon_ring(img, box, rgba(PALETTE["white"], 220), 4, glow=7)
    inner_shadow(img, box, 44, thickness=10, alpha=140)
    add_top_sheen(img, box, 44, alpha=100)
    return img


def gen_round_button(pressed: bool) -> Image.Image:
    size = (160, 160)
    box = (14, 14, 146, 146)
    img = make_canvas(size)
    paste_masked(img, Image.new("RGBA", size, rgba(PALETTE["glass"], 212)), ellipse_mask(size, box))
    ring_color = rgba(PALETTE["cyan"], 255)
    draw_neon_ring(img, box, ring_color, 4, glow=8 if not pressed else 10)
    if pressed:
        inner_shadow(img, box, 66, thickness=9, alpha=180)
        tint = Image.new("RGBA", size, rgba(PALETTE["cyan"], 18))
        paste_masked(img, tint, ellipse_mask(size, (24, 24, 136, 136)))
    else:
        add_top_sheen(img, box, 66, alpha=90)
    return img


def glyph_canvas() -> Image.Image:
    return make_canvas((96, 96))


def gen_glyph_dash() -> Image.Image:
    img = glyph_canvas()
    draw_neon_line(img, [(20, 48), (48, 32)], PALETTE["white"], 7, glow=6)
    draw_neon_line(img, [(20, 48), (48, 64)], PALETTE["white"], 7, glow=6)
    draw_neon_line(img, [(52, 48), (78, 48)], PALETTE["white"], 7, glow=6)
    draw_neon_line(img, [(12, 48), (24, 48)], PALETTE["white"], 4, glow=3)
    draw_neon_line(img, [(8, 40), (18, 40)], PALETTE["white"], 3, glow=2)
    draw_neon_line(img, [(8, 56), (18, 56)], PALETTE["white"], 3, glow=2)
    return img


def gen_glyph_airstrike() -> Image.Image:
    img = glyph_canvas()
    draw_neon_ring(img, (30, 30, 66, 66), PALETTE["white"], 4, glow=5)
    draw_neon_line(img, [(48, 16), (48, 30)], PALETTE["white"], 4, glow=4)
    draw_neon_line(img, [(48, 66), (48, 80)], PALETTE["white"], 4, glow=4)
    draw_neon_line(img, [(16, 48), (30, 48)], PALETTE["white"], 4, glow=4)
    draw_neon_line(img, [(66, 48), (80, 48)], PALETTE["white"], 4, glow=4)
    plane = [(42, 24), (56, 24), (52, 38), (58, 44), (48, 41), (38, 44), (44, 38)]
    draw_neon_polygon(img, plane, PALETTE["white"], glow=4)
    return img


def gen_glyph_switch() -> Image.Image:
    img = glyph_canvas()
    draw_neon_line(img, [(28, 28), (58, 28), (58, 20), (76, 36)], PALETTE["white"], 5, glow=5)
    draw_neon_line(img, [(68, 68), (38, 68), (38, 76), (20, 60)], PALETTE["white"], 5, glow=5)
    draw_neon_line(img, [(44, 44), (52, 44)], PALETTE["white"], 5, glow=3)
    draw_neon_line(img, [(48, 40), (48, 48)], PALETTE["white"], 5, glow=3)
    return img


def gen_glyph_pickup() -> Image.Image:
    img = glyph_canvas()
    draw_neon_line(img, [(24, 58), (36, 42), (48, 42), (54, 50), (62, 50), (68, 44)], PALETTE["white"], 5, glow=5)
    draw_neon_line(img, [(24, 58), (28, 70), (44, 74), (64, 72), (76, 58)], PALETTE["white"], 5, glow=5)
    draw_neon_ring(img, (62, 22, 78, 38), PALETTE["white"], 3, glow=4)
    return img


def gen_glyph_pause() -> Image.Image:
    img = glyph_canvas()
    draw_neon_line(img, [(34, 22), (34, 74)], PALETTE["white"], 10, glow=6)
    draw_neon_line(img, [(62, 22), (62, 74)], PALETTE["white"], 10, glow=6)
    return img


def gen_slider_track() -> Image.Image:
    size = (320, 40)
    box = (8, 10, 312, 30)
    img = make_canvas(size)
    paste_masked(img, Image.new("RGBA", size, rgba(PALETTE["glass_dark"], 220)), rounded_rect_mask(size, box, 10))
    inner_shadow(img, box, 10, thickness=6, alpha=160)
    draw_neon_line(img, [(18, 20), (302, 20)], rgba(PALETTE["cyan"], 180), 2, glow=3)
    return img


def gen_slider_fill() -> Image.Image:
    size = (320, 40)
    box = (8, 10, 312, 30)
    img = make_canvas(size)
    mask = rounded_rect_mask(size, box, 10)
    grad = horizontal_gradient(size, rgba((195, 255, 255, 255)), rgba(PALETTE["cyan"], 255))
    paste_masked(img, grad, mask)
    add_glow(img, mask, PALETTE["cyan"], blur_radius=7, alpha_scale=0.55)
    add_top_sheen(img, box, 10, alpha=75)
    return img


def gen_slider_handle() -> Image.Image:
    size = (72, 72)
    img = make_canvas(size)
    box = (10, 10, 62, 62)
    paste_masked(img, Image.new("RGBA", size, rgba(PALETTE["glass"], 235)), ellipse_mask(size, box))
    draw_neon_ring(img, box, PALETTE["cyan"], 4, glow=6)
    add_top_sheen(img, box, 26, alpha=95)
    return img


def gen_toggle(on: bool) -> Image.Image:
    size = (160, 72)
    img = make_canvas(size)
    track_box = (10, 16, 150, 56)
    knob_box = (86, 14, 134, 62) if on else (26, 14, 74, 62)
    if on:
        mask = rounded_rect_mask(size, track_box, 20)
        grad = horizontal_gradient(size, rgba((255, 80, 180, 255)), rgba(PALETTE["magenta"], 255))
        paste_masked(img, grad, mask)
        add_glow(img, mask, PALETTE["magenta"], blur_radius=8, alpha_scale=0.65)
    else:
        paste_masked(img, Image.new("RGBA", size, rgba(PALETTE["glass_dark"], 225)), rounded_rect_mask(size, track_box, 20))
        draw_neon_ring(img, track_box, PALETTE["cyan"], 3, glow=6)
    paste_masked(img, Image.new("RGBA", size, rgba(PALETTE["glass"], 240)), ellipse_mask(size, knob_box))
    draw_neon_ring(img, knob_box, rgba(PALETTE["white"], 235), 3, glow=5)
    add_top_sheen(img, knob_box, 24, alpha=85)
    return img


def gen_quest_check() -> Image.Image:
    size = (96, 96)
    img = make_canvas(size)
    draw_neon_ring(img, (14, 14, 82, 82), PALETTE["green"], 4, glow=8)
    draw_neon_line(img, [(28, 50), (42, 64), (68, 34)], PALETTE["green"], 7, glow=6)
    return img


def gen_game_logo() -> Image.Image:
    size = (1024, 512)
    img = make_canvas(size)
    center = (512, 256)
    frame_pts = [(280, 256), (392, 184), (512, 156), (632, 184), (744, 256), (632, 328), (512, 356), (392, 328)]
    draw_neon_polygon(img, frame_pts, rgba(PALETTE["magenta"], 180), glow=18)
    cut_pts = [(332, 256), (420, 206), (512, 188), (604, 206), (692, 256), (604, 306), (512, 324), (420, 306)]
    mask = polygon_mask(size, cut_pts)
    cut = Image.new("RGBA", size, rgba(PALETTE["black"], 210))
    paste_masked(img, cut, mask)
    chevrons = [
        [(364, 256), (460, 212), (496, 228), (416, 256), (496, 284), (460, 300)],
        [(660, 256), (564, 212), (528, 228), (608, 256), (528, 284), (564, 300)],
    ]
    for pts in chevrons:
        draw_neon_polygon(img, pts, PALETTE["cyan"], glow=14)
    core = ellipse_mask(size, (470, 214, 554, 298))
    paste_masked(img, Image.new("RGBA", size, rgba(PALETTE["amber"], 235)), core)
    add_glow(img, core, PALETTE["magenta"], blur_radius=16, alpha_scale=0.5)
    draw_neon_ring(img, (454, 198, 570, 314), rgba(PALETTE["white"], 230), 6, glow=12)
    for dx in (-170, -110, 110, 170):
        draw_neon_line(img, [(512 + dx, 190), (512 + dx // 2, 236)], rgba(PALETTE["cyan"], 190), 8, glow=10)
        draw_neon_line(img, [(512 + dx, 322), (512 + dx // 2, 276)], rgba(PALETTE["magenta"], 190), 8, glow=10)
    return img


def gen_gear() -> Image.Image:
    size = (96, 96)
    img = make_canvas(size)
    draw_neon_ring(img, (24, 24, 72, 72), PALETTE["cyan"], 5, glow=6)
    for angle in range(0, 360, 45):
        import math

        cx, cy = 48, 48
        x1 = cx + int(math.cos(math.radians(angle)) * 18)
        y1 = cy + int(math.sin(math.radians(angle)) * 18)
        x2 = cx + int(math.cos(math.radians(angle)) * 34)
        y2 = cy + int(math.sin(math.radians(angle)) * 34)
        draw_neon_line(img, [(x1, y1), (x2, y2)], PALETTE["cyan"], 6, glow=4)
    draw_neon_ring(img, (40, 40, 56, 56), PALETTE["cyan"], 4, glow=3)
    return img


def gen_sound(on: bool) -> Image.Image:
    size = (96, 96)
    img = make_canvas(size)
    draw_neon_polygon(img, [(18, 44), (30, 44), (44, 32), (44, 64), (30, 52), (18, 52)], PALETTE["cyan"], glow=4)
    if on:
        draw_neon_line(img, [(54, 38), (64, 48), (54, 58)], PALETTE["cyan"], 5, glow=4)
        draw_neon_line(img, [(62, 30), (76, 48), (62, 66)], PALETTE["cyan"], 4, glow=4)
    else:
        draw_neon_line(img, [(56, 34), (78, 62)], PALETTE["cyan"], 5, glow=4)
        draw_neon_line(img, [(78, 34), (56, 62)], PALETTE["cyan"], 5, glow=4)
    return img


def gen_ad_badge() -> Image.Image:
    size = (128, 128)
    img = make_canvas(size)
    box = (18, 22, 110, 106)
    paste_masked(img, Image.new("RGBA", size, rgba(PALETTE["glass"], 228)), rounded_rect_mask(size, box, 24))
    add_glow(img, rect_outline_mask(size, box, 24, 3), PALETTE["amber"], blur_radius=8, alpha_scale=0.55)
    draw = ImageDraw.Draw(img)
    draw.rounded_rectangle(box, radius=24, outline=rgba(PALETTE["cyan"]), width=3)
    tri = [(44, 42), (44, 86), (78, 64)]
    draw_neon_polygon(img, tri, PALETTE["amber"], glow=6)
    gift = [(82, 44), (94, 44), (94, 56), (82, 56)]
    draw_neon_polygon(img, gift, PALETTE["cyan"], glow=4)
    draw_neon_line(img, [(88, 38), (88, 62)], PALETTE["cyan"], 3, glow=3)
    draw_neon_line(img, [(80, 50), (96, 50)], PALETTE["cyan"], 3, glow=3)
    draw_neon_line(img, [(98, 34), (102, 26), (106, 34)], PALETTE["amber"], 3, glow=3)
    return img


def generate_all() -> None:
    save(gen_panel_frame(), "panel_frame.png")
    save(gen_primary_button(False), "btn_primary_normal.png")
    save(gen_primary_button(True), "btn_primary_pressed.png")
    save(gen_secondary_button(False), "btn_secondary_normal.png")
    save(gen_secondary_button(True), "btn_secondary_pressed.png")
    save(gen_slot(False), "slot_frame.png")
    save(gen_slot(True), "slot_frame_selected.png")
    save(gen_close(), "close_x.png")

    save(gen_bar_frame(), "bar_frame.png")
    save(gen_bar_fill(), "bar_fill.png")
    save(gen_coin(), "icon_coin.png")
    save(gen_fragment(), "icon_fragment.png")
    save(gen_weapon_hud_frame(), "weapon_hud_frame.png")

    save(gen_joystick_base(), "joystick_base.png")
    save(gen_joystick_knob(), "joystick_knob.png")
    save(gen_round_button(False), "btn_round_normal.png")
    save(gen_round_button(True), "btn_round_pressed.png")
    save(gen_glyph_dash(), "glyph_dash.png")
    save(gen_glyph_airstrike(), "glyph_airstrike.png")
    save(gen_glyph_switch(), "glyph_switch.png")
    save(gen_glyph_pickup(), "glyph_pickup.png")
    save(gen_glyph_pause(), "glyph_pause.png")

    save(gen_slider_track(), "slider_track.png")
    save(gen_slider_fill(), "slider_fill.png")
    save(gen_slider_handle(), "slider_handle.png")
    save(gen_toggle(True), "toggle_on.png")
    save(gen_toggle(False), "toggle_off.png")
    save(gen_quest_check(), "quest_check.png")

    save(gen_game_logo(), "game_logo.png")
    save(gen_gear(), "icon_gear.png")
    save(gen_sound(True), "icon_sound_on.png")
    save(gen_sound(False), "icon_sound_off.png")
    save(gen_ad_badge(), "ad_badge.png")


if __name__ == "__main__":
    generate_all()
