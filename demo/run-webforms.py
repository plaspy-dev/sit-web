"""Compile the requested SIT Web edition and test its local, fictional operator."""

from argparse import ArgumentParser
from contextlib import contextmanager
from html.parser import HTMLParser
from http.cookiejar import CookieJar
import os
from pathlib import Path
import re
from secrets import token_hex
import sys
import socket
import subprocess
from tempfile import TemporaryDirectory
import time
from urllib.parse import urlencode, urljoin, urlsplit
from urllib.request import build_opener, HTTPCookieProcessor, HTTPRedirectHandler, ProxyHandler
from xml.etree import ElementTree as ET
from zipfile import ZipFile


VERIFIED_EDITION_DATES = ('1361188800', '1794957511')
IMAGE = 'mysql@sha256:4bc6bc963e6d8443453676cae56536f4b8156d78bae03c0145cbe47c2aad73bb'
DATABASE = 'sit_web_demo'
ACCOUNT = 'alicia_demo'
IIS = Path(os.environ.get('ProgramFiles', r'C:\Program Files')) / 'IIS Express'


def verified_edition(repo):
    history = subprocess.check_output(
        ['git', '-C', repo, 'log', '--branches', '--remotes', '--format=%H %at %ct', 'HEAD'],
        text=True,
    )
    matches = [
        sha
        for sha, author_date, committer_date in (line.split() for line in history.splitlines())
        if (author_date, committer_date) == VERIFIED_EDITION_DATES
    ]
    if len(matches) != 1:
        raise SystemExit(
            'Expected one verified February 2013 edition. '
            'Use a clone with its complete SIT Web history.'
        )
    return matches[0]


def local_port():
    with socket.socket() as listener:
        listener.bind(('127.0.0.1', 0))
        return listener.getsockname()[1]


def docker(*args, data=None, env=None):
    return subprocess.run(['docker', *args], input=data, env=env, check=True,
                          stdout=subprocess.PIPE, stderr=subprocess.PIPE).stdout


