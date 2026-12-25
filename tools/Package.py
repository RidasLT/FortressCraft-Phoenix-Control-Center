# Packages the tested build into releases/testing/v<version>/. Refuses an existing version. Never rebuilds or publishes anything.
# Usage from the project root: python -I tools/Package.py <log folder of this version> [more documents for extra/ ...]
#   needs <log>/tests/SUMMARY.txt (tests/Run-Tests.ps1 with -GiProject).
#   STATUS.md and CHANGELOG.md come from docs/release/. The DLL must be the one that Run-Tests.ps1 built and checked.
import hashlib, re, shutil, sys, zipfile, xml.etree.ElementTree as ET
from pathlib import Path as P
root = P(__file__).resolve().parents[1]
ID = 'InferSSD.PhoenixControlCenter'
log = P(sys.argv[1]).resolve()
extra = {'tests-SUMMARY.txt': log/'tests/SUMMARY.txt', **{P(a).name: P(a).resolve() for a in sys.argv[2:]}}
def sha(b): return hashlib.sha256(b).hexdigest().upper()
def h(p): return sha(p.read_bytes())
def text(p): return p.read_text(encoding='utf-8-sig')
def need(ok, why):
    if not ok: raise SystemExit('REFUSED: ' + why)

ver = re.search(r'<Version>([\d.]+)</Version>', text(root/'src/PhoenixControlCenter.csproj')).group(1)
for d in ('stable', 'testing'): need(not (root/'releases'/d/('v'+ver)).exists(), f'version {ver} exists in releases/{d}')
cfg = ET.parse(root/'src/mod.config')
need(cfg.findtext('Id') == ID and cfg.findtext('Version') == '1' and f'[b]Version:[/b] {ver} Public Edition' in cfg.findtext('Description'), 'mod.config identity or version')
need(f'Version="{ver}"' in text(root/'src/settings/ShareCode.cs'), 'version in ShareCode.cs')

dll = root/'build/bin/PhoenixControlCenter/Release/netstandard2.1'/(ID + '.dll')
raw = dll.read_bytes()
newest = max(p.stat().st_mtime for p in (root/'src').rglob('*') if p.is_file() and p.suffix in ('.cs', '.csproj', '.config'))
need(dll.stat().st_mtime >= newest, 'a source is newer than the DLL: run tests/Run-Tests.ps1 again')
need(b'AI-Projects' not in raw and 'AI-Projects'.encode('utf-16le') not in raw, 'the DLL contains a local path')

t = text(log/'tests/SUMMARY.txt')
need('FAILURES 0' in t and not re.search(r'fail=[1-9]', t) and t.count('SUITE PASS') == 10, 'a test failed or is missing')
need(all(re.search(x + r' : (TOTAL pass=\d+ fail=0|PASS )', t) for x in ('host', 'sweep', 'share', 'menu', 'geometry', 'coexist', 'layout')), 'a test part is missing')
need('0 Warning(s)' in t and '0 Error(s)' in t, 'the build had warnings')
for f in ('STATUS.md', 'CHANGELOG.md'): need(ver in text(root/'docs/release'/f), f + ' is not about this version')

for f in extra.values(): need(f.is_file(), 'missing ' + f.name)

payload = {f'{ID}/1/mod.config': root/'src/mod.config', f'{ID}/1/plugin_{ID}.dll': dll}
out = root/'releases/testing'/('v'+ver); out.mkdir(parents=True)
z = out/f'Phoenix-Control-Center-{ver}-Public.zip'
with zipfile.ZipFile(z, 'x', zipfile.ZIP_DEFLATED) as a:
    for n, f in payload.items(): a.write(f, n)
with zipfile.ZipFile(z) as a:
    need(a.testzip() is None and a.namelist() == list(payload) and all(sha(a.read(n)) == h(f) for n, f in payload.items()), 'ZIP content')
for f in ('STATUS.md', 'CHANGELOG.md'): shutil.copyfile(root/'docs/release'/f, out/f)
(out/'extra').mkdir()
for n, f in extra.items(): shutil.copyfile(f, out/'extra'/n)
(out/'SHA256SUMS.txt').write_text(''.join(f'{h(f)}  {n}\n' for n, f in {z.name: z, **payload}.items()), encoding='ascii', newline='\n')
for n, f in {z.name: z, **payload}.items(): print(h(f), f.stat().st_size, n)
