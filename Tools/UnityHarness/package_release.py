"""Copy a Unity Windows runtime and verify every file, including long Windows paths."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import shutil


def extended(path):
    value = str(Path(path).resolve())
    if os.name == 'nt' and not value.startswith('\\\\?\\'):
        value = '\\\\?\\' + value
    return Path(value)


def sha256(path):
    digest = hashlib.sha256()
    with extended(path).open('rb') as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b''):
            digest.update(chunk)
    return digest.hexdigest()


def package(source, release):
    source = extended(source)
    release = Path(release).resolve()
    destination = extended(release / 'Windows-x64')
    if not (source / 'ShadowgroveSurvivors.exe').is_file():
        raise ValueError('Source must be the built Windows-x64 runtime directory')
    if source == destination or source in destination.parents:
        raise ValueError('Destination must be outside the source runtime')
    destination.mkdir(parents=True, exist_ok=True)
    files = {}
    # Prefix the enumeration/stat paths too. Prefixing open/copy alone can silently
    # omit files when Path.is_file() fails at MAX_PATH on the source build tree.
    for path in sorted(source.rglob('*')):
        if not path.is_file():
            continue
        relative = path.relative_to(source)
        target = destination / relative
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(path, target)
        expected = sha256(path)
        if sha256(target) != expected:
            raise RuntimeError('Copied file hash mismatch: ' + str(relative))
        files[relative.as_posix()] = expected
    metadata = source.parent / 'build.json'
    if metadata.is_file():
        shutil.copy2(metadata, extended(release / 'build.json'))
    manifest = {'fileCount': len(files), 'files': files}
    extended(release / 'runtime-manifest.json').write_text(
        json.dumps(manifest, indent=2), encoding='utf-8')
    return manifest


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--source', required=True, type=Path)
    parser.add_argument('--destination', required=True, type=Path)
    args = parser.parse_args()
    result = package(args.source, args.destination)
    print('Copied and SHA-256 verified', result['fileCount'], 'runtime files')
