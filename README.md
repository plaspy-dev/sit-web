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

Run `python demo/build-classic-core.py --output <new-folder>` on Windows with Python 3, the .NET SDK, the .NET Framework 4.8 targeting pack and the ASP.NET compiler. The recipe builds the shared library and uses the recovered master logic with the edition’s existing content placeholder and the archived address control. Configure the IIS test instance and MySQL with fictional values. Set the state key `SIT_WEB_STATE_KEY` and any `SIT_WEB_SESSION_KEY` required by this edition in the IIS process environment.

### Usage

Review the retained pages and their code-behind in `.`. A runnable demo needs matching inputs and a fictional MySQL instance.

### Verification

The local trial confirmed a fictional sign-in and the protected home page. Order lookup remains unverified. The contact form remains in Git. The build sets it aside because the archived address tracking interface is unavailable.

### Project structure

The retained site is in `sitcc/`.

### History

This snapshot records the changes retained for 2013-08-20.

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

Ejecuta `python demo/build-classic-core.py --output <carpeta-nueva>` en Windows con Python 3, el SDK de .NET, el paquete de destino .NET Framework 4.8 y el compilador ASP.NET. La receta compila la biblioteca compartida y vincula la lógica recuperada de la página maestra al marcador de contenido de este corte. Usa el control de domicilio archivado. Configura la instancia de prueba de IIS y MySQL con valores ficticios. Define la clave de estado `SIT_WEB_STATE_KEY` y las variables `SIT_WEB_SESSION_KEY` que use este corte dentro del entorno de IIS.

### Uso

Revisa las pantallas y su código en `.`. Para ejecutar una demo hacen falta los insumos correspondientes y una instancia ficticia de MySQL.

### Verificación

La prueba local confirmó el ingreso ficticio y la portada protegida. La búsqueda de órdenes queda sin verificar. El formulario de contacto se conserva en Git. La receta lo aparta porque falta la interfaz archivada de seguimiento del domicilio.

### Estructura del proyecto

El sitio conservado está en `sitcc/`.

### Historia

Este corte conserva los cambios registrados el 2013-08-20.

### Contribuir

Incluye el corte de Git, la página afectada y los pasos para reproducir el comportamiento con registros ficticios.

### Soporte

Reporta los problemas de compilación o de uso en los issues del repositorio. Incluye el nombre del compilador y el primer diagnóstico pertinente.

### Licencia

El código propio usa la [licencia MIT](LICENSE). Los archivos de terceros conservan sus avisos.
