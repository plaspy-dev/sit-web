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
- Review the delivery and dispatch pages used to follow an equipment handoff.

### Requirements

The archived files do not identify the original .NET Framework or IIS revision.

### Build and run

The Web Forms sources are in `.`. To diagnose missing inputs, use the ASP.NET compiler from .NET Framework on a disposable copy of that directory. The historical toolchain release is unknown. The first diagnostic is expected until the archived references are present.

```powershell
aspnet_compiler -v /sit -p "<site-copy>" -f "<output-directory>"
```

### Usage

Review the retained pages and their code-behind in `.`. A runnable demo needs matching inputs and a fictional MySQL instance.

### Verification

The local documentation identifies the archived Web Forms entry point. Verification of the full application is pending for this cut.

### Project structure

- Service-order site, beta, contact-center or mobile pages · `movil/`, `sit/`.
- Pages for administration, dispatch and service operations · `administrador/`, `callcenter/`, `fabricante/`, `mensajero/`, `notificaciones/`, `propiedades/`, `sistemas/`.
- Shared server code and page controls · `App_Code/`.
- Integration references and service endpoints · `amdocs/`, `motorola/`, `webservices/`.
- Error pages, conversations and document or image output · `chat/`, `error/`, `foto/`, `imprimir/`.
- Assemblies, recovered reusable dependencies and third-party notices · `Bin/`, `vendor/`.
- Local test recipes and project documentation · `demo/`.
- Browser stylesheets and scripts · `css8/`, `js8/`.

- `THIRD-PARTY-LICENSES/` contains the original iTextSharp 5.4.4 AGPL license text.

The retained site is in the root directory.

### History

This snapshot records the changes retained for 2015-02-02.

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
- Consulta las pantallas de entrega y despacho que permiten seguir el traslado de un equipo.

### Requisitos

Los archivos conservados no identifican las revisiones originales de .NET Framework ni de IIS.

### Compilar y ejecutar

Las fuentes de Web Forms están en `.`. Para identificar referencias ausentes, ejecuta el compilador de ASP.NET de .NET Framework en una copia desechable de esa carpeta. Se desconoce la revisión original de las herramientas. El compilador informa qué referencias siguen pendientes.

```powershell
aspnet_compiler -v /sit -p "<site-copy>" -f "<output-directory>"
```

### Uso

Revisa las pantallas y su código en `.`. Para ejecutar una demo hacen falta los insumos correspondientes y una instancia ficticia de MySQL.

### Verificación

La documentación identifica el punto de entrada archivado de Web Forms. La verificación de la aplicación completa sigue pendiente para este corte.

### Estructura del proyecto

- Páginas de órdenes, beta, centro de contacto o sitio móvil · `movil/`, `sit/`.
- Páginas de administración, mensajería y operación del servicio · `administrador/`, `callcenter/`, `fabricante/`, `mensajero/`, `notificaciones/`, `propiedades/`, `sistemas/`.
- Código de servidor y controles de página compartidos · `App_Code/`.
- Referencias de integración y servicios web · `amdocs/`, `motorola/`, `webservices/`.
- Páginas de error, conversaciones y salida de documentos o imágenes · `chat/`, `error/`, `foto/`, `imprimir/`.
- Ensamblados, dependencias reutilizables recuperadas y avisos de terceros · `Bin/`, `vendor/`.
- Recetas de prueba local y documentación del proyecto · `demo/`.
- Hojas de estilo y scripts del navegador · `css8/`, `js8/`.

- `THIRD-PARTY-LICENSES/` contiene el texto original de la licencia AGPL de iTextSharp 5.4.4.

El sitio conservado está en la carpeta principal.

### Historia

Este corte conserva los cambios registrados el 2015-02-02.

### Contribuir

Incluye el corte de Git, la página afectada y los pasos para reproducir el comportamiento con registros ficticios.

### Soporte

Reporta los problemas de compilación o de uso en los issues del repositorio. Incluye el nombre del compilador y el primer diagnóstico pertinente.

### Licencia

El código propio usa la [licencia MIT](LICENSE). Los archivos de terceros conservan sus avisos.

## Login setup / Configuración de ingreso

Set `SIT_WEB_SESSION_KEY_2` in the IIS process before signing in. Use an independent session key for each installation. This edition matches the submitted password using its historical MySQL password function.

Define `SIT_WEB_SESSION_KEY_2` en el proceso de IIS antes de iniciar sesión. Usa una clave propia para cada instalación. Esta edición comprueba la contraseña que se escribe mediante la función histórica de MySQL.

## Recovered local build / Compilación local recuperada

The recovered Web Forms site is in `.`. Run `pwsh -NoProfile -File demo/Build.ps1 -Output <new-directory>` on Windows with .NET Framework 4.8 and the .NET SDK. The build recompiles the recovered shared library and uses the sample Web.config in the copy.

El sitio Web Forms recuperado se encuentra en `.`. Ejecuta `pwsh -NoProfile -File demo/Build.ps1 -Output <carpeta-nueva>` en Windows con .NET Framework 4.8 y el SDK de .NET. La compilación reconstruye la biblioteca propia cotejada y usa Web.config de ejemplo en la copia.

The build restores iTextSharp 5.4.4 from NuGet and checks the archived binary hash. Set `SIT_ITEXTSHARP_PACKAGE` to a downloaded copy of the same package for an offline build.

La compilación restaura iTextSharp 5.4.4 desde NuGet y coteja el hash del binario histórico. Para compilar sin Internet, indica en `SIT_ITEXTSHARP_PACKAGE` una copia descargada del mismo paquete.

The build compiles the 2015-02-02 Web Forms core with the original inputs matched to archived edition 62. In the temporary build, the manifest sets aside routes or integration code that require the missing archived digitization connector or access contract. The original files remain in Git and the manifest records each path and hash.

La compilación prepara el núcleo Web Forms del 2015-02-02 con los insumos originales cotejados del respaldo 62. En la copia temporal, el manifiesto aparta las rutas o el código de integración que requieren el conector de digitalización archivado o el contrato de acceso ausentes. Git conserva los archivos originales y el manifiesto registra cada ruta y huella.
