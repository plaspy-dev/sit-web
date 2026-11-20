"""Restore the pinned public assemblies for an archived SIT Web edition."""

from argparse import ArgumentParser
from collections import defaultdict
import csv
from hashlib import sha256
from io import BytesIO
from pathlib import Path, PurePosixPath
import re
from urllib.request import urlopen
from zipfile import ZipFile


MANIFEST = Path(__file__).with_name('historical-assemblies.tsv')
SOURCE = 'https://api.nuget.org/v3-flatcontainer'


def manifest():
    groups = defaultdict(list)
    with MANIFEST.open(encoding='utf-8', newline='') as source:
        for row in csv.DictReader(source, delimiter='\t'):
            groups[row.pop('group')].append(row)
    return groups


def restore(assemblies, destination):
    downloaded = {}
    restored = {}
    for row in assemblies:
        package, version, member, expected = (row[key] for key in ('package', 'version', 'member', 'sha256'))
        path = PurePosixPath(member)
        if not re.fullmatch(r'[a-z0-9_.-]+', package + version) or path.is_absolute() or '..' in path.parts:
            raise ValueError('Invalid package file in the manifest.')
        if not re.fullmatch(r'[A-Za-z0-9_.-]+\.dll', path.name):
            raise ValueError('The manifest must select a single DLL path.')
        if (package, version) not in downloaded:
            with urlopen(f'{SOURCE}/{package}/{version}/{package}.{version}.nupkg', timeout=60) as source:
                downloaded[package, version] = source.read()
        with ZipFile(BytesIO(downloaded[package, version])) as archive:
            data = archive.read(member)
        if sha256(data).hexdigest() != expected:
            raise RuntimeError(f'Unexpected SHA-256 for {package} {version} {path.name}.')
        file = destination / path.name
        if (file in restored and restored[file] != data) or (file.exists() and file.read_bytes() != data):
            raise RuntimeError(f'Different assembly already selected at {file.name}.')
        restored[file] = data
    destination.mkdir(parents=True, exist_ok=True)
    for file, data in restored.items():
        file.write_bytes(data)
        print(f'{file.name}  {sha256(data).hexdigest()}')


def main():
    groups = manifest()
    arguments = ArgumentParser(description=__doc__)
    arguments.add_argument('bin', type=Path, help='Bin directory of the disposable edition')
    arguments.add_argument('group', nargs='+', choices=sorted(groups), help='version group matched to the edition')
    options = arguments.parse_args()
    if options.bin.name.casefold() != 'bin':
        arguments.error('Provide the Bin directory of a separate edition checkout.')
    restore([item for group in options.group for item in groups[group]], options.bin)


if __name__ == '__main__':
    main()
