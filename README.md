# SIT Web
[English](#english) · [Español](#español)


## English

Legacy ASP.NET site for workshop staff to follow equipment repairs and service orders

> [!WARNING]
> Status: Legacy

### Overview

Each equipment record shows its progress through the workshop. This edition is dated 2014-11-13.

### Features

- Sign in as a workshop operator and open the protected homepage.
- Follow equipment details and service records from the browser.
- Revises user administration, contacts and the pending-work view.

### Requirements

The standard build starts without a serial number or activation. The historical license check remains under `ENABLE_LICENSE_CHECK`. It is disabled in the default build.

Use Windows with .NET Framework 4.8 and its 64-bit ASP.NET compiler. The reconstruction was tested with .NET SDK 11.0.100, PowerShell 7.6.9, IIS Express and MySQL 5.7.44. The original SDK and IIS Express patch versions are unknown.

### Getting started

Run this command from the checkout with a new directory outside it.

```powershell
pwsh -NoProfile -File demo/Build.ps1 -Output <new-directory>
```

The recipe rebuilds the recovered shared library and restores iTextSharp 5.4.4 by SHA-256. For an offline build, point `SIT_ITEXTSHARP_PACKAGE` at the same downloaded NuGet package. See [the third-party notices](THIRD-PARTY-NOTICES.md) for the dependency sources.

The equipment intake screen still needs its historical digitization connector. Both original intake files remain in Git. The recipe checks their hashes and moves them within its temporary output.

### Usage

In a disposable IIS Express site, open the built site's sign-in form and submit a fictional workshop account stored in local MySQL. Store its password using MySQL's historical `PASSWORD()` function. Confirm the authenticated page opens. The trial observed the account query, session cookie and HTTP 200 for protected navigation. Intake, printing and external integrations remain outside that trial.

### Project structure

- `App_Code/` — Shared C# classes used by the Web Forms pages.
- `Bin/` — Assemblies loaded by ASP.NET.
- `THIRD-PARTY-LICENSES/` — License texts for the included dependencies.
- `administrador/` — User and application administration pages.
- `amdocs/` — Archived case-service endpoint. Entry point `amdocs.asmx`.
- `callcenter/` — Call-center pages. The agenda starts at `agenda.aspx`.
- `chat/` — Chat user controls and service endpoint `chat.asmx`.
- `css6/` — Stylesheets loaded by this edition.
- `demo/` — Local build, example configuration and intake-file manifest.
- `error/` — Error pages used by the site.
- `fabricante/` — Manufacturer-facing views, including `imei.aspx`.
- `foto/` — Photo handler `foto.ashx`.
- `imprimir/` — Order and barcode rendering handlers.
- `js6/` — Browser scripts loaded by this edition.
- `motorola/` — Archived device-specific handler.
- `propiedades/` — Web Forms controls for service-record properties.
- `sit/` — Workshop-specific Web Forms controls and handlers.
- `vendor/` — Recovered source of the application’s shared library.
- `webservices/` — Archived web services. Entry point `servicios.asmx`.

### History

The reconstruction preserves the historical Git dates. The 2026 files record the dependency origins and describe the runnable scope of this edition.

### Contributing

Include the exact commit, build command and steps to reproduce the issue with fictional records.

### Support

Open a repository issue for build failures or missing dependencies. Identify the failing screen and any corresponding build errors.

### License

The application's own code uses the [MIT license](LICENSE). Included dependencies carry their own notices.

## Español

Sitio ASP.NET histórico para seguir reparaciones de equipos y órdenes de servicio

> [!WARNING]
> Estado: legado

### Descripción general

La ficha de cada equipo muestra su paso por el taller. Esta edición tiene fecha del 2014-11-13.

### Funciones

- Inicia sesión como operador del taller y abre la portada protegida.
- Consulta los detalles de un equipo y su ficha de servicio desde el navegador.
- Revisa la administración de usuarios, los contactos y la vista de tareas pendientes.

### Requisitos

La compilación normal inicia sin serial ni activación. La comprobación histórica queda bajo `ENABLE_LICENSE_CHECK` y está desactivada al compilar con la configuración normal.

Usa Windows con .NET Framework 4.8 y su compilador de ASP.NET de 64 bits. La reconstrucción se probó con el SDK de .NET 11.0.100, PowerShell 7.6.9, IIS Express y MySQL 5.7.44. Se desconocen la versión original del SDK y la revisión exacta de IIS Express.

### Cómo empezar

Ejecuta este comando desde la copia del repositorio con un directorio de salida nuevo fuera de ella.

```powershell
pwsh -NoProfile -File demo/Build.ps1 -Output <carpeta-nueva>
```

La receta recompila la biblioteca compartida recuperada y restaura iTextSharp 5.4.4 por SHA-256. Para compilar sin Internet, indica en `SIT_ITEXTSHARP_PACKAGE` una copia del mismo paquete de NuGet. Consulta los [avisos de terceros](THIRD-PARTY-NOTICES.md) para ver el origen de sus dependencias.

La pantalla de recepción de equipos aún requiere su conector de digitalización de la época. Los dos archivos originales de recepción siguen en Git. La receta verifica sus huellas y los mueve dentro de la salida temporal.

### Uso

En un sitio desechable de IIS Express, abre el formulario de ingreso compilado. Envía una cuenta ficticia del taller guardada en MySQL local. Guarda su contraseña con la función histórica `PASSWORD()` de MySQL. Comprueba que se abra la página autenticada. La prueba confirmó la consulta de la cuenta, la cookie de sesión y la navegación protegida con HTTP 200. La recepción, la impresión y las integraciones externas quedan fuera de la prueba.

### Estructura del proyecto

- `App_Code/` — Clases C# compartidas por las páginas Web Forms.
- `Bin/` — Ensamblados que carga ASP.NET.
- `THIRD-PARTY-LICENSES/` — Licencias de las dependencias incluidas.
- `administrador/` — Páginas de administración de usuarios y de la aplicación.
- `amdocs/` — Servicio archivado de casos. Entrada `amdocs.asmx`.
- `callcenter/` — Páginas del centro de atención. La agenda abre en `agenda.aspx`.
- `chat/` — Controles del chat y servicio `chat.asmx`.
- `css6/` — Hojas de estilo que carga esta edición.
- `demo/` — Compilación local, configuración de ejemplo y manifiesto de recepción.
- `error/` — Páginas de error del sitio.
- `fabricante/` — Vistas para el fabricante, entre ellas `imei.aspx`.
- `foto/` — Controlador de fotos `foto.ashx`.
- `imprimir/` — Controladores para imprimir órdenes y códigos de barras.
- `js6/` — Scripts de navegador que carga esta edición.
- `motorola/` — Controlador archivado para equipos del fabricante.
- `propiedades/` — Controles Web Forms para las propiedades de la ficha de servicio.
- `sit/` — Controles y controladores Web Forms del taller.
- `vendor/` — Fuentes recuperadas de la biblioteca compartida de la aplicación.
- `webservices/` — Servicios web archivados. Entrada `servicios.asmx`.

### Historia

La reconstrucción conserva las fechas históricas de Git. Los archivos de 2026 registran el origen de las dependencias y el alcance ejecutable de esta edición.

### Contribuir

Incluye el commit exacto, el comando de compilación y los pasos para reproducir el problema con registros ficticios.

### Soporte

Abre un issue del repositorio para informar fallos de compilación o dependencias ausentes. Indica la pantalla afectada y los errores de compilación.

### Licencia

El código propio usa la [licencia MIT](LICENSE). Las dependencias incluidas conservan sus avisos.

## Local view state / Estado de la vista local

Define `SIT_WEB_STATE_KEY` in the IIS process before opening or saving a link that carries form state. Use eight ASCII characters generated for your installation. The scripted local demo supplies its own fictional value.

Define `SIT_WEB_STATE_KEY` en el proceso de IIS antes de abrir o guardar un enlace que conserva el estado del formulario. Usa ocho caracteres ASCII generados para tu instalación. La demo automatizada usa un valor ficticio propio.
