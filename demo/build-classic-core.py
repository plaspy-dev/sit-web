"""Precompile an archived SIT Web edition with its recovered local build inputs."""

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


def child(root, name):
    relative = PurePosixPath(name)
    if not relative.parts or relative.is_absolute() or '..' in relative.parts or any(c in name for c in '\\:'):
        raise ValueError(f'Invalid build path: {name}')
    path = (root / relative).resolve()
    if not path.is_relative_to(root.resolve()):
        raise ValueError(f'Build path escapes its root: {name}')
    return path


def check(path, expected, normalize_line_endings=False):
    data = path.read_bytes()
    comparison = data.replace(b'\r\n', b'\n') if normalize_line_endings else data
    if sha256(comparison).hexdigest() != expected:
        raise RuntimeError(f'Input differs from its recorded hash: {path.name}')
    return data


def build(output, work, spec):
    site = (work / 'site').resolve()
    source_root = spec.get('source-root', '.')
    source_prefix = PurePosixPath(source_root)
    options = []
    if source_root != '.':
        child(ROOT, source_root)
        options = ['--', source_root]
    archive = subprocess.run(['git', 'archive', '--format=zip', 'HEAD', *options], cwd=ROOT,
                             check=True, stdout=subprocess.PIPE).stdout
    with ZipFile(BytesIO(archive)) as tree:
        for item in tree.infolist():
            if item.is_dir():
                continue
            relative = PurePosixPath(item.filename).relative_to(source_prefix)
            parts = relative.parts
            if parts[0].casefold() not in spec['skip-root']:
                path = child(site, relative.as_posix())
                path.parent.mkdir(parents=True, exist_ok=True)
                path.write_bytes(tree.read(item))

    for name, expected in spec['excluded']:
        path = child(site, name)
        check(path, expected, normalize_line_endings=spec.get('excluded-line-endings') == 'lf')
        destination = child(work / 'excluded', name)
        destination.parent.mkdir(parents=True, exist_ok=True)
        path.replace(destination)

    for name, expected in spec['inputs']:
        path = child(site, name)
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_bytes(check(child(HERE / 'classic-inputs', name), expected))

    if 'itextsharp-5.4.4' in spec:
        package = os.environ.get('SIT_ITEXTSHARP_PACKAGE')
        if package:
            contents = Path(package).read_bytes()
        else:
            url = 'https://api.nuget.org/v3-flatcontainer/itextsharp/5.4.4/itextsharp.5.4.4.nupkg'
            with urlopen(url, timeout=60) as response:
                contents = response.read()
        with ZipFile(BytesIO(contents)) as package:
            assembly = package.read('lib/itextsharp.dll')
        if sha256(assembly).hexdigest() != spec['itextsharp-5.4.4']:
            raise RuntimeError('The iTextSharp assembly differs from this archived edition.')
        target = child(site, 'Bin/itextsharp.dll')
        target.parent.mkdir(parents=True, exist_ok=True)
        target.write_bytes(assembly)

    project = work / 'library' / 'source'
    shutil.copytree(ROOT / 'vendor' / 'classic-componentes', project)
    references = project.parent / 'references'
    references.mkdir()
    mysql = child(site, spec['mysql-assembly'])
    shutil.copyfile(mysql, references / 'MySql.Data.dll')
    subprocess.run(['dotnet', 'build', str(project / 'SDG.Componentes.csproj'), '-c', 'Release', '-m:1',
                    '--nologo', '/p:RestoreIgnoreFailedSources=true', '/p:NuGetAudit=false'], cwd=project, check=True)
    shutil.copyfile(project / 'bin/Release/net48/SDG.Componentes.dll', mysql.parent / 'SDG.Componentes.dll')
    compiler = Path(os.environ.get('WINDIR', 'C:/Windows')) / 'Microsoft.NET/Framework64/v4.0.30319/aspnet_compiler.exe'
    subprocess.run([str(compiler), '-v', '/sit', '-p', str(site), str(output)], cwd=site, check=True)


def main():
    parser = ArgumentParser(description=__doc__)
    parser.add_argument('--output', required=True, type=Path)
    args = parser.parse_args()
    output = args.output.resolve()
    if output.exists() or output.is_relative_to(ROOT):
        parser.error('Choose a new output directory outside the Git checkout.')
    spec = json.loads((HERE / 'classic-layout.json').read_text(encoding='utf-8'))
    with TemporaryDirectory(prefix='sit-web-classic-build-') as temp:
        build(output, Path(temp), spec)
    print(f'The site precompiled at {output} for an IIS application mounted under /sit.')


if __name__ == '__main__':
    main()
