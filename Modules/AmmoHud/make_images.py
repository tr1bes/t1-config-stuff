# Makes the AmmoHud bar images: 15 segments, 100 x 9. Change the colors and run again.
from PIL import Image, ImageDraw
import os
colors = {"disc": (80,190,255), "bullet": (255,200,60), "plasma": (255,90,200),
          "grenade": (110,230,90), "mortar": (255,110,60), "off": (35,35,35)}
out = os.path.dirname(os.path.abspath(__file__))
for name, c in colors.items():
    im = Image.new("RGBA", (100, 9), (0,0,0,0))
    d = ImageDraw.Draw(im)
    for i in range(15):
        x = i * 100 // 15
        d.rectangle([x, 0, x + 4, 8], fill=c + (255,))
    im.save(os.path.join(out, "ammo_" + name + ".png"))
