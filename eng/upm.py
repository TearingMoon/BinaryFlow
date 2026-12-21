"""Stage the UPM tarball from Release builds in an SDK artifacts directory."""
import hashlib
import json
from pathlib import Path
import shutil
import sys
import tarfile

root = Path(sys.argv[1])
package = root / "package"
shutil.copytree("Unity", package, dirs_exist_ok=True)
for name in ("LICENSE.md", "README.md"):
    shutil.copy(name, package)
for name in ("BinaryFlow.Runtime", "BinaryFlow.Generator"):
    shutil.copy(root / "bin" / name / "release" / (name + ".dll"), package)
for path in sorted(package.rglob("*")):
    key = path.relative_to(package).as_posix()
    meta = Path(str(path) + ".meta")
    if path.suffix == ".meta" or meta.exists() or "~" in key:
        continue
    guid = hashlib.sha256(("binaryflow/" + key).encode()).hexdigest()[:32]
    meta.write_text(f"fileFormatVersion: 2\nguid: {guid}\n" +
                    ("folderAsset: yes\n" if path.is_dir() else ""))
manifest = json.loads((package / "package.json").read_text())
with tarfile.open(root / f"{manifest['name']}-{manifest['version']}.tgz", "w:gz") as archive:
    archive.add(package, "package")
