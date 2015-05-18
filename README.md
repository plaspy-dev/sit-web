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
- Pages for administration, dispatch and service operations · `administrador/`, `callcenter/`, `fabricante/`, `mensajero/`, `propiedades/`.
- Shared server code and page controls · `App_Code/`.
- Integration references and service endpoints · `amdocs/`, `motorola/`, `webservices/`.
- Error pages, conversations and document or image output · `error/`.
- Browser stylesheets and scripts · `css9/`, `js9/`.

The retained site is in the root directory.

### History

This snapshot records the changes retained for 2015-05-18.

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
- Páginas de administración, mensajería y operación del servicio · `administrador/`, `callcenter/`, `fabricante/`, `mensajero/`, `propiedades/`.
- Código de servidor y controles de página compartidos · `App_Code/`.
- Referencias de integración y servicios web · `amdocs/`, `motorola/`, `webservices/`.
- Páginas de error, conversaciones y salida de documentos o imágenes · `error/`.
- Hojas de estilo y scripts del navegador · `css9/`, `js9/`.

El sitio conservado está en la carpeta principal.

### Historia

Este corte conserva los cambios registrados el 2015-05-18.

### Contribuir

Incluye el corte de Git, la página afectada y los pasos para reproducir el comportamiento con registros ficticios.

### Soporte

Reporta los problemas de compilación o de uso en los issues del repositorio. Incluye el nombre del compilador y el primer diagnóstico pertinente.

### Licencia

El código propio usa la [licencia MIT](LICENSE). Los archivos de terceros conservan sus avisos.

## Login setup / Configuración de ingreso

This edition matches the submitted password using its historical MySQL password function.

Esta edición comprueba la contraseña que se escribe mediante la función histórica de MySQL.
