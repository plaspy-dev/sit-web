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
- Use the administration pages to review settings and the access assigned to operators.

### Requirements

The archived files do not identify the original .NET Framework or IIS revision.

### Build and run

Run `python demo/build-classic-core.py --output <new-folder>` from this Git checkout. Python 3, the .NET 4.8 targeting pack, a .NET SDK and the ASP.NET compiler on Windows are required. The recipe rebuilds the period shared library and precompiles the call-center edition for IIS under `/sit`. The application uses the MySQL connection in `Web.config`. Set `SIT_WEB_STATE_KEY` and any named `SIT_WEB_SESSION_KEY` variables in the IIS process using values created for the deployment.

### Usage

Review the retained pages and their code-behind in `.`. A runnable demo needs matching inputs and a fictional MySQL instance.

### Verification

The local test uses a fictional account and a disposable MySQL service. It confirms sign-in and the protected home page. Order lookup and all other workflows remain unverified.

### Project structure

The retained site is in `sitcc/`.

### History

This snapshot records the changes retained for 2014-02-17.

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
- Usa las pantallas de administración para revisar la configuración y los accesos de los operadores.

### Requisitos

Los archivos conservados no identifican las revisiones originales de .NET Framework ni de IIS.

### Compilar y ejecutar

Ejecuta `python demo/build-classic-core.py --output <carpeta-nueva>` en esta copia de Git. Se necesita Python 3, el paquete de destino .NET Framework 4.8, un SDK de .NET y el compilador de ASP.NET en Windows. La receta recompila la biblioteca de la época y prepara la edición del centro de atención para IIS bajo `/sit`. La aplicación usa la conexión MySQL de `Web.config`. Configura `SIT_WEB_STATE_KEY` y las variables `SIT_WEB_SESSION_KEY` que use el corte dentro del proceso de IIS con valores creados para ese entorno.

### Uso

Revisa las pantallas y su código en `.`. Para ejecutar una demo hacen falta los insumos correspondientes y una instancia ficticia de MySQL.

### Verificación

La prueba usa una cuenta ficticia y un MySQL desechable. Acredita el ingreso y la portada protegida. Queda por verificar la búsqueda de órdenes y los demás procesos de operación.

### Estructura del proyecto

El sitio conservado está en `sitcc/`.

### Historia

Este corte conserva los cambios registrados el 2014-02-17.

### Contribuir

Incluye el corte de Git, la página afectada y los pasos para reproducir el comportamiento con registros ficticios.

### Soporte

Reporta los problemas de compilación o de uso en los issues del repositorio. Incluye el nombre del compilador y el primer diagnóstico pertinente.

### Licencia

El código propio usa la [licencia MIT](LICENSE). Los archivos de terceros conservan sus avisos.
