# Draws the map title letters, line and black bars (needs Pillow; writes into this folder).
import os
from PIL import Image, ImageDraw, ImageFilter, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__))
SS = 3
FONTS = ['C:/Windows/Fonts/bahnschrift.ttf', '/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf']
FONT = next(p for p in FONTS if os.path.exists(p))
NAMES = {' ': 'space', '-': 'dash'}

def letters(prefix, w, h, size, color):
    font = ImageFont.truetype(FONT, size * SS)
    for ch in 'abcdefghijklmnopqrstuvwxyz0123456789 -':
        img = Image.new('RGBA', (w * SS, h * SS), (0, 0, 0, 0))
        shadow = img.copy()
        ImageDraw.Draw(shadow).text((w * SS / 2, h * SS / 2 + SS), ch.upper(), font=font, anchor='mm',
                                    fill=(0, 0, 0, 255), stroke_width=SS, stroke_fill=(0, 0, 0, 255))
        img.alpha_composite(shadow.filter(ImageFilter.GaussianBlur(2 * SS)))
        ImageDraw.Draw(img).text((w * SS / 2, h * SS / 2), ch.upper(), font=font, anchor='mm', fill=color)
        img.resize((w, h), Image.LANCZOS).save(os.path.join(HERE, '%s%s.png' % (prefix, NAMES.get(ch, ch))))

letters('mt_b', 40, 58, 46, (255, 255, 255, 255))      # the map name
letters('mt_s', 16, 24, 15, (103, 232, 249, 255))      # the game type

# the accent line: fades out at both ends, cyan to purple
line = Image.new('RGBA', (256, 6), (0, 0, 0, 0))
for x in range(256):
    t = x / 255
    a = int(255 * min(1, 4 * min(t, 1 - t)))
    c = (int(34 + 134 * t), int(211 - 126 * t), int(238 + 9 * t))
    for y in range(6):
        line.putpixel((x, y), c + (a if y in (2, 3) else a // 4,))
line.save(os.path.join(HERE, 'mt_line.png'))
Image.new('RGBA', (256, 48), (4, 6, 10, 235)).save(os.path.join(HERE, 'mt_bar.png'))
