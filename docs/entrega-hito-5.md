# Entrega Hito 5: lista de verificación y estado

**Proyecto:** STOXX, PR2-2026-STOXX  
**Fecha de revisión:** 14-12-2026

Esta lista reúne los materiales de “Final Product Release” y distingue el código actual de las evidencias históricas.

## Entregables

| Entregable | Evidencia en el repositorio | Estado |
|---|---|---|
| Producto y código fuente | Aplicación ASP.NET Core 10/Blazor Server en `src/Stoxx.Web/`; CI en `.github/workflows/dotnet-ci.yml`. | La aplicación usa SQLite. El archivo local se crea bajo `data/`; Render declara disco persistente en `/var/data`. |
| Repositorio | Código, README, manuales, QA y materiales de presentación en `main`. | La Release `v1.0.0` queda pendiente de completar los criterios QA aplicables. |
| Manual de usuario | [Manual de usuario](../MANUAL_USUARIO.md). | Describe los flujos de interfaz; cotejar con la versión desplegada antes de la defensa. |
| Guía técnica | [Arquitectura](arquitectura.md), [modelo de datos](modelo-de-datos.md), [manual SQLite](manuales/instalacion-y-ejecucion.md). | La aplicación no necesita servidor SQL; la persistencia Render requiere el disco montado. |
| QA y aceptación | [Matriz](../QA/casos-prueba/MATRIZ_PRUEBAS_MVP.md), [E-10 SQL Server histórica](../QA/evidencias/E-10-sqlserver-local-2026-12-13.md), [E-11 pruebas automatizadas](../QA/evidencias/E-11-pruebas-automatizadas-2026-12-14.md). | E-10 documenta otra configuración y no representa el proveedor actual. Revisa fechas y alcance de cada evidencia. |
| Video | [Video narrado](entrega/video/STOXX-Presentacion-Web.mp4) y [subtítulos](entrega/video/STOXX-Presentacion-Web-subtitulos.srt). | Recorrido de 3 min 43 s por la funcionalidad web. |
| Presentación | [Presentación final STOXX](entrega/presentacion/Presentacion-STOXX-Defensa-Final.pptx), [material académico Hito 5 SQL Server](presentacion/Presentacion-Hito-5-SQLServer.pptx). | El material sobre SQL Server es independiente de la base SQLite que usa la app. |
| Aportes individuales | [Informe PDF](entrega/informe/Informe-aportes-individuales-Luis-Miguel.pdf) y [fuente](equipo/aportes-individuales-luis-miguel.md). | Informe con enlaces a contribuciones rastreables en Git. |

## Comprobaciones antes de publicar

1. Confirma que `STOXX_DATA_DIR=/var/data` y el disco persistente estén asociados al servicio Render.
2. Confirma la versión desplegada y ejecuta `/api/health`; luego realiza flujos con datos ficticios y verifica persistencia tras reiniciar.
3. Ejecuta la suite automatizada y los casos manuales pendientes. No uses evidencias de commits anteriores como resultado actual.
4. Actualiza la matriz con fecha, entorno, commit, resultado y capturas anonimizadas.
5. Coteja manual, presentación y notas de versión con la aplicación vigente.
6. Publica `v1.0.0` solo cuando el equipo apruebe los criterios pendientes.

## Estado público observado

El endpoint `https://stocks-con-3x.onrender.com/api/health` respondió HTTP 200 durante revisiones del 13 y 14-12-2026. Eso acredita disponibilidad en esos momentos, pero no confirma qué commit está desplegado ni que el archivo SQLite persista actualmente.
