"""Package the Unity Windows player and verify every file against the source manifest."""
import hashlib, json, sys, zipfile
from pathlib import Path
src, out = map(Path,sys.argv[1:])
def sha(stream):
    with stream:
        return hashlib.file_digest(stream,'sha256').hexdigest()
def include(p):
    return not any('DoNotShip' in s or 'BackUpThisFolder' in s for s in p.parts)
files = sorted(p for p in src.rglob('*') if p.is_file() and include(p.relative_to(src)))
manifest = {p.relative_to(src).as_posix():dict(size=p.stat().st_size, sha256=sha(p.open('rb'))) for p in files}
assert 'Type001.exe' in manifest
archive = out/'Type001-C1-FixPlusPresentation-Windows-x64.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED,compresslevel=4) as z:
    for name in manifest:
        z.write(src/name,name)
with zipfile.ZipFile(archive) as z:
    assert sorted(z.namelist()) == sorted(manifest)
    for name, record in manifest.items():
        assert z.getinfo(name).file_size == record['size'] and sha(z.open(name)) == record['sha256'],name
(out/'manifest.json').write_text(json.dumps(manifest,indent=2)+'\n')
for p in [archive,src/'Type001.exe']:
    print(sha(p.open('rb')),p.name)
print(len(files),'files verified')
