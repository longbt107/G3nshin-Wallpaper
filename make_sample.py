"""Generate the original Snowfall loop; requires Pillow, numpy and ffmpeg on PATH."""
from pathlib import Path
import math
import os
import random
import subprocess
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

dst = Path(__file__).resolve().parent / 'assets'
dst.mkdir(exist_ok=True)
rng = random.Random(287)
w, h = 1280, 720
t = np.linspace(0, 1, h)[:,None,None]
sky = (1-t)*np.array([16,30,64]) + t*np.array([117,157,174])
base = Image.fromarray(np.broadcast_to(sky,(h,w,3)).astype('uint8'))
draw = ImageDraw.Draw(base)
for _ in range(180):
    x,y = rng.randrange(w),rng.randrange(430)
    draw.point((x,y),fill=(161,187,196))
draw.ellipse((925,105,1003,183), fill=(250,233,204))
for level, shade in enumerate([(80,106,142),(57,84,117),(33,63,86),(16,42,60)]):
    line=[]
    for x in range(-4,w+8,4):
        y=int(345+level*80+38*math.sin(x/142+level*1.9)+24*math.sin(x/74+level)+8*math.sin(x/29))
        line.append((x,y))
    draw.polygon(line+[(w,h),(0,h)],fill=shade)
    if level>=2:
        for x,y in line[::2]:
            length=rng.randint(6,32)*(level-1)
            draw.polygon([(x,y-length),(x-length*.16,y+1),(x+length*.16,y+1)],fill=shade)
flakes=[(rng.randrange(w),rng.randrange(h),rng.randrange(1,4),rng.random()) for _ in range(140)]
fps,frames=60,360
cmd=[os.environ.get('FFMPEG','ffmpeg'),'-loglevel','error','-y','-f','rawvideo','-pix_fmt','rgb24','-s','1280x720','-r',str(fps),'-i','-','-an','-c:v','libx264','-preset','veryfast','-crf','19','-pix_fmt','yuv420p','-movflags','+faststart',str(dst/'Snowfall.mp4')]
with subprocess.Popen(cmd,stdin=subprocess.PIPE) as enc:
    for i in range(frames):
        frame=base.copy()
        overlay=ImageDraw.Draw(frame,'RGBA')
        for x,y,r,phase in flakes:
            life=(phase+i/frames)%1
            xx=x+(14+7*r)*life+5*math.sin(math.tau*(life+phase))
            yy=y-75+(62+30*r)*life
            alpha=int((50+r*23)*min(1,life*8,(1-life)*8))
            overlay.ellipse((xx,yy,xx+r,yy+r),fill=(238,246,255,alpha))
        if i==0:frame.resize((480,270),Image.Resampling.LANCZOS).save(dst/'Snowfall.jpg',quality=91)
        enc.stdin.write(frame.tobytes())
    enc.stdin.close()
    if enc.wait():raise SystemExit('ffmpeg failed')