@contextmanager
def mysql(password, core=False):
    env = {**os.environ, 'MYSQL_ROOT_PASSWORD': token_hex(18)}
    identity = docker('run', '--rm', '-d', '--pull', 'never',
                      '--name', 'prueba-sit-web-' + token_hex(4) + '-mysql',
                      '-p', '127.0.0.1::3306', '-e', 'MYSQL_ROOT_PASSWORD',
                      '-e', f'MYSQL_DATABASE={DATABASE}', IMAGE, env=env).decode().strip()
    if not re.fullmatch('[0-9a-f]{64}', identity):
        raise RuntimeError('Docker did not return the disposable MySQL container ID.')
    sql = ('MYSQL_PWD="$MYSQL_ROOT_PASSWORD" exec mysql --protocol=TCP -h 127.0.0.1 '
           '--user=root --batch --skip-column-names "$MYSQL_DATABASE"')

    def query(text):
        return docker('exec', '-i', identity, 'sh', '-ec', sql, data=text.encode())

    try:
        for _ in range(105):
            try:
                if query('SELECT 1;').strip() == b'1':
                    break
            except subprocess.CalledProcessError:
                time.sleep(.45)
        else:
            raise RuntimeError('The disposable MySQL server did not start.')
        table = f'''
CREATE TABLE usuariosweb (id BIGINT PRIMARY KEY, nombre VARCHAR(150), usuario VARCHAR(150),
    contrasena VARCHAR(150), grupo INT, marcas VARCHAR(150), estado INT NULL, ingreso DATETIME NULL);
CREATE TABLE usuarios (id BIGINT PRIMARY KEY, nombre VARCHAR(150), login VARCHAR(150),
    contrasena VARCHAR(150), grupo INT, estado INT NULL, descripcion VARCHAR(150), acceso DATETIME NOT NULL);
CREATE TABLE permisoscc (grupo INT, url VARCHAR(150), permiso INT);
INSERT INTO usuariosweb VALUES (501,'Alicia Ejemplo','{ACCOUNT}','{password}',0,'',NULL,NULL);
INSERT INTO usuarios VALUES (501,'Alicia Ejemplo','{ACCOUNT}','{password}',0,NULL,'',NOW());
INSERT INTO permisoscc VALUES (0,'Inicio.aspx',1);
CREATE USER 'sit_demo'@'%' IDENTIFIED BY '{password}';
GRANT SELECT, UPDATE ON {DATABASE}.* TO 'sit_demo'@'%';
'''
        if core:
            table += f'''
ALTER TABLE usuarios ADD COLUMN usuario VARCHAR(150), ADD COLUMN ucambio DATETIME,
    ADD COLUMN expira DATETIME NULL, ADD COLUMN nuevo_computador INT DEFAULT 0,
    ADD COLUMN vigencia DATE DEFAULT NULL, ADD COLUMN archivo VARCHAR(160) DEFAULT '',
    ADD COLUMN estados VARCHAR(150) DEFAULT '', ADD COLUMN marcas VARCHAR(150) DEFAULT '',
    ADD COLUMN version VARCHAR(40) DEFAULT '', ADD COLUMN laboratorio INT DEFAULT 0;
UPDATE usuarios SET usuario=login, contrasena=PASSWORD('{password}'),
    ucambio=NOW(), vigencia=DATE_ADD(CURRENT_DATE, INTERVAL 1 YEAR);
UPDATE usuariosweb SET contrasena=PASSWORD('{password}');
CREATE TABLE usuariosh (usuario INT, dia INT, entrada TIME, salida TIME);
CREATE TABLE usuario_equipo (usuario BIGINT, autid VARCHAR(256), useragent VARCHAR(500),
    fecha DATETIME, ip VARCHAR(48), PRIMARY KEY (usuario, autid));
CREATE TABLE solicitud_items (id BIGINT PRIMARY KEY, ods VARCHAR(16), repuesto VARCHAR(80),
    solicitud_devolucion BIGINT, entregadopor BIGINT, entrega DATETIME, devuelto DATETIME);
CREATE TABLE clienteods (ods VARCHAR(16), documento VARCHAR(30), nombre VARCHAR(150));
CREATE TABLE fechas (id VARCHAR(16), ingreso DATETIME);
CREATE TABLE shared (id BIGINT PRIMARY KEY, nombre VARCHAR(150), nReservado INT, szReservado VARCHAR(80));
INSERT INTO clienteods VALUES ('781043','97000005','Andrea Ejemplo');
INSERT INTO fechas VALUES ('781043','2018-06-12 10:30:00');
INSERT INTO permisoscc VALUES (0,'sit/busquedas.aspx',1);
GRANT INSERT, DELETE ON {DATABASE}.usuario_equipo TO 'sit_demo'@'%';
'''
        query(table)
        binding = docker('port', identity, '3306/tcp').decode().strip()
        assigned = re.fullmatch(r'127\.0\.0\.1:(\d+)', binding)
        if assigned is None or assigned[1] == '3306':
            raise RuntimeError('Expected a separate MySQL port on loopback.')
        yield int(assigned[1]), query
    finally:
        docker('rm', '-f', identity)


@contextmanager
def web(site, root, db_port, password, core=False):
    config = ET.parse(site / 'Web.config')
    settings = config.find('appSettings')
    if settings is None:
        settings = ET.SubElement(config.getroot(), 'appSettings')
    alias = '/sit' if core else '/inventarios'
    values = [('Usuario', 'CUsuario'), ('filelogs', str(root / 'sit.log'))]
    if core:
        values.append(('app', alias.lstrip('/')))
    for key, value in values:
        for old in settings.findall('add'):
            if old.get('key') == key:
                settings.remove(old)
        ET.SubElement(settings, 'add', key=key, value=value)
    connections = config.find('connectionStrings')
    if connections is None:
        connections = ET.SubElement(config.getroot(), 'connectionStrings')
    for entry in list(connections):
        connections.remove(entry)
    ET.SubElement(connections, 'add', name='MySQLConnectionString',
                  providerName='MySql.Data.MySqlClient',
                  connectionString=f'Server=127.0.0.1;Port={db_port};Database={DATABASE};Uid=sit_demo;Pwd={password};')
    if core:
        providers = config.find('system.data')
        if providers is None:
            providers = ET.SubElement(config.getroot(), 'system.data')
        factories = ET.SubElement(providers, 'DbProviderFactories')
        ET.SubElement(factories, 'remove', invariant='MySql.Data.MySqlClient')
        ET.SubElement(factories, 'add', invariant='MySql.Data.MySqlClient', name='MySQL Data Provider',
                      description='MySQL Connector/NET', type='MySql.Data.MySqlClient.MySqlClientFactory, MySql.Data, '
                      'Version=6.9.9.0, Culture=neutral, PublicKeyToken=c5687fc88969c44d')
    assembly_namespace = '{urn:schemas-microsoft-com:asm.v1}'
    for binding in config.findall('./runtime/' + assembly_namespace + 'assemblyBinding'):
        for child in binding.iter():
            child.tag = child.tag.removeprefix(assembly_namespace)
        binding.set('xmlns', assembly_namespace[1:-1])
    config.write(site / 'Web.config', encoding='utf-8', xml_declaration=True)
    port = local_port()
    host = ET.parse(IIS / 'config/templates/PersonalWebServer/applicationhost.config')
    sites = host.find('./system.applicationHost/sites')
    for item in sites.findall('site'):
        sites.remove(item)
    app = ET.SubElement(sites, 'site', name='SitWebDemo', id='1')
    for path in ('/', alias):
        scope = ET.SubElement(app, 'application', path=path, applicationPool='Clr4IntegratedAppPool')
        ET.SubElement(scope, 'virtualDirectory', path='/', physicalPath=str(site))
    ET.SubElement(ET.SubElement(app,'bindings'), 'binding', protocol='http',
                  bindingInformation=f'127.0.0.1:{port}:127.0.0.1')
    host_config = root / 'applicationhost.config'
    host.write(host_config, encoding='utf-8', xml_declaration=True)
    env = {**os.environ, 'IIS_USER_HOME': str(root / 'IISExpress'), 'SIT_WEB_SESSION_KEY': token_hex(8)}
    address = f'http://127.0.0.1:{port}{alias}'
    with (root / 'iis.log').open('wb') as report, subprocess.Popen(
        [IIS / 'iisexpress.exe', f'/config:{host_config}', '/site:SitWebDemo', '/systray:false'],
        env=env, cwd=site, stdout=report, stderr=subprocess.STDOUT, creationflags=subprocess.CREATE_NO_WINDOW,
    ) as process:
        try:
            yield address, process
        finally:
            if process.poll() is None:
                process.terminate()
            process.wait(timeout=15)


