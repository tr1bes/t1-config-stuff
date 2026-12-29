# Draws the lightning strips (needs Pillow; writes into this folder). 6 frames, across and down.
import os, random
from PIL import Image, ImageDraw, ImageFilter
HERE = os.path.dirname(os.path.abspath(__file__))
SS, W, H = 3, 256, 40

def bolt(rng, y0, spread, n):
    """a jagged line across the strip; both ends sit at y0 so strips join up"""
    pts = [(0, y0)]
    for i in range(1, n):
        pts.append((i * W / n + rng.uniform(-4, 4), y0 + rng.uniform(-spread, spread)))
    pts.append((W, y0))
    return [(x * SS, y * SS) for x, y in pts]

for f in range(6):
    rng = random.Random(100 + f)
    img = Image.new('RGBA', (W * SS, H * SS), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    for y in range(H):                                      # a soft blue edge, strongest at the rim
        d.line([(0, y * SS), (W * SS, y * SS)], fill=(30, 110, 255, int(120 * (1 - y / H) ** 2)), width=SS)
    halo = Image.new('RGBA', img.size, (0, 0, 0, 0))
    hd = ImageDraw.Draw(halo)
    core = Image.new('RGBA', img.size, (0, 0, 0, 0))
    cd = ImageDraw.Draw(core)
    for y0, spread, width, n in ((12, 10, 3, 18), (12, 6, 1.5, 26)):
        pts = bolt(rng, y0, spread, n)
        hd.line(pts, fill=(60, 190, 255, 255), width=int((width + 5) * SS), joint='curve')
        cd.line(pts, fill=(235, 250, 255, 255), width=int(width * SS), joint='curve')
    for _ in range(5):                                      # little forks reaching into the screen
        x, y = rng.uniform(15, W - 15), 12
        pts = [(x * SS, y * SS)]
        for _ in range(3):
            x += rng.uniform(-10, 10)
            y += rng.uniform(4, 9)
            pts.append((x * SS, y * SS))
        hd.line(pts, fill=(60, 190, 255, 200), width=4 * SS)
        cd.line(pts, fill=(200, 235, 255, 230), width=SS)
    img.alpha_composite(halo.filter(ImageFilter.GaussianBlur(4 * SS)))
    img.alpha_composite(core)
    top = img.resize((W, H), Image.LANCZOS)
    top.save(os.path.join(HERE, 'ff_t%d.png' % f))
    top.transpose(Image.FLIP_TOP_BOTTOM).save(os.path.join(HERE, 'ff_b%d.png' % f))
    top.transpose(Image.TRANSPOSE).save(os.path.join(HERE, 'ff_l%d.png' % f))
    top.transpose(Image.TRANSPOSE).transpose(Image.FLIP_LEFT_RIGHT).save(os.path.join(HERE, 'ff_r%d.png' % f))
