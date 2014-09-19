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

Run `python demo/build-classic-core.py --output <new-folder>` in a Git checkout on Windows. The recipe requires Python 3, the .NET SDK, the .NET Framework 4.8 targeting pack and the ASP.NET compiler. It rebuilds the recovered shared library and restores iTextSharp 5.4.4 from NuGet. To use a previously downloaded package, set `SIT_ITEXTSHARP_PACKAGE` to its path. Configure the MySQL connection for your IIS test site and set `SIT_WEB_STATE_KEY` and any `SIT_WEB_SESSION_KEY` variables used by the edition in the IIS environment.

### Usage

Review the retained pages and their code-behind in `.`. A runnable demo needs matching inputs and a fictional MySQL instance.

### Verification

The local trial opened the protected home page and recorded sign-in queries from a fictional shop account in disposable MySQL. The build keeps the original intake page in Git and sets it aside in the temporary site because the document-scanning connector is unavailable. Its intake workflow still requires that dependency.

### Project structure

- Service-order site, beta, contact-center or mobile pages · `sit/`.
- Pages for administration, dispatch and service operations · `administrador/`, `callcenter/`, `fabricante/`.
- Shared server code and page controls · `App_Code/`.
- Integration references and service endpoints · `amdocs/`, `webservices/`.
- Error pages, conversations and document or image output · `chat/`, `error/`.
- Assemblies, recovered reusable dependencies and third-party notices · `vendor/`.
- Local test recipes and project documentation · `demo/`.
- Browser stylesheets and scripts · `css/`, `css5/`, `js5/`.

- `THIRD-PARTY-LICENSES/` contains the original iTextSharp 5.4.4 AGPL license text.

The retained site is in the root directory.

### History

This snapshot records the changes retained for 2014-09-19.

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

Ejecuta `python demo/build-classic-core.py --output <carpeta-nueva>` en una copia Git en Windows. La receta requiere Python 3, el SDK de .NET, el paquete de destino .NET Framework 4.8 y el compilador ASP.NET. Recompila la biblioteca compartida recuperada y restaura iTextSharp 5.4.4 desde NuGet. Para usar un paquete previamente descargado, indica su ruta en `SIT_ITEXTSHARP_PACKAGE`. Configura la conexión MySQL del sitio de prueba y define `SIT_WEB_STATE_KEY` y las variables `SIT_WEB_SESSION_KEY` que use esta edición dentro del entorno de IIS.

### Uso

Revisa las pantallas y su código en `.`. Para ejecutar una demo hacen falta los insumos correspondientes y una instancia ficticia de MySQL.

### Verificación

La prueba local abrió la portada protegida y registró consultas de ingreso de una cuenta ficticia del taller en MySQL desechable. La receta conserva la pantalla de recepción original en Git y la aparta del sitio temporal porque falta el conector de digitalización. Ese recorrido de recepción requiere la dependencia archivada.

### Estructura del proyecto

- Páginas de órdenes, beta, centro de contacto o sitio móvil · `sit/`.
- Páginas de administración, mensajería y operación del servicio · `administrador/`, `callcenter/`, `fabricante/`.
- Código de servidor y controles de página compartidos · `App_Code/`.
- Referencias de integración y servicios web · `amdocs/`, `webservices/`.
- Páginas de error, conversaciones y salida de documentos o imágenes · `chat/`, `error/`.
- Ensamblados, dependencias reutilizables recuperadas y avisos de terceros · `vendor/`.
- Recetas de prueba local y documentación del proyecto · `demo/`.
- Hojas de estilo y scripts del navegador · `css/`, `css5/`, `js5/`.

- `THIRD-PARTY-LICENSES/` contiene el texto original de la licencia AGPL de iTextSharp 5.4.4.

El sitio conservado está en la carpeta principal.

### Historia

Este corte conserva los cambios registrados el 2014-09-19.

### Contribuir

Incluye el corte de Git, la página afectada y los pasos para reproducir el comportamiento con registros ficticios.

### Soporte

Reporta los problemas de compilación o de uso en los issues del repositorio. Incluye el nombre del compilador y el primer diagnóstico pertinente.

### Licencia

El código propio usa la [licencia MIT](LICENSE). Los archivos de terceros conservan sus avisos.

## Login setup / Configuración de ingreso

This edition matches the submitted password using its historical MySQL password function.

Esta edición comprueba la contraseña que se escribe mediante la función histórica de MySQL.
