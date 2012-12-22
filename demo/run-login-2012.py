"""Compile the verified archived edition and test its local, fictional operator."""

from argparse import ArgumentParser
from hashlib import md5
from contextlib import contextmanager
from html.parser import HTMLParser
from http.cookiejar import CookieJar
import os
from pathlib import Path
import re
from secrets import token_hex
import socket
import subprocess
from tempfile import TemporaryDirectory
import time
from urllib.parse import urlencode, urljoin, urlsplit
from urllib.request import build_opener, HTTPCookieProcessor, HTTPRedirectHandler, ProxyHandler
from xml.etree import ElementTree as ET
from zipfile import ZipFile


IMAGE = 'mysql@sha256:20575ecebe6216036d25dab5903808211f1e9ba63dc7825ac20cb975e34cfcae'
DATABASE = 'sit_web_demo'
ACCOUNT = 'alicia_demo'
IIS = Path(os.environ.get('ProgramFiles', r'C:\Program Files')) / 'IIS Express'


def local_port():
    with socket.socket() as listener:
        listener.bind(('127.0.0.1', 0))
        return listener.getsockname()[1]


def docker(*args, data=None, env=None):
    return subprocess.run(['docker', *args], input=data, env=env, check=True,
                          stdout=subprocess.PIPE, stderr=subprocess.PIPE).stdout


@contextmanager
def mysql(password):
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
        system_user = md5(ACCOUNT.encode(), usedforsecurity=False).hexdigest()[:15]
        table = f'''
CREATE TABLE usuariosweb (id BIGINT PRIMARY KEY, nombre VARCHAR(150), usuario VARCHAR(150),
    contrasena VARCHAR(150), grupo INT, marcas VARCHAR(150), estado INT NULL, ingreso DATETIME NULL);
CREATE TABLE usuarios (id BIGINT PRIMARY KEY, nombre VARCHAR(150), login VARCHAR(150),
    contrasena VARCHAR(150), grupo INT, estado INT NULL, descripcion VARCHAR(150), acceso DATETIME NOT NULL);
CREATE TABLE permisoscc (grupo INT, url VARCHAR(150), permiso INT);
INSERT INTO usuariosweb VALUES (501,'Alicia Ejemplo','{ACCOUNT}','{password}',0,'',NULL,NULL);
INSERT INTO usuarios VALUES (501,'Alicia Ejemplo','{ACCOUNT}','{password}',0,1,'',NOW());
INSERT INTO permisoscc VALUES (0,'Inicio.aspx',1);
CREATE USER 'sit_demo'@'%' IDENTIFIED BY '{password}';
GRANT SELECT, UPDATE ON {DATABASE}.* TO 'sit_demo'@'%';
CREATE USER '{system_user}'@'%' IDENTIFIED BY '{password}';
CREATE USER 'p{system_user}'@'%' IDENTIFIED BY '{password}';
GRANT SELECT (User, Password) ON mysql.user TO 'sit_demo'@'%';
SET GLOBAL log_output='TABLE';
SET GLOBAL general_log=ON;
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
def web(site, root, db_port, password):
    config = ET.parse(site / 'Web.config')
    settings = config.find('appSettings')
    if settings is None:
        settings = ET.SubElement(config.getroot(), 'appSettings')
    for key, value in (('Usuario', 'CUsuario'), ('BaseDeDatos', DATABASE),
                       ('filelogs', str(root / 'sit.log'))):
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
    config.write(site / 'Web.config', encoding='utf-8', xml_declaration=True)
    port = local_port()
    host = ET.parse(IIS / 'config/templates/PersonalWebServer/applicationhost.config')
    sites = host.find('./system.applicationHost/sites')
    for item in sites.findall('site'):
        sites.remove(item)
    app = ET.SubElement(sites, 'site', name='SitWebDemo', id='1')
    alias = '/inventarios'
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
    def __init__(self):
        super().__init__()
        self.forms = []
        self.current = None

    def handle_starttag(self, tag, attributes):
        fields = dict(attributes)
        if tag == 'form':
            self.current = (fields.get('action', ''), {})
            self.forms.append(self.current)
        elif tag == 'input' and self.current and 'name' in fields:
            self.current[1][fields['name']] = fields.get('value', '')

    def handle_endtag(self, tag):
        if tag == 'form':
            self.current = None


def login(address, process, password, query):
    origin = urlsplit(address).netloc

    class LoopbackOnly(HTTPRedirectHandler):
        def redirect_request(self, request, fp, status, message, headers, newurl):
            if urlsplit(newurl).netloc != origin or not newurl.startswith('http://'):
                raise RuntimeError('The historical app redirected outside the local test.')
            return super().redirect_request(request, fp, status, message, headers, newurl)

    cookies = CookieJar()
    client = build_opener(ProxyHandler({}), HTTPCookieProcessor(cookies), LoopbackOnly())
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
    with client.open(target, data=urlencode(fields).encode(), timeout=75) as response:
        response.read()
    with client.open(address + '/Inicio.aspx', timeout=75) as response:
        protected = (
            response.status == 200 and urlsplit(response.url).path.casefold().endswith('/inicio.aspx')
            and b'm_EContrasena' not in response.read()
        )
    names = {cookie.name.casefold() for cookie in cookies if cookie.value}
    authenticated = 'usuario' in names or {'usitf','pusitf'} <= names
    receipt = query("SELECT COUNT(*) FROM mysql.general_log WHERE user_host NOT LIKE 'root%' "
                    "AND command_type='Query' AND argument LIKE 'SELECT%usuarios%alicia_demo%';").strip()
    if not (protected and authenticated and receipt.isdigit() and int(receipt)>0):
        raise RuntimeError('The fictional operator did not reach its protected page and MySQL lookup.')
    print('SIT Web opened the protected home page and MySQL recorded the fictional account lookup.', flush=True)


def main():
    parser = ArgumentParser(description=__doc__)
    parser.add_argument('--serve', action='store_true', help='keep the verified example running until Ctrl+C')
    parser.add_argument('--repo', type=Path, default=Path(__file__).resolve().parents[1])
    options = parser.parse_args()
    password = os.environ.get('SIT_DEMO_PASSWORD', '') if options.serve else token_hex(8)
    if not re.fullmatch('[0-9a-fA-F]{16}', password):
        parser.error('For --serve, set SIT_DEMO_PASSWORD to 16 hexadecimal characters for the fictional user.')
    with TemporaryDirectory(prefix='sit-web-local-') as directory:
        root = Path(directory)
        archive = root / 'edition.zip'
        subprocess.run(['git', '-C', options.repo, 'archive', '--format=zip', '-o', archive, 'HEAD'], check=True)
        with ZipFile(archive) as contents:
            contents.extractall(root / 'edition')
        subprocess.run(['pwsh', '-NoProfile', '-File', 'demo/Build.ps1', '-Output', root / 'application'],
                       cwd=root / 'edition', check=True)
        with mysql(password) as (port, query), web(root / 'application/site', root, port, password) as (url, service):
            login(url, service, password, query)
            if options.serve:
                print(f'{url}/Default.aspx · {ACCOUNT} · Ctrl+C to stop.', flush=True)
                try:
                    service.wait()
                except KeyboardInterrupt:
                    pass


if __name__ == '__main__':
    main()
