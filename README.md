# SIT Web · 14 October 2017
[English](#english) · [Español](#español)

## English

Legacy ASP.NET site for workshop staff to follow equipment repairs and service orders

> [!WARNING]
> Status: Legacy

### Overview

SIT Web helps a service desk follow equipment from intake through repair and dispatch. A service order connects the device, the work carried out and the record the staff can search for later.

### Features in this edition

- Search for a service order using a customer document number or the equipment's identifier.
- Follow the repair and dispatch pages for the order and its related parts.
- Use the administration pages to manage users, groups and catalogue records.

### Requirements and local walkthrough

Use Windows with .NET Framework 4.8, IIS Express, Git, Python 3, Docker and Visual Studio MSBuild. The build restores the pinned public packages and compiles the recovered `SDG.Componentes` sources. It precompiles the site scope that can be exercised with a fictional account and disposable MySQL.

```powershell
python demo/build-core.py --output "$env:TEMP/sit-web-2017"
python demo/run-webforms.py --core
```

The first command creates a site for an IIS application at `/sit`. The walkthrough builds its own temporary copy, signs in as a fictional operator, records its test device and searches for sample document `97000005`. The expected result is order `781043`. MySQL publishes a temporary port on `127.0.0.1` and the script removes the container when the walkthrough ends.

The inventory, dispatch and external service-update connectors require their original service contracts to build the complete application. The precompile recipe describes its temporary exclusions in `demo/core-layout.json`.

### Usage

Run the local demonstration in Getting started to open a fictional session and check the site pages described above.

### Project structure

- Assemblies, recovered reusable dependencies and third-party notices · `vendor/`.
- Local test recipes and project documentation · `demo/`.

- `THIRD-PARTY-LICENSES/` contains the original iTextSharp 5.4.4 AGPL license text.

- `sitbeta/` contains the archived Web Forms pages and their original application code. Start with `Default.aspx` and the `sit/busquedas.aspx` search page.
- `demo/` contains the build and test commands, the recorded dependency versions and the recovered inputs for this edition.
- `vendor/` contains the own component sources. `vendor/componentes-web/componentes.csproj` builds the library used by the site.

### Verification

The 21 November 2026 trial used Windows 11 Pro build 26300, MSBuild 18.11.1.51303, ASP.NET compiler 4.8.10001.0, IIS Express 10.0.26013.1000, Python 3.12.4 and Docker 29.9.2. The precompiled scope opened its protected home page and displayed the fictional search result from MySQL 5.7.44.

### Support

When reporting a build issue, include the examined commit, the command and the compiler output with fictional data.

### History

This snapshot records the changes retained for 2017-10-14.

### Contributing

Use the disposable database for changes and include a description of the affected screen or build step.

### License

The own source is available under the [MIT license](LICENSE). The archived dependencies retain their notices in [Third-party notices](THIRD-PARTY-NOTICES.md).

## Español

Sitio ASP.NET histórico para seguir reparaciones de equipos y órdenes de servicio

> [!WARNING]
> Estado: legado

### Descripción general

SIT Web ayuda a un centro de servicio a seguir un equipo desde que lo recibe hasta que lo repara y lo despacha. La orden de servicio reúne el equipo, el trabajo realizado y el registro que el personal puede consultar después.

### Funciones de esta edición

- Buscar una orden por el documento asociado al equipo o por el identificador del dispositivo.
- Consultar las pantallas de reparación y despacho y los repuestos relacionados con la orden.
- Administrar usuarios, grupos y registros del catálogo.

### Requisitos y recorrido local

Usa Windows con .NET Framework 4.8, IIS Express, Git, Python 3, Docker y MSBuild de Visual Studio. La compilación restaura los paquetes públicos con versión fija y compila las fuentes recuperadas de `SDG.Componentes`. Precompila el alcance que se puede probar con una cuenta ficticia y MySQL desechable.

```powershell
python demo/build-core.py --output "$env:TEMP/sit-web-2017"
python demo/run-webforms.py --core
```

El primer comando genera un sitio para una aplicación de IIS en `/sit`. El recorrido compila su propia copia temporal, ingresa con un operador ficticio, registra su equipo de prueba y busca el documento de ejemplo `97000005`. El resultado esperado es la orden `781043`. MySQL usa un puerto temporal en `127.0.0.1` y el programa retira el contenedor al terminar.

Los conectores de inventario, despacho y actualización de servicios externos requieren sus contratos originales para compilar la aplicación completa. La receta registra en `demo/core-layout.json` las exclusiones de su copia temporal.

### Uso

Ejecuta la demostración local de Cómo empezar para abrir una sesión ficticia y revisar las pantallas descritas arriba.

### Estructura del proyecto

- Ensamblados, dependencias reutilizables recuperadas y avisos de terceros · `vendor/`.
- Recetas de prueba local y documentación del proyecto · `demo/`.

- `THIRD-PARTY-LICENSES/` contiene el texto original de la licencia AGPL de iTextSharp 5.4.4.

- `sitbeta/` contiene las páginas Web Forms archivadas y el código original de la aplicación. Empieza por `Default.aspx` y la búsqueda en `sit/busquedas.aspx`.
- `demo/` contiene los comandos de compilación y prueba, las versiones de dependencias y los insumos recuperados para esta edición.
- `vendor/` reúne las fuentes del componente propio. `vendor/componentes-web/componentes.csproj` compila la biblioteca que usa el sitio.

### Verificación

La prueba del 21 de noviembre de 2026 usó Windows 11 Pro compilación 26300, MSBuild 18.11.1.51303, el compilador ASP.NET 4.8.10001.0, IIS Express 10.0.26013.1000, Python 3.12.4 y Docker 29.9.2. El sitio precompilado abrió su página protegida y mostró el resultado de la búsqueda ficticia desde MySQL 5.7.44.

### Soporte

Para informar un problema de compilación, indica el commit, el comando y la salida del compilador con datos ficticios.

### Historia

Este corte conserva los cambios registrados el 2017-10-14.

### Contribuir

Usa la base desechable para probar cambios e indica la pantalla o el paso de compilación que revisaste.

### Licencia

El código propio está disponible bajo la [licencia MIT](LICENSE). Las dependencias archivadas conservan su atribución en [Avisos de terceros](THIRD-PARTY-NOTICES.md).
