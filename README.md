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

The standard build starts without a serial number or activation. The historical license check remains under `ENABLE_LICENSE_CHECK`. It is disabled in the default build.

The build uses the ASP.NET compiler supplied with .NET Framework 4.8. Run the included PowerShell script on Windows and configure local IIS Express for execution. The archived Connector/NET assembly in the tree is the reference for the database client.

### Build and run

Open PowerShell 7 from the repository and choose a new output directory outside the checkout.

```powershell
pwsh -NoProfile -File demo/Build.ps1 -Output <output-directory>
```

### Usage

Build this cut first. Configure the local IIS application with fictional equipment and operator records before exercising a protected page.

### Verification

The local test built this edition and checked sign-in with a fictional operator. Other workflows require their own tests.

### Project structure

- Service-order site, beta, contact-center or mobile pages · `sit/`.
- Pages for administration, dispatch and service operations · `administrador/`, `callcenter/`, `propiedades/`.
- Shared server code and page controls · `App_Code/`.
- Integration references and service endpoints · `amdocs/`, `App_WebReferences/`, `webservices/`.
- Error pages, conversations and document or image output · `chat/`, `error/`, `imprimir/`.
- Assemblies, recovered reusable dependencies and third-party notices · `Bin/`, `vendor/`.
- Local test recipes and project documentation · `demo/`.
- Browser stylesheets and scripts · `css/`, `js/`.

- `THIRD-PARTY-LICENSES/` contains the original iTextSharp 5.4.4 AGPL license text.

The retained site is in the root directory.

### History

This snapshot records the changes retained for 2014-02-19.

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

La compilación normal inicia sin serial ni activación. La comprobación histórica queda bajo `ENABLE_LICENSE_CHECK` y está desactivada al compilar con la configuración normal.

La compilación usa el compilador ASP.NET de .NET Framework 4.8. Ejecuta en Windows el script PowerShell incluido y configura IIS Express en local para iniciar el sitio. El ensamblado Connector/NET archivado en este árbol determina el cliente de la base de datos.

### Compilar y ejecutar

Abre PowerShell 7 desde el repositorio y elige una carpeta de salida nueva fuera de la copia de Git.

```powershell
pwsh -NoProfile -File demo/Build.ps1 -Output <carpeta-nueva>
```

### Uso

Compila este corte primero. Configura la aplicación local de IIS con equipos y operadores ficticios antes de abrir una pantalla protegida.

### Verificación

La prueba local compiló esta edición y comprobó el ingreso con una cuenta ficticia. Los demás recorridos requieren sus propias pruebas.

### Estructura del proyecto

- Páginas de órdenes, beta, centro de contacto o sitio móvil · `sit/`.
- Páginas de administración, mensajería y operación del servicio · `administrador/`, `callcenter/`, `propiedades/`.
- Código de servidor y controles de página compartidos · `App_Code/`.
- Referencias de integración y servicios web · `amdocs/`, `App_WebReferences/`, `webservices/`.
- Páginas de error, conversaciones y salida de documentos o imágenes · `chat/`, `error/`, `imprimir/`.
- Ensamblados, dependencias reutilizables recuperadas y avisos de terceros · `Bin/`, `vendor/`.
- Recetas de prueba local y documentación del proyecto · `demo/`.
- Hojas de estilo y scripts del navegador · `css/`, `js/`.

- `THIRD-PARTY-LICENSES/` contiene el texto original de la licencia AGPL de iTextSharp 5.4.4.

El sitio conservado está en la carpeta principal.

### Historia

Este corte conserva los cambios registrados el 2014-02-19.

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

## Local view state / Estado de la vista local

Define `SIT_WEB_STATE_KEY` in the IIS process before opening or saving a link that carries form state. Use eight ASCII characters generated for your installation. The scripted local demo supplies its own fictional value.

Define `SIT_WEB_STATE_KEY` en el proceso de IIS antes de abrir o guardar un enlace que conserva el estado del formulario. Usa ocho caracteres ASCII generados para tu instalación. La demo automatizada usa un valor ficticio propio.
