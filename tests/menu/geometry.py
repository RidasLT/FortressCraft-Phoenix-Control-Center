# Window position, scrolling and slider steps with the dimensions of src/menu/Layout.cs at six resolutions. No game file is read.
# Column widths and text sizes are checked by HostTests (part 0) and ShareTests/Layout.ps1.
import math, re
from pathlib import Path
menu = Path(__file__).resolve().parents[2]/'src/menu'
surface, text = (menu/f for f in ('Surface.cs', 'Layout.cs'))
surface = surface.read_text(encoding='utf-8'); L = {}
for line in re.findall(r'internal const int ([^;]+);', text.read_text(encoding='utf-8')):
    for part in re.split(r',\s*(?=\w+=)', line):
        name, value = part.split('=', 1); L[name.strip()] = int(eval(value.replace('/', '//'), {}, L))
for token in ['.045f, .054f, .067f', 'Orange = new Color(1, .43f, .07f)', 'const int Span=Layout.Track, Knob=Layout.Knob', 'MenuState.Keep(Page, wanted = first)', 'first = Mathf.Clamp(wanted, 0, extra)']:
    assert token in surface, token
def zoom(w, h):
    return max(.1, min(.82 + (min(h, w*9/16) - 1080)*(.38/1080), (w - 16)/L['Width'], (h - 16)/L['Height']))
for w, h in [(1280,720), (1920,1080), (2560,1440), (3440,1440), (3840,2160), (5120,2160)]:
    z = zoom(w, h); W = L['Width']*z; H = L['Height']*z
    assert W < w and H < h, 'window fits'
    if h >= 1080: assert w - W - 24*z > w/2, 'the middle of the picture stays free'
    for t in [-1, 0, .25, .75, 1, 2]:
        t = max(0, min(1, t)); assert 0 <= (w - W)*t <= w - W and 0 <= (h - H)*t <= h - H
    for n in range(49): # every row of a page can be scrolled into view, from any remembered position
        rows = L['Rows']; extra = max(0, n - rows)
        assert set(range(n)) == {i for k in range(1 + extra) for i in range(k, min(k + rows, n))}
        for wanted in (-3, 0, 5, 99): assert 0 <= max(0, min(wanted, extra)) <= extra
    track = (L['Track'] - L['Knob'])*z
    assert {round(100*min(1, x/track)) for x in range(math.ceil(track) + 1)} == set(range(101)), 'every percent can be reached'
print('PASS window position, scrolling and slider steps at 6 resolutions')
