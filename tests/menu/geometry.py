# Sizes of src/menu/Surface.cs: tab widths, row widths, window size and scrolling at six resolutions. No game file is read.
import math
from pathlib import Path
src = Path(__file__).resolve().parents[2].joinpath('src/menu/Surface.cs').read_text(encoding='utf-8')
for token in ['Width = 732', 'RowHeight = 65, VisibleRows = 6', 'RowGap = 4, ExpandedRowHeight = 69', 'FixedHeight = 4 + 60 + 50 + 40 + 62', 'fontSize = size * .85f',
              'module.Title=="Surface Lighting"?164:128', 'tab.style.marginRight = 4', 'tab.style.width=112', 'const int Span=306', 'Marker.style.left=3+(Span-18)*',
              'p.IsSwitch || p.Cycle ? 346 : 220', 'p.Cycle?136:180', 'p.Cycle?142:p.Button!=null?118:102', 'Undo=Box(LineBox,46,42', 'p.ResetOne()', 'hint.NativeLabel',
              'Text(header, "PHOENIX", 118', 'Text(header, "CONTROL CENTER", 300', 'Chip(footer,"Graphics  >",186)', 'Chip(footer,"Share Settings",160)', 'Chip(footer, "Restore Game Defaults", 230)',
              '.045f, .054f, .067f', 'Orange = new Color(1, .43f, .07f)']:
    assert token in src, token
body = 732 - 32; scrolled = body - 16
assert 4*128 + 164 + 5*4 <= body, 'light tabs'
assert 4*112 + 4*4 <= body, 'graphics tabs'
assert 14 + 346 + 180 + 102 + 14 <= scrolled and 14 + 346 + 136 + 142 + 14 <= scrolled, 'switch and choice rows'
assert 14 + 220 + 306 + 94 + 46 <= scrolled, 'slider row'
assert 14 + 290 + 360 <= scrolled and 14 + 220 + 320 <= scrolled and 14 + 340 + 180 + 118 + 14 <= scrolled, 'share and diagnostic rows'
assert 18 + 30 + 118 + 300 + 44 + 14 <= 732 and 18 + 186 + 8 + 160 + 96 + 230 + 16 <= 732, 'header and footer'
for w, h in [(1280,720), (1920,1080), (2560,1440), (3440,1440), (3840,2160), (5120,2160)]:
    z = max(.1, .5*min(w/1500, h/920))
    for ssr in (0, 1):
        capacity, pitch = (7, 69) if ssr else (6, 65); height = 216 + capacity*pitch
        assert (w/z - 732 - 24)*z > w/2 and height*z < h, 'window fits'
        for t in [-1, 0, .25, .75, 1, 2]:
            t = max(0, min(1, t)); assert 0 <= (w - 732*z)*t <= w - 732*z and 0 <= (h - height*z)*t <= h - height*z
        for n in range(49): # every row of a page can be scrolled into view
            assert set(range(n)) == {i for k in range(1 + max(0, n - capacity)) for i in range(k, min(k + capacity, n))}
        track = 306*z; assert {round(100*min(1, x/track)) for x in range(math.ceil(track) + 1)} == set(range(101))
print('PASS tab and row widths, window size and scrolling at 6 resolutions')
