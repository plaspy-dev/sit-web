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

The build uses the ASP.NET compiler supplied with .NET Framework 4.8. Run the included PowerShell script on Windows and configure local IIS Express for execution. The archived Connector/NET assembly in the tree is the reference for the database client.

### Build and run

Open PowerShell 7 from the repository and choose a new output directory outside the checkout.

```powershell
pwsh -NoProfile -File demo/Build.ps1 -Output <output-directory>
```

### Usage

Build this cut first. Configure the local IIS application with fictional equipment and operator records before exercising a protected page.

### Verification

The December 2012 sign-in checks an account against the historic MySQL user table before looking up the operator in the application. Load its official MySQL image with `docker pull mysql@sha256:20575ecebe6216036d25dab5903808211f1e9ba63dc7825ac20cb975e34cfcae`. Run `python demo/run-login-2012.py` from this checkout on Windows with Python, PowerShell, IIS Express and Docker. It builds the site, creates a disposable MySQL instance and a fictional operator, and verifies the account lookup and the protected `Inicio.aspx` page.

The local test built this edition and checked sign-in with a fictional operator. Other workflows require their own tests.

### Project structure

- Shared server code and page controls · `App_Code/`.
- Error pages, conversations and document or image output · `error/`.
- Assemblies, recovered reusable dependencies and third-party notices · `Bin/`, `vendor/`.
- Local test recipes and project documentation · `demo/`.
- Browser stylesheets and scripts · `css/`.

The retained site is in the root directory.

### History

This snapshot records the changes retained for 2012-12-22.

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

La compilación usa el compilador ASP.NET de .NET Framework 4.8. Ejecuta en Windows el script PowerShell incluido y configura IIS Express en local para iniciar el sitio. El ensamblado Connector/NET archivado en este árbol determina el cliente de la base de datos.

### Compilar y ejecutar

Abre PowerShell 7 desde el repositorio y elige una carpeta de salida nueva fuera de la copia de Git.

```powershell
pwsh -NoProfile -File demo/Build.ps1 -Output <carpeta-nueva>
```

### Uso

Compila este corte primero. Configura la aplicación local de IIS con equipos y operadores ficticios antes de abrir una pantalla protegida.

### Verificación

El ingreso de diciembre de 2012 valida una cuenta en la tabla histórica de usuarios de MySQL antes de buscar al operador en la aplicación. Carga su imagen oficial con `docker pull mysql@sha256:20575ecebe6216036d25dab5903808211f1e9ba63dc7825ac20cb975e34cfcae`. Ejecuta `python demo/run-login-2012.py` desde esta copia en Windows con Python, PowerShell, IIS Express y Docker. Compila el sitio, crea un MySQL desechable con un operador ficticio y verifica la consulta de la cuenta y el acceso a la portada protegida `Inicio.aspx`.

La prueba local compiló esta edición y comprobó el ingreso con una cuenta ficticia. Los demás recorridos requieren sus propias pruebas.

### Estructura del proyecto

- Código de servidor y controles de página compartidos · `App_Code/`.
- Páginas de error, conversaciones y salida de documentos o imágenes · `error/`.
- Ensamblados, dependencias reutilizables recuperadas y avisos de terceros · `Bin/`, `vendor/`.
- Recetas de prueba local y documentación del proyecto · `demo/`.
- Hojas de estilo y scripts del navegador · `css/`.

El sitio conservado está en la carpeta principal.

### Historia

Este corte conserva los cambios registrados el 2012-12-22.

### Contribuir

Incluye el corte de Git, la página afectada y los pasos para reproducir el comportamiento con registros ficticios.

### Soporte

Reporta los problemas de compilación o de uso en los issues del repositorio. Incluye el nombre del compilador y el primer diagnóstico pertinente.

### Licencia

El código propio usa la [licencia MIT](LICENSE). Los archivos de terceros conservan sus avisos.

## Recovered local build / Compilación local recuperada

The recovered Web Forms site is in `.`. Run `pwsh -NoProfile -File demo/Build.ps1 -Output <new-directory>` on Windows with .NET Framework 4.8 and the .NET SDK. The build recompiles the original shared library with its own activation optional and uses the sample Web.config in the copy.

El sitio Web Forms recuperado se encuentra en `.`. Ejecuta `pwsh -NoProfile -File demo/Build.ps1 -Output <carpeta-nueva>` en Windows con .NET Framework 4.8 y el SDK de .NET. La compilación reconstruye la biblioteca propia con la activación opcional y usa Web.config de ejemplo en la copia.

The December 2012 site restores its account class, master pages and MySQL connector from the matching archive. The sign-in and password form compare the value received from the operator through the original query.

El sitio de diciembre de 2012 recupera la clase de cuenta, las páginas maestras y el conector MySQL del respaldo cotejado. El ingreso y el formulario de contraseña comparan con la consulta original el valor que recibe del operador.
