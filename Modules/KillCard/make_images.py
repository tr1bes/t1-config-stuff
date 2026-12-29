# draws kc_panel.png, the see-through dark card. Needs Pillow.
import os
from PIL import Image, ImageDraw
Z = 4
im = Image.new("RGBA", (300 * Z, 98 * Z), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
d.rounded_rectangle((0, 0, 300 * Z - 1, 98 * Z - 1), 6 * Z, fill=(14, 17, 22, 205))
d.rectangle((0, 10 * Z, 2 * Z, 88 * Z), fill=(255, 140, 92, 255))
im.resize((300, 98), Image.LANCZOS).save(os.path.join(os.path.dirname(os.path.abspath(__file__)), "kc_panel.png"))
