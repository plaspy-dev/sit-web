# SIT Web
[English](#english) · [Español](#español)


## English

Legacy ASP.NET site for workshop staff to follow equipment repairs and service orders

> [!WARNING]
> Status: Legacy

### Overview

SIT Web is the browser application for a technical support team. A service order is the record that follows a piece of equipment from a request for help through the work done on it. This archived edition contains the web pages and source used at that point in the project.

### Features

- Sign in as an operator before using pages that require an account.
- Look up existing records from the searches screen.
- Use service-order pages to access records of equipment received for diagnosis or repair.
- Open the warehouse and replacement-parts pages to review the records used by service staff.
- Use the administration pages to review settings and the access assigned to operators.

### Requirements

The archived files do not identify the original .NET Framework or IIS revision.

### Build and run

Run `python demo/run-classic-demo.py` with Windows, Python, PowerShell 7, .NET 8, IIS Express and Docker. Pull `mysql:5.7.44` before running the demo. The recipe precompiles the available pages, signs in with a fictional account and verifies the local device record. It starts MySQL on loopback and removes the disposable container when it finishes.

The Web Forms sources are in `.`. To diagnose missing inputs, use the ASP.NET compiler from .NET Framework on a disposable copy of that directory. The historical toolchain release is unknown. The first diagnostic is expected until the archived references are present.

```powershell
aspnet_compiler -v /sit -p "<site-copy>" -f "<output-directory>"
```

### Usage

Review the retained pages and their code-behind in `.`. A runnable demo needs matching inputs and a fictional MySQL instance.

### Verification

The local documentation identifies the archived Web Forms entry point. Verification of the full application is pending for this cut.

### Project structure

- Service-order site, beta, contact-center or mobile pages · `sit/`.
- Pages for administration, dispatch and service operations · `administrador/`, `callcenter/`, `fabricante/`, `propiedades/`.
- Shared server code and page controls · `App_Code/`.
- Integration references and service endpoints · `amdocs/`, `motorola/`, `webservices/`.
- Error pages, conversations and document or image output · `chat/`, `error/`, `foto/`, `imprimir/`.
- Assemblies, recovered reusable dependencies and third-party notices · `Bin/`, `vendor/`.
- Local test recipes and project documentation · `demo/`.
- Browser stylesheets and scripts · `css5/`, `js5/`.

- `THIRD-PARTY-LICENSES/` contains the original iTextSharp 5.4.4 AGPL license text.

The retained site is in the root directory.

### History

This snapshot records the changes retained for 2014-10-10.

### Contributing

Include the Git revision, the page involved and the steps to reproduce the behavior with fictional records.

### Support

Report build or usage problems through the repository issues. Attach the compiler name and the first relevant diagnostic.

### License

Original project code uses the [MIT license](LICENSE). Third-party files retain their notices.

## Español

Sitio ASP.NET histórico para seguir reparaciones de equipos y órdenes de servicio

> [!WARNING]
> Estado: legado

### Descripción

SIT Web es la aplicación que usa un equipo de soporte técnico desde el navegador. Una orden de servicio es el registro que acompaña un equipo desde que se solicita ayuda hasta que se completa el trabajo. Esta edición conserva las pantallas web y el código de esa etapa del proyecto.

### Funciones

- Ingresa con una cuenta de operador antes de abrir las pantallas protegidas.
- Busca registros existentes desde la pantalla de consultas.
- Accede a las órdenes de servicio que registran equipos recibidos para diagnóstico o reparación.
- Abre las pantallas de almacén y repuestos para consultar los registros que usa el personal de servicio.
- Usa las pantallas de administración para revisar la configuración y los accesos de los operadores.

### Requisitos

Los archivos conservados no identifican las revisiones originales de .NET Framework ni de IIS.

### Compilar y ejecutar

Ejecuta `python demo/run-classic-demo.py` con Windows, Python, PowerShell 7, .NET 8, IIS Express y Docker. Descarga `mysql:5.7.44` antes de iniciar la demo. La receta precompila las páginas disponibles, inicia sesión con una cuenta ficticia y comprueba el registro local del equipo. Inicia MySQL en la interfaz local y retira el contenedor desechable al terminar.

Las fuentes de Web Forms están en `.`. Para identificar referencias ausentes, ejecuta el compilador de ASP.NET de .NET Framework en una copia desechable de esa carpeta. Se desconoce la revisión original de las herramientas. El compilador informa qué referencias siguen pendientes.

```powershell
aspnet_compiler -v /sit -p "<site-copy>" -f "<output-directory>"
```

### Uso

Revisa las pantallas y su código en `.`. Para ejecutar una demo hacen falta los insumos correspondientes y una instancia ficticia de MySQL.

### Verificación

La documentación identifica el punto de entrada archivado de Web Forms. La verificación de la aplicación completa sigue pendiente para este corte.

### Estructura del proyecto

- Páginas de órdenes, beta, centro de contacto o sitio móvil · `sit/`.
- Páginas de administración, mensajería y operación del servicio · `administrador/`, `callcenter/`, `fabricante/`, `propiedades/`.
- Código de servidor y controles de página compartidos · `App_Code/`.
- Referencias de integración y servicios web · `amdocs/`, `motorola/`, `webservices/`.
- Páginas de error, conversaciones y salida de documentos o imágenes · `chat/`, `error/`, `foto/`, `imprimir/`.
- Ensamblados, dependencias reutilizables recuperadas y avisos de terceros · `Bin/`, `vendor/`.
- Recetas de prueba local y documentación del proyecto · `demo/`.
- Hojas de estilo y scripts del navegador · `css5/`, `js5/`.

- `THIRD-PARTY-LICENSES/` contiene el texto original de la licencia AGPL de iTextSharp 5.4.4.

El sitio conservado está en la carpeta principal.

### Historia

Este corte conserva los cambios registrados el 2014-10-10.

### Contribuir

Incluye el corte de Git, la página afectada y los pasos para reproducir el comportamiento con registros ficticios.

### Soporte

Reporta los problemas de compilación o de uso en los issues del repositorio. Incluye el nombre del compilador y el primer diagnóstico pertinente.

### Licencia

El código propio usa la [licencia MIT](LICENSE). Los archivos de terceros conservan sus avisos.

## Login setup / Configuración de ingreso

This edition matches the submitted password using its historical MySQL password function.

Esta edición comprueba la contraseña que se escribe mediante la función histórica de MySQL.

## Recovered local build / Compilación local recuperada

The recovered Web Forms site is in `.`. Run `pwsh -NoProfile -File demo/Build.ps1 -Output <new-directory>` on Windows with .NET Framework 4.8 and the .NET SDK. The build recompiles the original shared library with its own activation optional and uses the sample Web.config in the copy.

El sitio Web Forms recuperado se encuentra en `.`. Ejecuta `pwsh -NoProfile -File demo/Build.ps1 -Output <carpeta-nueva>` en Windows con .NET Framework 4.8 y el SDK de .NET. La compilación reconstruye la biblioteca propia con la activación opcional y usa Web.config de ejemplo en la copia.

The build restores iTextSharp 5.4.4 from NuGet and checks the archived binary hash. Set `SIT_ITEXTSHARP_PACKAGE` to a downloaded copy of the same package for an offline build.

La compilación restaura iTextSharp 5.4.4 desde NuGet y coteja el hash del binario histórico. Para compilar sin Internet, indica en `SIT_ITEXTSHARP_PACKAGE` una copia descargada del mismo paquete.

Precompile the matched 2014 Web Forms sources in Debug. The local recipe leaves the service intake page out of the temporary site while its archived digitization connector is unavailable. The two original page files remain in the history.

Precompila en Debug las fuentes de Web Forms cotejadas de 2014. La receta local aparta la pantalla de recepción de equipos de la copia temporal porque falta el conector de digitalización archivado. Los dos archivos originales de la pantalla siguen en el historial.

## Local view state / Estado de la vista local

Define `SIT_WEB_STATE_KEY` in the IIS process before opening or saving a link that carries form state. Use eight ASCII characters generated for your installation. The scripted local demo supplies its own fictional value.

Define `SIT_WEB_STATE_KEY` en el proceso de IIS antes de abrir o guardar un enlace que conserva el estado del formulario. Usa ocho caracteres ASCII generados para tu instalación. La demo automatizada usa un valor ficticio propio.
