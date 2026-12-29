# Draws every frame of the mid-air shockwave (needs Pillow; writes into this folder).
import math, os, random
from PIL import Image, ImageDraw, ImageFilter, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__))
SS = 3
FONTS = ['C:/Windows/Fonts/bahnschrift.ttf', '/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf']
FONT = next(p for p in FONTS if os.path.exists(p))
CYAN, PURPLE, ROSE = (34, 211, 238), (168, 85, 247), (244, 63, 94)

def mix(a, b, t):
    return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(3))

def blank(w, h):
    return Image.new('RGBA', (w * SS, h * SS), (0, 0, 0, 0))

def save(img, name, w, h):
    img.resize((w, h), Image.LANCZOS).save(os.path.join(HERE, name))

def glow(layer, blur):
    out = layer.filter(ImageFilter.GaussianBlur(blur * SS))
    out.alpha_composite(out)
    out.alpha_composite(layer)
    return out

# 16 ring frames: a flash, a ring bursting outward, a second ring behind it and flying sparks
random.seed(7)
SPARKS = [(random.uniform(0, 2 * math.pi), random.uniform(0.75, 1.15)) for _ in range(28)]
for f in range(16):
    t = f / 15
    e = 1 - (1 - t) ** 3                 # fast at first, then slowing
    a = int(255 * (1 - t) ** 0.8)
    img = blank(256, 256)
    d = ImageDraw.Draw(img)
    c = 128 * SS
    def ring(r, width, color, alpha):
        d.ellipse((c - r * SS, c - r * SS, c + r * SS, c + r * SS), outline=color + (alpha,), width=max(1, int(width * SS)))
    ring(14 + 104 * e, 2 + 12 * (1 - t), mix(CYAN, PURPLE, t), a)
    if f > 2:
        ring(10 + 76 * e, 1 + 4 * (1 - t), mix(PURPLE, ROSE, t), a * 2 // 3)
    for ang, speed in SPARKS:
        r1 = 16 + 108 * e * speed
        r0 = r1 - 20 * (1 - t) - 3
        d.line([(c + r0 * SS * math.cos(ang), c + r0 * SS * math.sin(ang)),
                (c + r1 * SS * math.cos(ang), c + r1 * SS * math.sin(ang))], fill=(255, 255, 255, a), width=2 * SS)
    out = glow(img, 4)
    if f < 3:                            # the opening flash
        flash = blank(256, 256)
        r = (26 + 14 * f) * SS
        ImageDraw.Draw(flash).ellipse((c - r, c - r, c + r, c + r), fill=(255, 255, 255, 170 - 55 * f))
        out.alpha_composite(flash.filter(ImageFilter.GaussianBlur(9 * SS)))
    save(out, 'maf_r%d.png' % f, 256, 256)

def word(text, size, color, alpha, w, h):
    img = blank(w, h)
    font = ImageFont.truetype(FONT, int(size * SS))
    ImageDraw.Draw(img).text((w * SS / 2, h * SS / 2), text, font=font, anchor='mm', fill=(255, 255, 255, alpha))
    halo = blank(w, h)
    ImageDraw.Draw(halo).text((w * SS / 2, h * SS / 2), text, font=font, anchor='mm',
                              fill=color + (alpha,), stroke_width=3 * SS, stroke_fill=color + (alpha,))
    halo = halo.filter(ImageFilter.GaussianBlur(5 * SS))
    halo.alpha_composite(img)
    return halo

# the word: punches in big (0-2), sits (3), then fades (4-6)
for i, (size, alpha) in enumerate([(46, 140), (40, 210), (30, 255), (34, 255), (34, 180), (34, 110), (34, 45)]):
    save(word('MID-AIR', size, mix(CYAN, PURPLE, 0.6), alpha, 240, 60), 'maf_w%d.png' % i, 240, 60)
# the distance: digits and "m"
for ch in '0123456789':
    save(word(ch, 24, PURPLE, 255, 20, 34), 'maf_d%s.png' % ch, 20, 34)
save(word('m', 20, PURPLE, 255, 24, 34), 'maf_m.png', 24, 34)

# ---- double mid-air (gold, two rings) and long shot (scope, bigger number) ----
GOLD, ORANGE, RED = (255, 214, 74), (255, 140, 40), (255, 70, 60)

# 16 gold ring frames: two rings, one chasing the other, and more sparks
for f in range(16):
    img = blank(256, 256)
    d = ImageDraw.Draw(img)
    c = 128 * SS
    for delay, color, width in ((0, GOLD, 13), (4, ORANGE, 9)):
        if f < delay:
            continue
        t = (f - delay) / (15 - delay)
        r = (14 + 106 * (1 - (1 - t) ** 3)) * SS
        d.ellipse((c - r, c - r, c + r, c + r), outline=mix(color, RED, t * 0.6) + (int(255 * (1 - t) ** 0.8),),
                  width=int((2 + width * (1 - t)) * SS))
    t = f / 15
    for i, (ang, speed) in enumerate(SPARKS + [(a + 0.7, s * 0.8) for a, s in SPARKS]):
        r1 = 16 + 108 * (1 - (1 - t) ** 3) * speed
        r0 = r1 - 22 * (1 - t) - 3
        d.line([(c + r0 * SS * math.cos(ang), c + r0 * SS * math.sin(ang)),
                (c + r1 * SS * math.cos(ang), c + r1 * SS * math.sin(ang))],
               fill=(GOLD if i % 2 else (255, 255, 255)) + (int(255 * (1 - t) ** 0.8),), width=2 * SS)
    save(glow(img, 4), 'maf_g%d.png' % f, 256, 256)

# the words for the two new ones, with the same punch in and fade as MID-AIR
for i, (size, alpha) in enumerate([(30, 140), (27, 210), (21, 255), (24, 255), (24, 180), (24, 110), (24, 45)]):
    save(word('DOUBLE MID-AIR', size, ORANGE, alpha, 240, 60), 'maf_x%d.png' % i, 240, 60)
for i, (size, alpha) in enumerate([(40, 140), (35, 210), (27, 255), (30, 255), (30, 180), (30, 110), (30, 45)]):
    save(word('LONG SHOT', size, RED, alpha, 240, 60), 'maf_y%d.png' % i, 240, 60)

# 10 scope frames: a sniper reticle that snaps in from large and turns into place
for f in range(10):
    e = 1 - (1 - f / 9) ** 3
    scale, turn, a = 1.9 - 0.9 * e, (1 - e) * 1.2, int(90 + 165 * e)
    img = blank(256, 256)
    d = ImageDraw.Draw(img)
    c = 128 * SS
    r = 62 * scale * SS
    d.ellipse((c - r, c - r, c + r, c + r), outline=(255, 255, 255, a), width=2 * SS)
    def radial(ang, r0, r1, color, width):
        d.line([(c + r0 * scale * SS * math.cos(ang), c + r0 * scale * SS * math.sin(ang)),
                (c + r1 * scale * SS * math.cos(ang), c + r1 * scale * SS * math.sin(ang))],
               fill=color + (a,), width=width * SS)
    for k in range(4):
        radial(turn + k * math.pi / 2, 26, 78, RED, 3)
    for k in range(36):
        radial(turn + k * math.pi / 18, 56, 62, (255, 255, 255), 1)
    save(glow(img, 3), 'maf_z%d.png' % f, 256, 256)

# bigger gold digits for a long shot
for ch in '0123456789':
    save(word(ch, 34, ORANGE, 255, 28, 46), 'maf_l%s.png' % ch, 28, 46)
save(word('m', 27, ORANGE, 255, 34, 46), 'maf_lm.png', 34, 46)
