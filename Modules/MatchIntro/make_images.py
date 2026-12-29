# Draws the match intro cards, letters and clash flash (needs Pillow; writes into this folder).
import math, os, random
from PIL import Image, ImageDraw, ImageFilter, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__))
SS = 3
FONTS = ['C:/Windows/Fonts/bahnschrift.ttf', '/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf']
FONT = next(p for p in FONTS if os.path.exists(p))
BLUE, ROSE = (34, 211, 238), (244, 63, 94)

def blank(w, h):
    return Image.new('RGBA', (w * SS, h * SS), (0, 0, 0, 0))

def save(img, name, w, h):
    img.resize((w, h), Image.LANCZOS).save(os.path.join(HERE, name))

def card(color, label, left):
    W, H = 256, 96
    img, halo = blank(W, H), blank(W, H)
    # a slanted glass panel, its sharp edge toward the middle of the screen
    pts = [(6, 10), (250, 10), (228, 86), (6, 86)] if left else [(6, 10), (250, 10), (250, 86), (28, 86)]
    pts = [(x * SS, y * SS) for x, y in pts]
    ImageDraw.Draw(halo).polygon(pts, outline=color + (255,), width=7 * SS)
    img.alpha_composite(halo.filter(ImageFilter.GaussianBlur(5 * SS)))
    d = ImageDraw.Draw(img)
    d.polygon(pts, fill=(16, 20, 32, 232))
    d.line(pts + [pts[0]], fill=color + (255,), width=2 * SS)
    x = 236 if left else 20
    d.rectangle(((10 if left else 240) * SS, 14 * SS, (16 if left else 246) * SS, 82 * SS), fill=color + (255,))
    d.text(((128) * SS, 27 * SS), label, font=ImageFont.truetype(FONT, 11 * SS), anchor='mm', fill=color + (255,))
    save(img, 'mi_card_%s.png' % ('l' if left else 'r'), W, H)

card(BLUE, 'Y O U R   T E A M', True)
card(ROSE, 'E N E M Y', False)

# big letters for the team names, all 14 wide so the script can center a name (the game ignores
# upper and lower case in file names)
big = ImageFont.truetype(FONT, 16 * SS)
for ch in 'abcdefghijklmnopqrstuvwxyz0123456789 ':
    img = blank(14, 28)
    ImageDraw.Draw(img).text((7 * SS, 14 * SS), ch.upper(), font=big, anchor='mm', fill=(255, 255, 255, 255))
    save(img, 'mi_c_%s.png' % ('space' if ch == ' ' else ch), 14, 28)

# the clash: a white flash, a ring and sparks, with VS left behind
random.seed(5)
RAYS = [(random.uniform(0, 2 * math.pi), random.uniform(0.6, 1.2)) for _ in range(40)]
for f in range(10):
    t = f / 9
    e = 1 - (1 - t) ** 3
    a = int(255 * (1 - t))
    img = blank(240, 240)
    d = ImageDraw.Draw(img)
    c = 120 * SS
    r = (20 + 90 * e) * SS
    d.ellipse((c - r, c - r, c + r, c + r), outline=(255, 255, 255, a), width=max(1, int((10 * (1 - t) + 1) * SS)))
    for ang, sp in RAYS:
        r1 = 24 + 92 * e * sp
        r0 = r1 - 30 * (1 - t) - 4
        d.line([(c + r0 * SS * math.cos(ang), c + r0 * SS * math.sin(ang)),
                (c + r1 * SS * math.cos(ang), c + r1 * SS * math.sin(ang))],
               fill=(BLUE if math.cos(ang) < 0 else ROSE) + (a,), width=3 * SS)
    out = img.filter(ImageFilter.GaussianBlur(3 * SS))
    out.alpha_composite(img)
    if f < 3:
        flash = blank(240, 240)
        rr = (40 + 24 * f) * SS
        ImageDraw.Draw(flash).ellipse((c - rr, c - rr, c + rr, c + rr), fill=(255, 255, 255, 235 - 70 * f))
        out.alpha_composite(flash.filter(ImageFilter.GaussianBlur(11 * SS)))
    d = ImageDraw.Draw(out)
    k = 34
    d.ellipse((c - k * SS, c - k * SS, c + k * SS, c + k * SS), fill=(16, 20, 32, 245), outline=(255, 255, 255, 255), width=3 * SS)
    d.text((c, c), 'VS', font=ImageFont.truetype(FONT, 28 * SS), anchor='mm', fill=(255, 255, 255, 255))
    save(out, 'mi_vs%d.png' % f, 240, 240)