class LoginForm(HTMLParser):
    def __init__(self, submit=None):
        super().__init__()
        self.forms = []
        self.current = None
        self.submit = submit

    def handle_starttag(self, tag, attributes):
        fields = dict(attributes)
        if tag == 'form':
            self.current = (fields.get('action', ''), {})
            self.forms.append(self.current)
        elif tag == 'input' and self.current and 'name' in fields:
            field_type = fields.get('type', 'text').casefold()
            if self.submit is not None:
                if field_type in ('submit', 'button', 'image', 'reset') and not fields['name'].casefold().endswith(self.submit):
                    return
                if field_type in ('checkbox', 'radio') and 'checked' not in fields:
                    return
            self.current[1][fields['name']] = fields.get('value', '')

    def handle_endtag(self, tag):
        if tag == 'form':
            self.current = None


def search_document(client, address):
    origin = urlsplit(address).netloc
    with client.open(address + '/sit/busquedas.aspx', timeout=30) as response:
        search = LoginForm(submit='bdocumento')
        search.feed(response.read().decode('utf-8', errors='replace'))
        action, fields = next(form for form in search.forms
                              if any(field.casefold().endswith('tdocumento') for field in form[1]))
        target = urljoin(response.url, action)
    if urlsplit(target).netloc != origin or not target.startswith('http://'):
        raise RuntimeError('The search form points outside the local test.')
    fields[next(field for field in fields if field.casefold().endswith('tdocumento'))] = '97000005'
    with client.open(target, data=urlencode(fields).encode(), timeout=35) as response:
        result = response.read().decode('utf-8', errors='replace')
        if response.status != 200 or 'Andrea Ejemplo' not in result or '781043' not in result:
            raise RuntimeError('The search did not return the fictional service order.')


