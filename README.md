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

Run `python demo/build-classic-core.py --output <new-folder>` on Windows. The recipe requires Python 3, the .NET SDK, the .NET Framework 4.8 targeting pack and the ASP.NET compiler. It builds the recovered shared library and uses the archived 5.3.5 PDF components. Configure the MySQL connection in the IIS test site and supply the state key required by the edition from its process environment.

### Usage

Review the retained pages and their code-behind in `.`. A runnable demo needs matching inputs and a fictional MySQL instance.

### Verification

The disposable MySQL trial confirmed a fictional sign-in and the protected home page. Order lookup, password changes and PDF generation still require their own tests.

### Project structure

- Shared server code and page controls · `App_Code/`.
- Error pages, conversations and document or image output · `error/`.
- Assemblies, recovered reusable dependencies and third-party notices · `vendor/`.
- Local test recipes and project documentation · `demo/`.
- Browser stylesheets and scripts · `css/`.

- `THIRD-PARTY-LICENSES/` contains the original iTextSharp AGPL license text.

The retained site is in the root directory.

### History

This snapshot records the changes retained for 2013-01-10.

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

Ejecuta `python demo/build-classic-core.py --output <carpeta-nueva>` en Windows. La receta requiere Python 3, el SDK de .NET, el paquete de destino .NET Framework 4.8 y el compilador ASP.NET. Compila la biblioteca compartida recuperada y usa los componentes PDF archivados de la versión 5.3.5. Configura la conexión MySQL del sitio de prueba de IIS y la clave de estado que solicite el corte en el entorno de su proceso.

### Uso

Revisa las pantallas y su código en `.`. Para ejecutar una demo hacen falta los insumos correspondientes y una instancia ficticia de MySQL.

### Verificación

La prueba con MySQL desechable confirmó el ingreso de una cuenta ficticia y la portada protegida. La búsqueda de órdenes, el cambio de contraseña y la generación de PDF requieren sus propias pruebas.

### Estructura del proyecto

- Código de servidor y controles de página compartidos · `App_Code/`.
- Páginas de error, conversaciones y salida de documentos o imágenes · `error/`.
- Ensamblados, dependencias reutilizables recuperadas y avisos de terceros · `vendor/`.
- Recetas de prueba local y documentación del proyecto · `demo/`.
- Hojas de estilo y scripts del navegador · `css/`.

- `THIRD-PARTY-LICENSES/` contiene el texto original de la licencia AGPL de iTextSharp.

El sitio conservado está en la carpeta principal.

### Historia

Este corte conserva los cambios registrados el 2013-01-10.

### Contribuir

Incluye el corte de Git, la página afectada y los pasos para reproducir el comportamiento con registros ficticios.

### Soporte

Reporta los problemas de compilación o de uso en los issues del repositorio. Incluye el nombre del compilador y el primer diagnóstico pertinente.

### Licencia

El código propio usa la [licencia MIT](LICENSE). Los archivos de terceros conservan sus avisos.
