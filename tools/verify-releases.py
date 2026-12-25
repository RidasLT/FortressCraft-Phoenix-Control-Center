# Read-only release check. Usage from the project root: python -I tools/verify-releases.py
# Each version folder holds one ZIP, SHA256SUMS.txt, CHANGELOG.md and STATUS.md, plus optional documents in extra/.
import hashlib, sys, zipfile
from pathlib import Path as P
root = P(__file__).resolve().parents[1]; ID = 'InferSSD.PhoenixControlCenter'
fails = 0
def check(ok, what):
    global fails; fails += not ok; print('PASS' if ok else 'FAIL', what)
def sha(b): return hashlib.sha256(b).hexdigest().upper()
seen = {}
for d in sorted(p for k in ('stable', 'testing') for p in (root/'releases'/k).glob('v*') if p.is_dir()):
    name = d.relative_to(root).as_posix(); files = {p.name for p in d.iterdir()}; zips = list(d.glob('*.zip'))
    check(len(zips) == 1 and files - {'extra'} == {zips[0].name, 'SHA256SUMS.txt', 'CHANGELOG.md', 'STATUS.md'}, name + ' files')
    sums = dict(reversed(l.split('  ', 1)) for l in (d/'SHA256SUMS.txt').read_text('ascii').splitlines())
    check(sums.pop(zips[0].name, '') == sha(zips[0].read_bytes()), name + ' ZIP hash')
    with zipfile.ZipFile(zips[0]) as z:
        check(z.testzip() is None and set(z.namelist()) == set(sums), name + ' ZIP content list')
        for n, h in sums.items(): check(sha(z.read(n)) == h and n.startswith(ID + '/1/') and '..' not in n, name + ' ' + n)
    v = d.name; h = sha(zips[0].read_bytes()); check(seen.setdefault(v, h) == h, v + ' is the same package in testing and stable')
for p in root.rglob('*.zip'):
    r = p.relative_to(root).parts
    if r[0] not in ('releases', 'backups', 'archive'): check(False, 'package outside releases: ' + p.as_posix())
print(f'TOTAL failures={fails}'); sys.exit(bool(fails))
