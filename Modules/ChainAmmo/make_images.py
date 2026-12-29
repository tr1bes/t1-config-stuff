# Draws every picture for ChainAmmo (needs Pillow; writes into this folder).
import math, os
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__))
SS = 4
FONT = os.path.join(HERE, 'ChakraPetch-SemiBold.ttf')
INK, RED, AMBER, GREY = (234, 241, 246), (255, 92, 108), (255, 198, 92), (159, 176, 190)

def blank(w, h): return Image.new('RGBA', (w * SS, h * SS), (0, 0, 0, 0))
def save(img, name, w, h): img.resize((w, h), Image.LANCZOS).save(os.path.join(HERE, 'ca_%s.png' % name))
def pts(p, dx=0, dy=0, k=1): return [((p[i] * k + dx) * SS, (p[i + 1] * k + dy) * SS) for i in range(0, len(p), 2)]

def text(d, x, y, s, size, color, anchor='mm'):
    f = ImageFont.truetype(FONT, size * SS)
    d.text((x * SS, (y + 1) * SS), s, font=f, anchor=anchor, fill=(0, 0, 0, 150))
    d.text((x * SS, y * SS), s, font=f, anchor=anchor, fill=color + (255,))

# the panel: dark glass, the chaingun, its name, the empty bar
W, H = 324, 88
img = blank(W, H)
shape = [0, 4, 310, 4, 323, 18, 323, 84, 14, 84, 0, 70]
mask = Image.new('L', img.size, 0)
ImageDraw.Draw(mask).polygon(pts(shape), fill=255)
fade = Image.linear_gradient('L').rotate(90).resize(img.size).point(lambda v: 112 + (200 - 112) * v // 255)
glass = Image.new('RGBA', img.size, (11, 17, 24, 255)); glass.putalpha(fade)
img.paste(glass, (0, 0), mask)
line = blank(W, H); ld = ImageDraw.Draw(line)
ld.line(pts(shape + shape[:2]), fill=(255, 255, 255, 40), width=SS)
ld.line(pts([184, 16, 184, 72]), fill=(255, 255, 255, 34), width=SS)
for i in range(20): ld.rectangle(pts([202 + i * 4, 55, 204.6 + i * 4, 59]), fill=(255, 255, 255, 40))
img.alpha_composite(line)
d = ImageDraw.Draw(img)
d.rectangle(pts([278, 3, 310, 5]), fill=AMBER + (255,))
gun = Image.new('L', img.size, 0); g = ImageDraw.Draw(gun)
for p in ([4,14,14,8,44,6,52,10,52,24,40,24,36,32,27,32,29,22,14,22,6,26,2,22], [53,9,104,9,104,11.5,53,11.5],
          [53,14,108,14,108,16.5,53,16.5], [53,19,104,19,104,21.5,53,21.5], [84,7,88,7,88,23.5,84,23.5]):
    g.polygon(pts(p, 20, 12, 1.3), fill=255)
metal = blank(W, H); m = ImageDraw.Draw(metal)
for y in range(H * SS):
    t = min(max((y / SS - 17) / 38, 0), 1)
    m.line([(0, y), (W * SS, y)], fill=tuple(int(a + (b - a) * t) for a, b in zip(INK, (135, 151, 166))) + (255,))
img.paste(metal, (0, 0), gun)
d = ImageDraw.Draw(img)
d.line(pts([44, 7, 44, 24], 20, 12, 1.3), fill=(16, 22, 29, 210), width=SS)
d.polygon(pts([18, 14, 38, 13, 38, 16, 18, 17], 20, 12, 1.3), fill=AMBER + (255,))
text(d, 20, 73, 'Chaingun', 13, (196, 208, 218), 'ls')
save(img, 'panel', W, H)

# digits: normal, low, and the small ones after the slash
for ch in '0123456789':
    for tag, color in (('n', INK), ('l', RED)):
        img = blank(25, 42); text(ImageDraw.Draw(img), 12.5, 21, ch, 40, color); save(img, tag + ch, 25, 42)
for ch in '/0123456789':
    img = blank(9, 16); text(ImageDraw.Draw(img), 4.5, 8, ch, 14, GREY); save(img, 's' + ('l' if ch == '/' else ch), 9, 16)
for tag, color in (('n', AMBER), ('l', RED)):
    img = blank(80, 4); d = ImageDraw.Draw(img)
    for i in range(20): d.rectangle(pts([i * 4, 0, i * 4 + 2.6, 4]), fill=color + (255,))
    save(img, 'bar' + tag, 80, 4)

# the casing: 16 angles, solid and two fades
L, T = 20, 7
shell = blank(24, 24); d = ImageDraw.Draw(shell); x0, y0 = 12 - L / 2, 12 - T / 2
for i in range(T * SS):
    t = i / (T * SS)
    a, b, k = ((138, 90, 28), (255, 223, 138), t / .35) if t < .35 else ((255, 223, 138), (143, 93, 30), (t - .35) / .65)
    d.line([(x0 * SS, y0 * SS + i), ((x0 + L) * SS, y0 * SS + i)], fill=tuple(int(p + (q - p) * k) for p, q in zip(a, b)) + (255,))
d.rectangle(pts([x0 + 3, y0, x0 + 4.6, y0 + T]), fill=(109, 68, 19, 255))
d.rectangle(pts([x0 + L - 2, y0 + 1, x0 + L, y0 + T - 1]), fill=(43, 26, 8, 255))
for f, alpha in enumerate((1, .6, .25)):
    for i in range(16):
        r = shell.rotate(-i * 22.5, Image.BICUBIC)
        r.putalpha(r.getchannel('A').point(lambda v: int(v * alpha)))
        save(r, 'c%d_%d' % (f, i), 24, 24)
