# SIT Web
[English](#english) · [Español](#español)


## English

Legacy ASP.NET site for workshop staff to follow equipment repairs and service orders

> [!WARNING]
> Status: Legacy

### Overview

This edition was recorded on 2015-08-06. It keeps the equipment and repair details of each service order in one place for workshop operators.

### Features

- Consult service orders and their equipment details.
- Check the telephone number, select the equipment model and access photographs when preparing an order notification.
- Sign in and register the test device against a workshop account.

### Requirements

Use Windows with .NET Framework 4.8 and its ASP.NET compiler, the .NET SDK, Python 3 and Git. The test used .NET SDK 11.0.100, IIS Express and disposable MySQL 5.7.44. The exact original SDK and IIS Express patch versions are unknown.

### Getting started

Run `python demo/build-classic-core.py --output <new-directory>` in a Git checkout. The recipe verifies the recovered inputs, rebuilds the shared library of this edition and precompiles the local site under `/sit`.

### Usage

Open the sign-in page and sign in with a fictional workshop account. The protected homepage returned HTTP 200, and the local server recorded the test equipment. The archived case integrations still need original service contracts. Their source files remain in Git and the local recipe sets aside the affected files in its temporary build copy. The test covered account validation and the protected homepage.

### Project structure

- `THIRD-PARTY-LICENSES/` contains the original iTextSharp 5.4.4 AGPL license text.

- `App_Code/` — Shared C# classes used by the Web Forms pages.
- `administrador/` — User and application administration pages.
- `amdocs/` — Archived case-service endpoint. Entry point `amdocs.asmx`.
- `archivo/` — Pages and handlers for attached files.
- `callcenter/` — Call-center pages. The agenda starts at `agenda.aspx`.
- `css9/` — Stylesheets loaded by this edition.
- `demo/` — Local build, example configuration and intake-file manifest.
- `error/` — Error pages used by the site.
- `fabricante/` — Manufacturer-facing views, including `imei.aspx`.
- `js9/` — Browser scripts loaded by this edition.
- `mensajero/` — Views used to follow deliveries.
- `motorola/` — Archived device-specific handler.
- `movil/` — Pages for the mobile workflow.
- `ods/` — Service-order pages and handlers.
- `propiedades/` — Web Forms controls for service-record properties.
- `sit/` — Workshop-specific Web Forms controls and handlers.
- `vendor/` — Recovered source of the application’s shared library.
- `webservices/` — Archived web services. Entry point `servicios.asmx`.

### History

The reconstruction keeps the author and commit dates of the archived editions. The build recipe and dependency records were added in 2026.

### Contributing

Include the commit and a fictional example that reproduces the change.

### Support

Use repository issues to report a build error or a missing historical dependency.

### License

The application's own code uses the [MIT license](LICENSE). See [third-party notices](THIRD-PARTY-NOTICES.md) for the distributed build inputs.

## Español

Sitio ASP.NET histórico para seguir reparaciones de equipos y órdenes de servicio

> [!WARNING]
> Estado: legado

### Descripción general

Esta edición quedó registrada el 2015-08-06. Reúne los datos del equipo y su reparación en la ficha de cada orden de servicio del taller.

### Funciones

- Consulta órdenes de servicio y los detalles de sus equipos.
- Comprueba el teléfono, elige el modelo y accede a las fotografías al preparar la notificación de una orden.
- Inicia sesión y registra el equipo de prueba de una cuenta del taller.

### Requisitos

Usa Windows con .NET Framework 4.8 y su compilador de ASP.NET, el SDK de .NET, Python 3 y Git. La prueba usó el SDK de .NET 11.0.100, IIS Express y MySQL 5.7.44 desechable. Se desconocen la versión original del SDK y la revisión exacta de IIS Express.

### Cómo empezar

Ejecuta `python demo/build-classic-core.py --output <carpeta-nueva>` en una copia de Git. La receta verifica los insumos recuperados, recompila la biblioteca compartida de esta edición y precompila el sitio local bajo `/sit`.

### Uso

Abre el formulario de ingreso e inicia sesión con una cuenta ficticia del taller. La portada protegida devolvió HTTP 200 y el servidor local registró el equipo de prueba. Las integraciones archivadas de casos todavía necesitan sus contratos originales. Sus fuentes siguen en Git y la receta local aparta de la copia temporal los archivos afectados. La prueba cubrió la validación de la cuenta y la portada protegida.

### Estructura del proyecto

- `THIRD-PARTY-LICENSES/` contiene el texto original de la licencia AGPL de iTextSharp 5.4.4.

- `App_Code/` — Clases C# compartidas por las páginas Web Forms.
- `administrador/` — Páginas de administración de usuarios y de la aplicación.
- `amdocs/` — Servicio archivado de casos. Entrada `amdocs.asmx`.
- `archivo/` — Páginas y controladores de archivos adjuntos.
- `callcenter/` — Páginas del centro de atención. La agenda abre en `agenda.aspx`.
- `css9/` — Hojas de estilo que carga esta edición.
- `demo/` — Compilación local, configuración de ejemplo y manifiesto de recepción.
- `error/` — Páginas de error del sitio.
- `fabricante/` — Vistas para el fabricante, entre ellas `imei.aspx`.
- `js9/` — Scripts de navegador que carga esta edición.
- `mensajero/` — Vistas para el seguimiento de entregas.
- `motorola/` — Controlador archivado para equipos del fabricante.
- `movil/` — Páginas para el recorrido móvil.
- `ods/` — Páginas y controladores de órdenes de servicio.
- `propiedades/` — Controles Web Forms para las propiedades de la ficha de servicio.
- `sit/` — Controles y controladores Web Forms del taller.
- `vendor/` — Fuentes recuperadas de la biblioteca compartida de la aplicación.
- `webservices/` — Servicios web archivados. Entrada `servicios.asmx`.

### Historia

La reconstrucción conserva las fechas de autoría y confirmación de las ediciones archivadas. La receta de compilación y el registro de dependencias se agregaron en 2026.

### Contribuir

Incluye el commit y un ejemplo ficticio que permita reproducir el cambio.

### Soporte

Usa los issues del repositorio para informar fallos de compilación o dependencias históricas ausentes.

### Licencia

El código propio usa la [licencia MIT](LICENSE). Consulta los [avisos de terceros](THIRD-PARTY-NOTICES.md) para identificar los insumos de compilación incluidos.

## Local view state / Estado de la vista local

Define `SIT_WEB_STATE_KEY` in the IIS process before opening or saving a link that carries form state. Use eight ASCII characters generated for your installation. The scripted local demo supplies its own fictional value.

Define `SIT_WEB_STATE_KEY` en el proceso de IIS antes de abrir o guardar un enlace que conserva el estado del formulario. Usa ocho caracteres ASCII generados para tu instalación. La demo automatizada usa un valor ficticio propio.
