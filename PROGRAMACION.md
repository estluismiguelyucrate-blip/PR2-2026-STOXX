# PROGRAMACIÓN — Entrega individual STOXX

**Estudiante:** Luis Miguel Yucra Terrazas<br/>
**Proyecto:** STOXX, PR2-2026-STOXX<br/>
**Repositorio oficial:** [github.com/estluismiguelyucrate-blip/PR2-2026-STOXX](https://github.com/estluismiguelyucrate-blip/PR2-2026-STOXX)

## Qué compartir en Moodle

La entrega en Moodle es individual:

1. Comparte el enlace del repositorio oficial indicado arriba.
2. Adjunta el [informe individual de aportes en PDF](docs/entrega/informe/Informe-aportes-individuales-Luis-Miguel.pdf).

La rúbrica indica que la presentación, la documentación y el enlace al video deben estar en el repositorio. No es necesario adjuntar copias separadas de todos esos archivos si ya están publicados allí.

## Archivos de presentación

- [Presentación final para la defensa](docs/entrega/presentacion/Presentacion-STOXX-Defensa-Final.pptx).
- [Video web de 3 min 43 s](docs/entrega/video/STOXX-Presentacion-Web.mp4).
- [Subtítulos del video](docs/entrega/video/STOXX-Presentacion-Web-subtitulos.srt).
- [Índice organizado de entregables y guion para la demostración en vivo](docs/entrega/README.md).

## Código y documentación del proyecto

- [Código de la aplicación web](src/Stoxx.Web/).
- [Manual de usuario](MANUAL_USUARIO.md).
- [Guía de instalación y ejecución](docs/manuales/instalacion-y-ejecucion.md).
- [Arquitectura](docs/arquitectura.md), [modelo de datos](docs/modelo-de-datos.md) y [script de SQL Server](sqlserver/01-create-database.sql).
- [Costos y viabilidad](docs/presentacion/costos-y-viabilidad.md).
- [Matriz QA y evidencias](QA/casos-prueba/MATRIZ_PRUEBAS_MVP.md).

## Estado técnico declarado

El código de la aplicación web configura SQL Server mediante Entity Framework Core. En Development, la conexión predeterminada apunta a `.\SQLEXPRESS`, base `Stoxx`; al crear usuarios, productos o ventas desde esa instancia local, los registros se guardan allí. Las tablas vacías no se rellenan automáticamente: `EnsureCreated` crea el esquema, no datos de ejemplo. La suite automatizada aprobó 5/5 pruebas, pero usa SQLite temporal. La evidencia [E-10](QA/evidencias/E-10-sqlserver-local-2026-12-13.md) comprueba el arranque y esquema en SQL Server local. La conexión efectiva y persistencia de la instancia Render y la validación completa de negocio en SQL Server aún no están acreditadas; por eso la documentación no presenta esos puntos como verificados ni publica `v1.0.0` como release final.
