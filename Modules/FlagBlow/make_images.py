# Draws every frame of the flag capture blowout (needs Pillow; writes into this folder).
# Two color sets: "g" (your team scored, gold) and "r" (they scored, red).
import math, os, random
from PIL import Image, ImageDraw, ImageFilter, ImageFont, ImageChops
HERE = os.path.dirname(os.path.abspath(__file__))
SS = 3
FONTS = ['C:/Windows/Fonts/bahnschrift.ttf', '/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf']
FONT = next(p for p in FONTS if os.path.exists(p))
SETS = {'g': ((255, 214, 74), (255, 140, 40), (255, 250, 220), 'FLAG CAPTURED'),
        'r': ((255, 82, 110), (150, 40, 190), (255, 220, 228), 'ENEMY CAPTURE')}
N = 256

def blank(w=N, h=N):
    return Image.new('RGBA', (w * SS, h * SS), (0, 0, 0, 0))

def save(img, name, w=N, h=N):
    img.resize((w, h), Image.LANCZOS).save(os.path.join(HERE, name))

def fade(img, a):
    img = img.copy()
    img.putalpha(img.getchannel('A').point(lambda v: int(v * a)))
    return img

def glow(layer, blur):
    out = layer.filter(ImageFilter.GaussianBlur(blur * SS))
    out.alpha_composite(layer)
    return out

def poly(cx, cy, r, sides, turn):
    return [((cx + r * math.cos(turn + i * 2 * math.pi / sides)) * SS,
             (cy + r * math.sin(turn + i * 2 * math.pi / sides)) * SS) for i in range(sides)]

def rays(color, frame):
    """12 light rays, turned a bit each frame; 6 frames make a loop"""
    img = blank()
    d = ImageDraw.Draw(img)
    c = 128 * SS
    step = math.pi / 6
    for i in range(12):
        a = i * step + frame * step / 6
        d.polygon([(c, c), (c + 128 * SS * math.cos(a - 0.09), c + 128 * SS * math.sin(a - 0.09)),
                   (c + 128 * SS * math.cos(a + 0.09), c + 128 * SS * math.sin(a + 0.09))], fill=color + (255,))
    falloff = Image.radial_gradient('L').resize(img.size).point(lambda v: max(0, min(255, int((182 - v) * 3))))
    img.putalpha(ImageChops.multiply(img.getchannel('A'), falloff))
    # a soft dark disc behind the rays, so they stand out against a bright sky
    dark = Image.new('RGBA', img.size, (10, 12, 24, 0))
    dark.putalpha(Image.radial_gradient('L').resize(img.size).point(lambda v: max(0, min(150, (170 - v) * 2))))
    dark.alpha_composite(img.filter(ImageFilter.GaussianBlur(1.5 * SS)))
    return dark

def badge(main, second, light):
    img = blank()
    d = ImageDraw.Draw(img)
    d.polygon(poly(128, 128, 74, 6, -math.pi / 2), fill=main + (255,))
    d.polygon(poly(128, 128, 66, 6, -math.pi / 2), fill=second + (255,))
    d.polygon(poly(128, 128, 58, 6, -math.pi / 2), fill=(20, 24, 36, 245))
    # the flag: a pole and a waving cloth
    d.rounded_rectangle((104 * SS, 98 * SS, 110 * SS, 164 * SS), radius=3 * SS, fill=light + (255,))
    top = [(110 + x, 100 + 5 * math.sin(x / 46 * 2 * math.pi)) for x in range(0, 47, 2)]
    bottom = [(x, y + 32) for x, y in reversed(top)]
    d.polygon([(x * SS, y * SS) for x, y in top + bottom], fill=main + (255,))
    return glow(img, 7)

def zoom(img, scale, alpha):
    size = int(img.width * scale)
    big = img.resize((size, size), Image.LANCZOS)
    out = blank()
    off = (img.width - size) // 2
    if off >= 0:
        out.paste(big, (off, off))
    else:
        out = big.crop((-off, -off, -off + img.width, -off + img.height))
    return fade(out, alpha)

random.seed(3)
BITS = [(random.uniform(0, 2 * math.pi), random.uniform(0.55, 1.2), random.uniform(4, 8), random.randrange(3))
        for _ in range(80)]

def sparks(colors, frame):
    """confetti thrown out from the badge, falling as it goes"""
    t = frame / 17
    e = 1 - (1 - t) ** 2.4
    a = int(255 * min(1, 2.2 * (1 - t)))
    img = blank()
    d = ImageDraw.Draw(img)
    for ang, speed, size, col in BITS:
        x = 128 + math.cos(ang) * (50 + 85 * e * speed)
        y = 128 + math.sin(ang) * (50 + 85 * e * speed) + 34 * t * t
        tx, ty = math.cos(ang) * 11 * (1 - t), math.sin(ang) * 11 * (1 - t)
        d.line([((x - tx) * SS, (y - ty) * SS), (x * SS, y * SS)], fill=colors[col] + (a,), width=int(size * SS * 0.8))
    if frame < 4:                                        # a flash and a shock ring as the badge lands
        r = (70 + 16 * frame) * SS
        c = 128 * SS
        d.ellipse((c - r, c - r, c + r, c + r), outline=colors[2] + (230 - 55 * frame,), width=(9 - 2 * frame) * SS)
    return glow(img, 3)

def banner(text, color):
    img = blank(N, 48)
    d = ImageDraw.Draw(img)
    font = ImageFont.truetype(FONT, 25 * SS)
    d.rounded_rectangle((8 * SS, 6 * SS, 248 * SS, 42 * SS), radius=18 * SS, fill=(18, 22, 34, 225),
                        outline=color + (255,), width=2 * SS)
    d.text((128 * SS, 24 * SS), text, font=font, fill=(255, 255, 255, 255), anchor='mm')
    return glow(img, 4)

for k, (main, second, light, text) in SETS.items():
    for f in range(6):
        save(rays(main, f), 'cap_%s_ray%d.png' % (k, f))
    b = badge(main, second, light)
    for i, (scale, alpha) in enumerate([(1.7, 0.35), (1.35, 0.8), (0.86, 1), (1.1, 1), (1, 1), (1.05, 0.6), (1.1, 0.25)]):
        save(zoom(b, scale, alpha), 'cap_%s_badge%d.png' % (k, i))
    for f in range(18):
        save(sparks([main, second, light], f), 'cap_%s_spark%d.png' % (k, f))
    save(banner(text, main), 'cap_%s_banner.png' % k, N, 48)
