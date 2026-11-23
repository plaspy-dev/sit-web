# SIT Web
[English](#english) · [Español](#español)


## English

Legacy ASP.NET site for workshop staff to follow equipment repairs and service orders

> [!WARNING]
> Status: Legacy

### Overview

SIT Web gives workshop staff one place to look up the record that follows each device from intake through diagnosis, repair and return.

### Features

- Open a service order and review its recorded status.
- Look up the equipment, the reported fault and the workshop’s actions.
- Use reports and printouts to review service activity.

### Requirements

Use Windows with .NET Framework 4.8, IIS Express and PowerShell 7 to build the archived Web Forms edition in the example. Its build script rebuilds the shared library and invokes the ASP.NET compiler. Use a disposable test database and fictional records.

### Getting started

The latest solution is `sitbeta.sln`. Its later service integrations still need matching archived service definitions. Use the verified Web Forms edition below for the local trial.

The test used the archived edition dated 2013-02-18. Export that commit into a separate local checkout and use a new output folder.

```powershell
git switch --detach e8ff16f51e30
$output = Join-Path $env:TEMP ('webforms-demo-' + [guid]::NewGuid().ToString('N'))
pwsh -NoProfile -File demo/Build.ps1 -Output $output
```

#### Run the verified example

With Python 3 and Docker, run the versioned example from this checkout. It exports the 18 February 2013 edition into a disposable directory, compiles it and starts IIS Express and MySQL on separate loopback ports. The check signs in to the protected order search and verifies the MySQL record.

```powershell
docker pull mysql@sha256:4bc6bc963e6d8443453676cae56536f4b8156d78bae03c0145cbe47c2aad73bb
python demo/run-webforms.py
```

To open the demo in a local browser after the check, generate a new password for the fictional operator and use `--serve`. The script shows the URL and the username `alicia_demo`. Press Ctrl+C to retire the demo.

```powershell
$env:SIT_DEMO_PASSWORD = ([guid]::NewGuid().ToString('N')).Substring(0,16)
python demo/run-webforms.py --serve
```

The test ran on 20 November 2026 with Windows 11 build 26300, PowerShell 7.6.9, .NET SDK 11.0.100, IIS Express 10.0.26013.1000 and ASP.NET Compilation Tool 4.8.10001.0.

#### Restore pinned public dependencies

Use the [assembly manifest](demo/historical-assemblies.tsv) to select the package group that matches the references of your archived edition. From the current checkout, run the example below against the `Bin` directory of a separate edition. The script retrieves only the selected members from official NuGet packages, checks each SHA-256 and stops if a different assembly already exists.

```powershell
python demo/restore-packages.py <separate-edition>/Bin html-1.4.6 ssh-2014.4.6-beta2 google-1.9.2
```

The Google Storage group `google-1.9.1` uses Storage 1.9.0.330 and its three 1.9.1 libraries. The group `google-1.9.2` uses Storage 1.9.2.370 and the matching 1.9.2 libraries. Restore one Google group per edition. The identified HTML parser is HtmlAgilityPack 1.4.6, and the matching .NET 4 SSH assembly is SSH.NET 2014.4.6-beta2.

The restore verifies these public binaries. A complete build of later editions still requires the original `Digitalizacion` contract or assembly and the matching `WSGenerarPlanoSoapClient` and `UnoeGT` definitions where referenced. The regular demo uses the verified February 2013 edition from the complete repository history.

#### Build the recoverable late edition

The regular launcher signs in the fictional operator, opens the protected search page and checks the sign-in record in MySQL. Run `python demo/run-webforms.py --core` to open the later edition, register the fictional equipment and check the returned service order.

Use Windows with .NET Framework 4.8, Visual Studio MSBuild, Git and Python 3. In Developer PowerShell, run the following command from this repository. The build restores pinned public packages from NuGet and compiles the recovered `SDG.Componentes` sources. It puts the precompiled site in a new directory for an IIS application at `/sit`.

```powershell
python demo/build-core.py --output "$env:TEMP/sit-core"
```

The build covers the sign-in form and protected home page. The recorded local trial signed in a fictional operator and registered the operator's test device in disposable MySQL. The source tree retains the external integration pages. The build leaves those pages out of its temporary copy because the original inventory, service-update and dispatch connectors could not be recovered in full. The recipe uses a sample `Web.config` with no service credentials. Run the `--core` example to check the result of the fictional service-order search.

### Usage

Sign in as the fictional operator. The regular demo reaches the protected search page. The `--core` demo checks the device record and the service order returned for the fictional document.

### Verification

On 21 November 2026, the late-edition walkthrough passed on Windows 11 Pro build 26300 with MSBuild 18.11.1.51303, the ASP.NET compiler 4.8.10001.0, IIS Express 10.0.26013.1000, Python 3.12.4 and Docker 29.9.2. The fictional user reached the protected home page and the search returned one order from MySQL 5.7.44.

Run the late Web Forms walkthrough with Windows IIS Express and Docker. The script starts a disposable MySQL server on loopback, signs in as a fictional operator, checks the device registration, and searches by fictional document number `97000005`. The result shows service order `781043` for Andrea Ejemplo.

```powershell
python demo/run-webforms.py --core
```

![Document search returning fictional service order 781043, the intake date and Andrea Ejemplo](docs/media/busqueda-documento.png)


The 18 February 2013 edition compiled from its own source. A fictional operator signed in with disposable MySQL and reached the protected order search. The form accepts a service order number. The trial covers opening the form. Submitting an order search and running external integrations require separate tests. Some archived artwork and styles are absent from this edition.

![SIT Web shows the sign-in and protected home page for a fictional operator](docs/media/ingreso-y-busqueda.gif)

![SIT Web order search after local sign-in](docs/media/busqueda-de-orden.png)

### Project structure

- Service-order site, beta, contact-center or mobile pages · `sitbeta/`.
- Local test recipes and project documentation · `demo/`.

- `THIRD-PARTY-LICENSES/` contains the original iTextSharp 5.4.4 AGPL license text.

- `docs/` contains the browser captures used in this guide. The media files show the verified fictional searches.
- `vendor/` contains the recovered `SDG.Componentes` sources. `vendor/componentes-web/componentes.csproj` builds the library used by the late-edition recipe.

`sitbeta/` contains the latest Web Forms pages and server-side handlers. `demo/` describes a fictional service-order scenario.

### History

See the [archived editions](docs/archived-editions.md#english) for dated sources that still require original components.

This repository combines the archived web editions and keeps their recorded Git dates. The main history includes the separate archived editions.

### Contributing

Keep local settings and fictional test data in a disposable copy. Report the exact edition and steps that reproduce the change.

### Support

Use the repository’s issues to report a reproducible build problem or a missing resource.

### License

The application’s own code is available under the [MIT license](LICENSE). Included third-party files retain their original notices.

## Español

Sitio ASP.NET histórico para seguir reparaciones de equipos y órdenes de servicio

> [!WARNING]
> Estado: legado

### Descripción general

SIT Web reúne la ficha que acompaña a cada equipo desde su recepción hasta el diagnóstico, la reparación y la devolución.

### Funciones

- Abre una orden de servicio y consulta su estado.
- Consulta el equipo, la falla reportada y las acciones del taller.
- Consulta la actividad de servicio en informes y documentos imprimibles.

### Requisitos

Usa Windows con .NET Framework 4.8, IIS Express y PowerShell 7 para compilar la edición Web Forms del ejemplo. El script recompila la biblioteca compartida y ejecuta el compilador de ASP.NET. Usa una base desechable y registros ficticios.

### Cómo empezar

La solución más reciente es `sitbeta.sln`. Sus integraciones posteriores aún requieren las definiciones de servicio de la época. Usa la edición Web Forms verificada de abajo para la prueba local.

La prueba usó la edición archivada del 2013-02-18. Abre ese commit en una copia local aparte y usa una carpeta nueva para la compilación.

```powershell
git switch --detach e8ff16f51e30
$output = Join-Path $env:TEMP ('webforms-demo-' + [guid]::NewGuid().ToString('N'))
pwsh -NoProfile -File demo/Build.ps1 -Output $output
```

#### Ejecutar el ejemplo verificado

Con Python 3 y Docker, ejecuta el ejemplo versionado desde esta copia. Exporta la edición del 18 de febrero de 2013 a un directorio desechable, la compila y arranca IIS Express y MySQL en puertos locales separados. La prueba entra al formulario protegido y verifica el registro en MySQL.

```powershell
docker pull mysql@sha256:4bc6bc963e6d8443453676cae56536f4b8156d78bae03c0145cbe47c2aad73bb
python demo/run-webforms.py
```

Para abrir la demo en un navegador local después de la prueba, genera una contraseña para el operador ficticio y usa `--serve`. El programa muestra la URL y la cuenta `alicia_demo`. Pulsa Ctrl+C para retirar la demo.

```powershell
$env:SIT_DEMO_PASSWORD = ([guid]::NewGuid().ToString('N')).Substring(0,16)
python demo/run-webforms.py --serve
```

La prueba se ejecutó el 20 de noviembre de 2026 con Windows 11, compilación 26300, PowerShell 7.6.9, SDK de .NET 11.0.100, IIS Express 10.0.26013.1000 y ASP.NET Compilation Tool 4.8.10001.0.

#### Restaurar dependencias públicas con versión fija

Usa el [manifiesto de ensamblados](demo/historical-assemblies.tsv) para elegir el grupo que coincida con las referencias de tu edición archivada. Desde esta copia, ejecuta el ejemplo sobre el directorio `Bin` de una edición separada. El programa descarga los miembros seleccionados de los paquetes oficiales de NuGet, verifica cada SHA-256 y se detiene si ya existe un ensamblado distinto.

```powershell
python demo/restore-packages.py <separate-edition>/Bin html-1.4.6 ssh-2014.4.6-beta2 google-1.9.2
```

El grupo `google-1.9.1` usa Storage 1.9.0.330 y sus tres bibliotecas 1.9.1. El grupo `google-1.9.2` usa Storage 1.9.2.370 y las bibliotecas 1.9.2 correspondientes. Restaura un solo grupo de Google por edición. El analizador HTML identificado es HtmlAgilityPack 1.4.6 y el ensamblado SSH para .NET 4 cotejado es SSH.NET 2014.4.6-beta2.

La restauración verifica estos binarios públicos. Compilar por completo las ediciones posteriores aún requiere el contrato o ensamblado original `Digitalizacion` y las definiciones correspondientes de `WSGenerarPlanoSoapClient` y `UnoeGT` donde estén referenciadas. La demostración ordinaria usa la edición verificada de febrero de 2013 del historial completo.

#### Compilar la edición posterior recuperable

El lanzador ordinario ingresa al operador ficticio, abre la página protegida de búsqueda y comprueba el registro de ingreso en MySQL. Ejecuta `python demo/run-webforms.py --core` para abrir la edición posterior, registrar el equipo ficticio y comprobar el resultado de la búsqueda de la orden de servicio.

Usa Windows con .NET Framework 4.8, MSBuild de Visual Studio, Git y Python 3. Ejecuta el siguiente comando desde este repositorio en Developer PowerShell. La compilación restaura paquetes públicos con versiones fijas desde NuGet y compila las fuentes recuperadas de `SDG.Componentes`. Deja el sitio precompilado en una carpeta nueva para una aplicación de IIS en `/sit`.

```powershell
python demo/build-core.py --output "$env:TEMP/sit-core"
```

La compilación cubre el formulario de ingreso y la página de inicio protegida. La prueba local inició sesión con un operador ficticio y registró su equipo de prueba en MySQL desechable. El árbol de fuentes conserva las páginas de integración externa. La compilación las aparta en su copia temporal porque los conectores originales de inventario, actualizaciones de servicio y despacho se recuperaron de forma incompleta. La receta usa un `Web.config` de ejemplo sin credenciales de servicio. Ejecuta el ejemplo con `--core` para comprobar el resultado de la búsqueda de la orden ficticia.

### Uso

Inicia sesión como operador ficticio. La demostración ordinaria abre la página protegida de búsqueda. La demostración con `--core` comprueba el registro del equipo y la orden de servicio devuelta por el documento ficticio.

### Verificación

El 21 de noviembre de 2026, la edición posterior pasó el recorrido en Windows 11 Pro compilación 26300 con MSBuild 18.11.1.51303, el compilador ASP.NET 4.8.10001.0, IIS Express 10.0.26013.1000, Python 3.12.4 y Docker 29.9.2. El usuario ficticio abrió la página protegida y la búsqueda devolvió una orden desde MySQL 5.7.44.

Ejecuta el recorrido de la edición Web Forms posterior con IIS Express de Windows y Docker. El programa inicia un MySQL desechable en la interfaz local, ingresa con un operador ficticio, comprueba el registro del equipo y busca por el documento ficticio `97000005`. El resultado muestra la orden de servicio `781043` de Andrea Ejemplo.

```powershell
python demo/run-webforms.py --core
```

![Búsqueda por documento con la orden de servicio ficticia 781043, la fecha de ingreso y Andrea Ejemplo](docs/media/busqueda-documento.png)


La edición del 18 de febrero de 2013 compiló a partir de su propio código. Un operador ficticio ingresó con MySQL desechable y llegó al formulario protegido de búsqueda. El formulario recibe el número de una orden de servicio. La prueba cubre su apertura. Ejecutar la búsqueda y las integraciones externas requiere pruebas aparte. Faltan parte de las imágenes y los estilos de la época en esta edición.

![SIT Web muestra el ingreso y la portada protegida de un operador ficticio](docs/media/ingreso-y-busqueda.gif)

![Búsqueda de órdenes de SIT Web después del ingreso local](docs/media/busqueda-de-orden.png)

### Estructura del proyecto

- Páginas de órdenes, beta, centro de contacto o sitio móvil · `sitbeta/`.
- Recetas de prueba local y documentación del proyecto · `demo/`.

- `THIRD-PARTY-LICENSES/` contiene el texto original de la licencia AGPL de iTextSharp 5.4.4.

- `docs/` contiene las capturas del navegador que acompaña esta guía. Los archivos muestran las búsquedas ficticias verificadas.
- `vendor/` reúne las fuentes recuperadas de `SDG.Componentes`. `vendor/componentes-web/componentes.csproj` compila la biblioteca para la receta de la edición posterior.

`sitbeta/` contiene las páginas Web Forms más recientes y el código del servidor. `demo/` describe un recorrido de orden de servicio con datos ficticios.

### Historia

Consulta las [ediciones de archivo](docs/archived-editions.md#español) para identificar las fuentes fechadas que requieren componentes originales.

Este repositorio reúne las ediciones web archivadas y conserva las fechas registradas en Git. El historial principal conserva las demás ediciones archivadas como antecesoras.

### Contribuir

Mantén la configuración local y los datos ficticios en una copia desechable. Indica la edición exacta y los pasos para reproducir el cambio.

### Soporte

Usa los issues del repositorio para reportar un problema de compilación reproducible o un recurso que falte.

### Licencia

El código propio de la aplicación usa la [licencia MIT](LICENSE). Los archivos de terceros conservan sus avisos originales.
