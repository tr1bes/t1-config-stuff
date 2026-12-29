# Makes odo_strip.png: the digits 0-9 and 0 again, stacked, 16 x 22 each.
from PIL import Image, ImageDraw, ImageFont
import os
font = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf", 18)
im = Image.new("RGBA", (16, 22 * 11), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
for i in range(11):
    d.text((8, i * 22 + 11), str(i % 10), font=font, fill=(255, 255, 255, 255), anchor="mm")
im.save(os.path.join(os.path.dirname(os.path.abspath(__file__)), "odo_strip.png"))
