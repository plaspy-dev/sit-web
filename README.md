# SIT Web
[English](#english) · [Español](#español)


## English

Legacy ASP.NET site for workshop staff to follow equipment repairs and service orders

> [!WARNING]
> Status: Legacy

### Overview

This edition was recorded on 2015-06-17. It keeps the equipment and repair details of each service order in one place for workshop operators.

### Features

- Consult service orders and their equipment details.
- Open workshop service orders and use the order detail form. This edition includes pages for manufacturer inventory.
- Sign in and register the test device against a workshop account.

### Requirements

Use Windows with .NET Framework 4.8 and its ASP.NET compiler, the .NET SDK, Python 3 and Git. The test used .NET SDK 11.0.100, IIS Express and disposable MySQL 5.7.44. The original SDK and IIS Express patch versions are unknown. The archived Query API was adapted in the recovered shared library to provide the insert mode expected by the order form.

### Getting started

Download the fixed database image with `docker pull mysql:5.7.44`.

Run `python demo/run-classic-demo.py` in a Git checkout with Docker and IIS Express. The recipe precompiles the archived site, mounts it at `/sit` and creates a fictional MySQL account on a disposable loopback port. It verifies the protected home page and one device record. It removes the test database when it finishes.

Run `python demo/build-classic-core.py --output <new-directory>` in a Git checkout. The recipe verifies the recovered inputs, rebuilds the shared library of this edition and precompiles the local site under `/sit`.

### Usage

Open the sign-in page and sign in with a fictional workshop account. The protected homepage returned HTTP 200, and the local server recorded the test equipment. The archived case integrations still need original service contracts. Their source files remain in Git and the local recipe sets aside the affected files in its temporary build copy. The test covered account validation and the protected homepage.

The local demo restores 23 stylesheet, script and interface image files from the June 2015 backup. A private historical logo is excluded. Its original URL may return 404.

### Project structure

- `THIRD-PARTY-LICENSES/` contains the original iTextSharp 5.4.4 AGPL license text.

- `demo/` — Local build, example configuration and intake-file manifest.
- `sitbeta/` — Web Forms site. Start at `default.aspx` or the configured sign-in page.
- `vendor/` — Recovered source of the application’s shared library.

### History

The reconstruction keeps the author and commit dates of the archived editions. The build recipe and dependency records were added in 2026.

### Contributing

Include the commit and a fictional example that reproduces the change.

### Support

Use repository issues to report a build error or a missing historical dependency.

### License

The application's own code uses the [MIT license](LICENSE). See [third-party notices](THIRD-PARTY-NOTICES.md) for the distributed build inputs.

## Español

Sitio ASP.NET histórico para seguir reparaciones de equipos y órdenes de servicio

> [!WARNING]
> Estado: legado

### Descripción general

Esta edición quedó registrada el 2015-06-17. Reúne los datos del equipo y su reparación en la ficha de cada orden de servicio del taller.

### Funciones

- Consulta órdenes de servicio y los detalles de sus equipos.
- Abre órdenes de servicio del taller y consulta su ficha. Esta edición incluye páginas de inventario del área de fabricante.
- Inicia sesión y registra el equipo de prueba de una cuenta del taller.

### Requisitos

Usa Windows con .NET Framework 4.8 y su compilador de ASP.NET, el SDK de .NET, Python 3 y Git. La prueba usó el SDK de .NET 11.0.100, IIS Express y MySQL 5.7.44 desechable. Se desconocen la versión original del SDK y la revisión exacta de IIS Express. La API Query de la biblioteca propia recuperada se adaptó para ofrecer el modo de inserción que solicita el formulario de órdenes.

### Cómo empezar

Descarga la imagen de la base con `docker pull mysql:5.7.44`.

Ejecuta `python demo/run-classic-demo.py` en una copia de Git con Docker e IIS Express. La receta precompila el sitio archivado, lo monta en `/sit` y crea una cuenta ficticia de MySQL en un puerto local desechable. Comprueba la portada protegida y un registro de equipo. Retira la base de prueba al terminar.

Ejecuta `python demo/build-classic-core.py --output <carpeta-nueva>` en una copia de Git. La receta verifica los insumos recuperados, recompila la biblioteca compartida de esta edición y precompila el sitio local bajo `/sit`.

### Uso

Abre el formulario de ingreso e inicia sesión con una cuenta ficticia del taller. La portada protegida devolvió HTTP 200 y el servidor local registró el equipo de prueba. Las integraciones archivadas de casos todavía necesitan sus contratos originales. Sus fuentes siguen en Git y la receta local aparta de la copia temporal los archivos afectados. La prueba cubrió la validación de la cuenta y la portada protegida.

La demo local recupera 23 hojas de estilo, scripts e imágenes de interfaz del respaldo de junio de 2015. Se excluye un logotipo histórico privado. Su URL original puede devolver 404.

### Estructura del proyecto

- `THIRD-PARTY-LICENSES/` contiene el texto original de la licencia AGPL de iTextSharp 5.4.4.

- `demo/` — Compilación local, configuración de ejemplo y manifiesto de recepción.
- `sitbeta/` — Sitio Web Forms. Abre `default.aspx` o la pantalla de ingreso configurada.
- `vendor/` — Fuentes recuperadas de la biblioteca compartida de la aplicación.

### Historia

La reconstrucción conserva las fechas de autoría y confirmación de las ediciones archivadas. La receta de compilación y el registro de dependencias se agregaron en 2026.

### Contribuir

Incluye el commit y un ejemplo ficticio que permita reproducir el cambio.

### Soporte

Usa los issues del repositorio para informar fallos de compilación o dependencias históricas ausentes.

### Licencia

El código propio usa la [licencia MIT](LICENSE). Consulta los [avisos de terceros](THIRD-PARTY-NOTICES.md) para identificar los insumos de compilación incluidos.
