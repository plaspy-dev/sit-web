"""Build the documented, recoverable SIT Web scope using the original site and library sources."""

from argparse import ArgumentParser
from hashlib import sha256
from io import BytesIO
import json
import os
from pathlib import Path, PurePosixPath
import shutil
import subprocess
from tempfile import TemporaryDirectory
from urllib.request import urlopen
from zipfile import ZipFile


HERE = Path(__file__).resolve().parent
ROOT = HERE.parent
SITE_PATH = 'sitbeta'
SOURCE = 'https://api.nuget.org/v3-flatcontainer'


def local_path(value):
    path = PurePosixPath(value)
    if path.is_absolute() or '..' in path.parts or '\\' in value or ':' in value:
        raise ValueError('The core manifest must use repository-relative paths.')
    return path


def write_file(root, name, content):
    file = root / local_path(name)
    file.parent.mkdir(parents=True, exist_ok=True)
    file.write_bytes(content)


def nuget(name, version, fingerprint):
    filename = f'{name}.{version}.nupkg'
    with urlopen(f'{SOURCE}/{name}/{version}/{filename}', timeout=60) as download:
        data = download.read()
    if sha256(data).hexdigest() != fingerprint:
        raise RuntimeError(f'The SHA-256 differs for {name} {version}.')
    return ZipFile(BytesIO(data))


def build_components(stage, site, spec, msbuild):
    library = stage / 'vendor' / 'componentes-web'
    shutil.copytree(ROOT / 'vendor' / 'componentes-web', library)
    references = stage / 'reference-assemblies'
    for item in spec['library-packages']:
        name, version, checksum = (item[key] for key in ('name', 'version', 'sha256'))
        with nuget(name, version, checksum) as package:
            if 'member' in item:
                member = item['member']
                content = package.read(member)
                write_file(library.parent / 'packages' / f'{name}.{version}', member, content)
                write_file(site / 'Bin', local_path(member).name, content)
                continue
            prefix = 'build/.NETFramework/v4.5/'
            for file in package.infolist():
                if not file.is_dir() and file.filename.startswith(prefix):
                    write_file(references, file.filename.removeprefix('build/'), package.read(file))
    command = [msbuild, str(library / 'Componentes.csproj'), '/nologo', '/m:1', '/nr:false', '/t:Build',
               '/p:Configuration=Release', '/p:UseSharedCompilation=false', '/p:BuildProjectReferences=false',
               '/p:DebugType=none', f'/p:TargetFrameworkRootPath={references}{os.sep}',
               f'/p:OutDir={stage / "library-output"}{os.sep}']
    subprocess.run(command, cwd=library, check=True)
    shutil.copyfile(stage / 'library-output' / 'SDG.Componentes.dll', site / 'Bin' / 'SDG.Componentes.dll')


def prepare_site(stage, msbuild):
    spec = json.loads((HERE / 'core-layout.json').read_text(encoding='utf-8'))
    committed = subprocess.run(['git', 'archive', '--format=zip', 'HEAD', SITE_PATH], cwd=ROOT,
                               check=True, stdout=subprocess.PIPE).stdout
    with ZipFile(BytesIO(committed)) as source:
        for entry in source.infolist():
            if not entry.is_dir():
                write_file(stage, entry.filename, source.read(entry))
    site = stage / SITE_PATH
    for name in spec['excluded']:
        (site / local_path(name)).unlink()
    for entry in spec['inputs']:
        name = entry['path']
        raw = (HERE / 'core-inputs' / local_path(name)).read_bytes()
        if sha256(raw).hexdigest() != entry['sha256']:
            raise RuntimeError(f'The archived input differs from its recorded SHA-256 at {name}.')
        write_file(site, name, raw)
    for group in spec['public-groups']:
        subprocess.run([shutil.which('python') or 'python', str(HERE / 'restore-packages.py'),
                        str(site / 'Bin'), group], cwd=ROOT, check=True)
    build_components(stage, site, spec, msbuild)
    return site


def main():
    command = ArgumentParser(description=__doc__)
    command.add_argument('--output', type=Path, required=True, help='New directory for the precompiled site')
    command.add_argument('--msbuild', default='MSBuild.exe', help='MSBuild.exe from Visual Studio Developer PowerShell')
    arguments = command.parse_args()
    output = arguments.output.resolve()
    if output.exists():
        command.error('Use a new output directory.')
    aspnet = Path(os.environ.get('WINDIR', r'C:\Windows')) / 'Microsoft.NET/Framework64/v4.0.30319/aspnet_compiler.exe'
    with TemporaryDirectory(prefix='sit-web-core-') as folder:
        site = prepare_site(Path(folder), arguments.msbuild)
        subprocess.run([str(aspnet), '-v', '/sit', '-p', str(site), str(output)], cwd=site, check=True)
    print(f'The site precompiled for the /sit application at {output}.')


if __name__ == '__main__':
    main()
