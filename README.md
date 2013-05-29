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

- Shared server code and page controls · `App_Code/`, `controles/`.
- Error pages, conversations and document or image output · `error/`.
- Assemblies, recovered reusable dependencies and third-party notices · `Bin/`, `vendor/`.
- Local test recipes and project documentation · `demo/`.
- Browser stylesheets and scripts · `css/`.

The retained site is in the root directory.

### History

This snapshot records the changes retained for 2013-05-29.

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

- Código de servidor y controles de página compartidos · `App_Code/`, `controles/`.
- Páginas de error, conversaciones y salida de documentos o imágenes · `error/`.
- Ensamblados, dependencias reutilizables recuperadas y avisos de terceros · `Bin/`, `vendor/`.
- Recetas de prueba local y documentación del proyecto · `demo/`.
- Hojas de estilo y scripts del navegador · `css/`.

El sitio conservado está en la carpeta principal.

### Historia

Este corte conserva los cambios registrados el 2013-05-29.

### Contribuir

Incluye el corte de Git, la página afectada y los pasos para reproducir el comportamiento con registros ficticios.

### Soporte

Reporta los problemas de compilación o de uso en los issues del repositorio. Incluye el nombre del compilador y el primer diagnóstico pertinente.

### Licencia

El código propio usa la [licencia MIT](LICENSE). Los archivos de terceros conservan sus avisos.

## Recovered local build / Compilación local recuperada

The recovered Web Forms site is in `.`. Run `pwsh -NoProfile -File demo/Build.ps1 -Output <new-directory>` on Windows with .NET Framework 4.8 and the .NET SDK. The build recompiles the original shared library with its own activation optional and uses the sample Web.config in the copy.

El sitio Web Forms recuperado se encuentra en `.`. Ejecuta `pwsh -NoProfile -File demo/Build.ps1 -Output <carpeta-nueva>` en Windows con .NET Framework 4.8 y el SDK de .NET. La compilación reconstruye la biblioteca propia con la activación opcional y usa Web.config de ejemplo en la copia.

The build compiles the May 2013 core with the shared library matched to this archive. The archived downloads and four report pages are retained. The temporary build excludes them because their authorization overload and shared Excel export method do not match the recovered library.

La compilación prepara el núcleo de mayo de 2013 con la biblioteca propia cotejada del respaldo. Conserva las páginas de descargas y cuatro informes. La copia temporal los aparta porque la sobrecarga de autorización y el método compartido de exportación a Excel no coinciden con la biblioteca recuperada.

## Sign-in cookie / Cookie de ingreso

Set `SIT_WEB_SESSION_KEY` in the IIS process before signing in. Use a different 16-character ASCII key for each installation. The same key is used when issuing and reading a session cookie.

Define `SIT_WEB_SESSION_KEY` en el proceso de IIS antes de iniciar sesión. Usa una clave ASCII de 16 caracteres distinta para cada instalación. Se usa la misma clave al emitir y leer una cookie de sesión.
