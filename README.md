# SIT Web · 2017-01-03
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

For the local browser check, configure the user-agent override below, then sign in and open `/sit/busquedas.aspx`. This edition can return HTTP 500 with a modern agent when the operator profile contains no forced destination. The IE8 compatibility branch opens the fictional order and queries it in disposable MySQL. The check uses Chromium with the override.

```text
Mozilla/4.0 (compatible; MSIE 8.0; Windows NT 6.1; Trident/4.0)
```

Use Windows with .NET Framework 4.8, IIS Express, Git, Python 3, Docker and Visual Studio MSBuild. The build restores the pinned public packages and compiles the recovered `SDG.Componentes` sources. It precompiles the site scope that can be exercised with a fictional account and disposable MySQL.

```powershell
python demo/build-core.py --output "$env:TEMP/sit-web-2017"
python demo/run-webforms.py --core --legacy-browser-agent
```

The first command creates a site for an IIS application at `/sit`. The walkthrough builds its own temporary copy, signs in as a fictional operator, records its test device and searches for sample document `97000005`. The expected result is order `781043`. MySQL publishes a temporary port on `127.0.0.1` and the script removes the container when the walkthrough ends.

The walkthrough sends the IE8 user-agent to exercise this edition’s compatibility route. The ordinary route reads the length of a forced redirect that can be undefined. The compatible route displays the fictional order and the protected home page. The archived application logic is preserved.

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

The recovered account library is compiled from a separate compatibility copy. When an account has no forced redirect, the copy returns an empty string to the original master page. A local MySQL trial confirmed sign-in and the protected home page with a fictional account. Order search and external integrations still require separate verification.

### Support

When reporting a build issue, include the examined commit, the command and the compiler output with fictional data.

### History

This snapshot records the changes retained for 2017-01-03.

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

Para la prueba local, configura el agente de usuario indicado abajo. Luego inicia sesión y abre `/sit/busquedas.aspx`. Esta edición puede responder HTTP 500 con un agente actual cuando el perfil del operador no tiene un destino obligatorio. La rama de compatibilidad con IE8 abre la orden ficticia y la consulta en MySQL desechable. La prueba usa Chromium con el agente indicado.

```text
Mozilla/4.0 (compatible; MSIE 8.0; Windows NT 6.1; Trident/4.0)
```

Usa Windows con .NET Framework 4.8, IIS Express, Git, Python 3, Docker y MSBuild de Visual Studio. La compilación restaura los paquetes públicos con versión fija y compila las fuentes recuperadas de `SDG.Componentes`. Precompila el alcance que se puede probar con una cuenta ficticia y MySQL desechable.

```powershell
python demo/build-core.py --output "$env:TEMP/sit-web-2017"
python demo/run-webforms.py --core --legacy-browser-agent
```

El primer comando genera un sitio para una aplicación de IIS en `/sit`. El recorrido compila su propia copia temporal, ingresa con un operador ficticio, registra su equipo de prueba y busca el documento de ejemplo `97000005`. El resultado esperado es la orden `781043`. MySQL usa un puerto temporal en `127.0.0.1` y el programa retira el contenedor al terminar.

El recorrido envía el agente de usuario de IE8 para activar la ruta de compatibilidad de esta edición. La ruta habitual lee la longitud de un destino de redirección que puede estar vacío. La ruta compatible muestra la portada protegida y la orden ficticia. Se conserva el código histórico de la aplicación.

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

La biblioteca de cuentas recuperada se compila desde una copia de compatibilidad aparte. Si la cuenta no tiene redirección forzada, la copia devuelve una cadena vacía a la página maestra original. La prueba con MySQL local confirmó el ingreso y la portada protegida con una cuenta ficticia. La búsqueda de órdenes y las integraciones externas requieren pruebas aparte.

### Soporte

Para informar un problema de compilación, indica el commit, el comando y la salida del compilador con datos ficticios.

### Historia

Este corte conserva los cambios registrados el 2017-01-03.

### Contribuir

Usa la base desechable para probar cambios e indica la pantalla o el paso de compilación que revisaste.

### Licencia

El código propio está disponible bajo la [licencia MIT](LICENSE). Las dependencias archivadas conservan su atribución en [Avisos de terceros](THIRD-PARTY-NOTICES.md).