def login(address, process, password, query, core=False, legacy_agent=False):
    origin = urlsplit(address).netloc

    class LoopbackOnly(HTTPRedirectHandler):
        def redirect_request(self, request, fp, status, message, headers, newurl):
            if urlsplit(newurl).netloc != origin or not newurl.startswith('http://'):
                raise RuntimeError('The historical app redirected outside the local test.')
            return super().redirect_request(request, fp, status, message, headers, newurl)

    cookies = CookieJar()
    client = build_opener(ProxyHandler({}), HTTPCookieProcessor(cookies), LoopbackOnly())
    if legacy_agent:
        client.addheaders = [('User-Agent', 'Mozilla/4.0 (compatible; MSIE 8.0; Windows NT 6.1; Trident/4.0)')]
    for _ in range(65):
        try:
            with client.open(address + '/Default.aspx', timeout=20) as response:
                page = response.read().decode('utf-8', errors='replace')
                form_url = response.url
            break
        except OSError:
            if process.poll() is not None:
                raise RuntimeError('The local IIS Express process stopped.') from None
            time.sleep(.4)
    else:
        raise RuntimeError('The local sign-in page did not become available.')
    markup = LoginForm()
    markup.feed(page)
    action, fields = next(form for form in markup.forms
                          if any(name.lower().endswith('m_econtrasena') for name in form[1]))
    fields[next(name for name in fields if name.lower().endswith('m_eusuario'))] = ACCOUNT
    fields[next(name for name in fields if name.lower().endswith('m_econtrasena'))] = password
    target = urljoin(form_url, action)
    if urlsplit(target).netloc != origin or not target.startswith('http://'):
        raise RuntimeError('The sign-in form points outside the local test.')
    with client.open(target, data=urlencode(fields).encode(), timeout=30) as response:
        content = response.read().decode('utf-8', errors='replace')
        page_passed = response.status == 200 and 'Alicia Ejemplo' in content and 'Buscar' in content
    names = {cookie.name.casefold() for cookie in cookies if cookie.value}
    if core:
        with client.open(address + '/Inicio.aspx', timeout=30) as response:
            protected = LoginForm()
            protected.feed(response.read().decode('utf-8', errors='replace'))
            shows_login = any(name.lower().endswith('m_econtrasena') for _, items in protected.forms for name in items)
            page_passed = response.status == 200 and urlsplit(response.url).path.endswith('/Inicio.aspx') and not shows_login
        receipt = query('SELECT COUNT(*) FROM usuario_equipo WHERE usuario=501;').strip()
        if not page_passed or 'usuario' not in names or receipt != b'1':
            raise RuntimeError('The late edition did not confirm the fictional session and device.')
        search_document(client, address)
        print('The late SIT Web edition reached its protected home page and registered the fictional device.', flush=True)
        print('The document search returned the fictional service order 781043.', flush=True)
        return
    receipt = query('SELECT COUNT(*) FROM usuariosweb WHERE id=501 AND ingreso IS NOT NULL;').strip()
    if not page_passed or not {'usitf','pusitf'} <= names or receipt != b'1':
        raise RuntimeError('The fictional session or its MySQL record was not verified.')
    print('SIT Web reached its protected order search and recorded the fictional sign-in in MySQL.', flush=True)


def main():
    parser = ArgumentParser(description=__doc__)
    parser.add_argument('--serve', action='store_true', help='keep the verified example running until Ctrl+C')
    parser.add_argument('--core', action='store_true', help='verify the recoverable late edition at /sit')
    parser.add_argument('--legacy-browser-agent', action='store_true', help='exercise the app compatibility route used by the early 2017 editions')
    parser.add_argument('--msbuild', default='MSBuild.exe', help='MSBuild.exe from Visual Studio Developer PowerShell')
    parser.add_argument('--repo', type=Path, default=Path(__file__).resolve().parents[1])
    options = parser.parse_args()
    password = os.environ.get('SIT_DEMO_PASSWORD', '') if options.serve else token_hex(8)
    if not re.fullmatch('[0-9a-fA-F]{16}', password):
        parser.error('For --serve, set SIT_DEMO_PASSWORD to 16 hexadecimal characters for the fictional user.')
    with TemporaryDirectory(prefix='sit-web-local-') as directory:
        root = Path(directory)
        if options.core:
            site = root / 'application'
            subprocess.run([sys.executable, 'demo/build-core.py', '--output', site, '--msbuild', options.msbuild],
                           cwd=options.repo, check=True)
        else:
            archive = root / 'edition.zip'
            subprocess.run(['git', '-C', options.repo, 'archive', '--format=zip', '-o', archive, verified_edition(options.repo)], check=True)
            with ZipFile(archive) as contents:
                contents.extractall(root / 'edition')
            subprocess.run(['pwsh', '-NoProfile', '-File', 'demo/Build.ps1', '-Output', root / 'application'],
                           cwd=root / 'edition', check=True)
            site = root / 'application' / 'site'
        with (mysql(password, options.core) as (port, query),
              web(site, root, port, password, options.core) as (url, service)):
            login(url, service, password, query, options.core, options.legacy_browser_agent)
            if options.serve:
                print(f'{url}/Default.aspx · {ACCOUNT} · Ctrl+C to stop.', flush=True)
                try:
                    service.wait()
                except KeyboardInterrupt:
                    pass


if __name__ == '__main__':
    main()
