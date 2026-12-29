# Makes the SpeedTrace images (needs Pillow; writes into this folder). Same colors as SpeedHud.
from PIL import Image, ImageDraw, ImageFont
import os
HERE = os.path.dirname(os.path.abspath(__file__))
W, H, SS = 240, 80, 4
STOPS = [(0.0, (34, 211, 238)), (0.38, (59, 130, 246)), (0.68, (168, 85, 247)), (1.0, (244, 63, 94))]
FONTS = ['C:/Windows/Fonts/bahnschrift.ttf', '/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf']

def mix(f):
    for (a, ca), (b, cb) in zip(STOPS, STOPS[1:]):
        if f <= b:
            t = (f - a) / (b - a)
            return tuple(int(ca[i] + (cb[i] - ca[i]) * t) for i in range(3))
    return STOPS[-1][1]

# the card: the same dark glass as SpeedHud, with two grid lines (100 and 200 km/h)
img = Image.new('RGBA', (W * SS, H * SS), (0, 0, 0, 0))
shade = Image.new('RGBA', img.size, (0, 0, 0, 0))
sd = ImageDraw.Draw(shade)
for y in range(H * SS):
    t = y / (H * SS)
    sd.line([(0, y), (W * SS, y)], fill=(int(22 - 12 * t), int(28 - 14 * t), int(42 - 18 * t), int(215 + 15 * t)))
mask = Image.new('L', img.size, 0)
ImageDraw.Draw(mask).rounded_rectangle((SS, SS, (W - 1) * SS, (H - 1) * SS), radius=12 * SS, fill=255)
img.paste(shade, (0, 0), mask)
over = Image.new('RGBA', img.size, (0, 0, 0, 0))
d = ImageDraw.Draw(over)
d.rounded_rectangle((SS, SS, (W - 1) * SS, (H - 1) * SS), radius=12 * SS, outline=(255, 255, 255, 34), width=SS)
font = ImageFont.truetype(next(p for p in FONTS if os.path.exists(p)), 9 * SS)
for y, label in ((14, '200'), (40, '100')):          # bars stand on y = 66 and are 52 tall
    d.line([(30 * SS, y * SS), (230 * SS, y * SS)], fill=(255, 255, 255, 26), width=SS)
    d.text((24 * SS, y * SS), label, font=font, fill=(148, 163, 184, 220), anchor='rm')
d.line([(30 * SS, 67 * SS), (230 * SS, 67 * SS)], fill=(255, 255, 255, 50), width=SS)
d.text((30 * SS, 73 * SS), '10 s ago', font=font, fill=(100, 116, 139, 255), anchor='lm')
d.text((230 * SS, 73 * SS), 'now', font=font, fill=(100, 116, 139, 255), anchor='rm')
img.alpha_composite(over)
img.resize((W, H), Image.LANCZOS).save(os.path.join(HERE, 'spt_bg.png'))

# the bars: one image for each height from 1 to 52 pixels, colored by height. They are 8 wide with only
# 3 columns colored, because a very narrow image did not show up in the game
for h in range(1, 53):
    bar = Image.new('RGBA', (8, 52))
    for y in range(52 - h, 52):
        ImageDraw.Draw(bar).line([(0, y), (2, y)], fill=mix((51 - y) / 51) + (255,))
    bar.save(os.path.join(HERE, 'spt_h%d.png' % h))
