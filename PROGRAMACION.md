# PROGRAMACIÓN — Entrega individual STOXX

**Estudiante:** Luis Miguel Yucra Terrazas<br/>
**Proyecto:** STOXX, PR2-2026-STOXX<br/>
**Repositorio oficial:** [github.com/estluismiguelyucrate-blip/PR2-2026-STOXX](https://github.com/estluismiguelyucrate-blip/PR2-2026-STOXX)

## Qué compartir en Moodle

La entrega en Moodle es individual:

1. Comparte el enlace del repositorio oficial indicado arriba.
2. Adjunta el [informe individual de aportes en PDF](docs/entrega/informe/Informe-aportes-individuales-Luis-Miguel.pdf).

La presentación, documentación y enlace al video están disponibles desde el repositorio.

## Archivos de presentación

- [Presentación final STOXX](docs/entrega/presentacion/Presentacion-STOXX-Defensa-Final.pptx).
- [Video web](docs/entrega/video/STOXX-Presentacion-Web.mp4) y [subtítulos](docs/entrega/video/STOXX-Presentacion-Web-subtitulos.srt).
- [Guion y lista de entregables](docs/entrega/README.md).

## Código y documentación

- [Aplicación web](src/Stoxx.Web/).
- [Manual de usuario](MANUAL_USUARIO.md) y [manual técnico](docs/manuales/instalacion-y-ejecucion.md).
- [Arquitectura](docs/arquitectura.md), [modelo de datos](docs/modelo-de-datos.md) y [matriz QA](QA/casos-prueba/MATRIZ_PRUEBAS_MVP.md).
- Los scripts bajo `sqlserver/` son material aparte para estudiar SQL Server; la aplicación de este repositorio usa SQLite.

## Estado técnico

La aplicación web usa SQLite con Entity Framework Core. En local, el archivo predeterminado es `src/Stoxx.Web/data/stoxx.db`; en Render, está bajo `/var/data/stoxx.db` en el disco persistente. `EnsureCreated` crea el esquema, pero no inserta datos de ejemplo. Las pruebas automatizadas usan SQLite temporal. La evidencia E-10 de SQL Server registra una configuración anterior y no describe el proveedor actual.
