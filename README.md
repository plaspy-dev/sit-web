# SIT Web
[English](#english) · [Español](#español)


## English

Legacy ASP.NET site for workshop staff to follow equipment repairs and service orders

> [!WARNING]
> Status: Legacy

### Overview

SIT Web gives workshop staff one place to look up the record that follows each device from intake through diagnosis, repair and return.

### Features

- Open a service order and review its recorded status.
- Look up the equipment, the reported fault and the workshop’s actions.
- Use reports and printouts to review service activity.

### Requirements

Use Windows with .NET Framework 4.8, IIS Express and PowerShell 7 to build the archived Web Forms edition in the example. Its build script rebuilds the shared library and invokes the ASP.NET compiler. Use a disposable test database and fictional records.

### Getting started

The latest solution is `sitbeta.sln`. Its later service integrations still need matching archived service definitions. Use the verified Web Forms edition below for the local trial.

The test used the archived edition dated 2013-02-18. Export that commit into a separate local checkout and use a new output folder.

```powershell
git switch --detach e8ff16f51e30
$output = Join-Path $env:TEMP ('webforms-demo-' + [guid]::NewGuid().ToString('N'))
pwsh -NoProfile -File demo/Build.ps1 -Output $output
```

### Usage

Use a fictional operator and look up a fictional device in the order records. The verified trial covers submitting the sign-in form and validating the account in disposable MySQL.

### Verification

The 18 February 2013 edition compiled from its own source. A fictional operator signed in with disposable MySQL and reached the protected order search. The form accepts a service order number. The trial covers opening the form. Submitting an order search and running external integrations require separate tests. Some archived artwork and styles are absent from this edition.

![SIT Web opens the order search after a fictional operator signs in](docs/media/ingreso-y-busqueda.gif)

[SIT Web order search after local sign-in](docs/media/busqueda-de-orden.png)

### Project structure

`sitbeta/` contains the latest Web Forms pages and server-side handlers. `demo/` describes a fictional service-order scenario.

### History

This repository combines the archived web editions and keeps their recorded Git dates. The main history includes the separate archived editions.

### Contributing

Keep local settings and fictional test data in a disposable copy. Report the exact edition and steps that reproduce the change.

### Support

Use the repository’s issues to report a reproducible build problem or a missing resource.

### License

The application’s own code is available under the [MIT license](LICENSE). Included third-party files retain their original notices.

## Español

Sitio ASP.NET histórico para seguir reparaciones de equipos y órdenes de servicio

> [!WARNING]
> Estado: legado

### Descripción general

SIT Web reúne la ficha que acompaña a cada equipo desde su recepción hasta el diagnóstico, la reparación y la devolución.

### Funciones

- Abre una orden de servicio y consulta su estado.
- Consulta el equipo, la falla reportada y las acciones del taller.
- Consulta la actividad de servicio en informes y documentos imprimibles.

### Requisitos

Usa Windows con .NET Framework 4.8, IIS Express y PowerShell 7 para compilar la edición Web Forms del ejemplo. El script recompila la biblioteca compartida y ejecuta el compilador de ASP.NET. Usa una base desechable y registros ficticios.

### Cómo empezar

La solución más reciente es `sitbeta.sln`. Sus integraciones posteriores aún requieren las definiciones de servicio de la época. Usa la edición Web Forms verificada de abajo para la prueba local.

La prueba usó la edición archivada del 2013-02-18. Abre ese commit en una copia local aparte y usa una carpeta nueva para la compilación.

```powershell
git switch --detach e8ff16f51e30
$output = Join-Path $env:TEMP ('webforms-demo-' + [guid]::NewGuid().ToString('N'))
pwsh -NoProfile -File demo/Build.ps1 -Output $output
```

### Uso

Usa un operador ficticio y busca un equipo ficticio en las órdenes. La prueba verificada cubre el envío del formulario de ingreso y la validación de la cuenta en MySQL desechable.

### Verificación

La edición del 18 de febrero de 2013 compiló a partir de su propio código. Un operador ficticio ingresó con MySQL desechable y llegó al formulario protegido de búsqueda. El formulario recibe el número de una orden de servicio. La prueba cubre su apertura. Ejecutar la búsqueda y las integraciones externas requiere pruebas aparte. Esta edición conserva parte de las imágenes y los estilos de la época.

![SIT Web abre la búsqueda de órdenes tras el ingreso de un operador ficticio](docs/media/ingreso-y-busqueda.gif)

[Búsqueda de órdenes de SIT Web después del ingreso local](docs/media/busqueda-de-orden.png)

### Estructura del proyecto

`sitbeta/` contiene las páginas Web Forms más recientes y el código del servidor. `demo/` describe un recorrido de orden de servicio con datos ficticios.

### Historia

Este repositorio reúne las ediciones web archivadas y conserva las fechas registradas en Git. El historial principal conserva las demás ediciones archivadas como antecesoras.

### Contribuir

Mantén la configuración local y los datos ficticios en una copia desechable. Indica la edición exacta y los pasos para reproducir el cambio.

### Soporte

Usa los issues del repositorio para reportar un problema de compilación reproducible o un recurso que falte.

### Licencia

El código propio de la aplicación usa la [licencia MIT](LICENSE). Los archivos de terceros conservan sus avisos originales.
