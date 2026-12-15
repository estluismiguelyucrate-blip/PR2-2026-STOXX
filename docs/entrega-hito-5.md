# Entrega Hito 5: lista de verificación y estado

**Proyecto:** STOXX, PR2-2026-STOXX  
**Fecha de revisión:** 15-12-2026

Esta lista reúne los materiales de “Final Product Release” y distingue el código actual de las evidencias históricas.

## Entregables

| Entregable | Evidencia en el repositorio | Estado |
|---|---|---|
| Producto y código fuente | Aplicación ASP.NET Core 10/Blazor Server en `src/Stoxx.Web/`; CI en `.github/workflows/dotnet-ci.yml`. | La aplicación usa SQLite. El archivo local se crea bajo `data/`; Render declara disco persistente en `/var/data`. |
| Repositorio | El repositorio oficial tiene código, README, manuales, QA y materiales en main; esta rama de integración contiene los commits 43e92ee y 6f870db, publicados en `origin/integration/sqlite-delivery` y aún no integrados en main. | Los cambios están publicados en la rama de integración; la Release v1.0.0 queda pendiente de los criterios QA aplicables. |
| Manual de usuario | [Manual de usuario](../MANUAL_USUARIO.md). | Describe los flujos de interfaz; cotejar con la versión desplegada antes de la defensa. |
| Guía técnica | [Arquitectura](arquitectura.md), [modelo de datos](modelo-de-datos.md), [manual SQLite](manuales/instalacion-y-ejecucion.md). | La aplicación no necesita servidor SQL; la persistencia Render requiere el disco montado. |
| QA y aceptación | [Matriz](../QA/casos-prueba/MATRIZ_PRUEBAS_MVP.md), [E-10 SQL Server histórica](../QA/evidencias/E-10-sqlserver-local-2026-12-13.md), [E-11 histórica](../QA/evidencias/E-11-pruebas-automatizadas-2026-12-14.md), [E-12 automatizada local](../QA/evidencias/E-12-pruebas-automatizadas-2026-12-15.md) y [E-13 funcional local](../QA/evidencias/E-13-pruebas-hito5-local-2026-12-15.md). | E-12 acredita 12 pruebas automatizadas; E-13 registra TC-01–TC-13 en SQLite aislado. No acreditan el despliegue ni persistencia en Render. |
| Video | [Video narrado](entrega/video/STOXX-Presentacion-Web.mp4) y [subtítulos](entrega/video/STOXX-Presentacion-Web-subtitulos.srt). | Recorrido de 3 min 43 s por la funcionalidad web. |
| Presentación | [Presentación final SQLite](entrega/presentacion/Presentacion-STOXX-Defensa-Final.pptx), [presentación histórica SQL Server](presentacion/Presentacion-Hito-5-SQLServer.pptx). | Usa la presentación final SQLite para describir el producto; conserva el archivo SQL Server como antecedente histórico. |
| Aportes individuales | [Informe PDF de Luis Miguel](entrega/informe/Informe-aportes-individuales-Luis-Miguel.pdf), [fuente de Luis Miguel](equipo/aportes-individuales-luis-miguel.md) e [informe de Heydam](equipo/aportes-individuales-heydam-matias-cespedes-hurtado.md). | El commit de Heydam está en la rama local y aún no se publicó; confirma el formato requerido por Moodle y la atribución GitHub antes de entregar. |

## Comprobaciones antes de publicar

1. Confirma que `STOXX_DATA_DIR=/var/data` y el disco persistente estén asociados al servicio Render.
2. Confirma la versión desplegada y ejecuta `/api/health`; luego realiza flujos con datos ficticios y verifica persistencia tras reiniciar.
3. Conserva E-12 y E-13 como evidencia local de la candidata; comprueba por separado el commit desplegado y la persistencia tras reinicio en Render antes de declarar aceptación del despliegue.
4. Mantén la matriz enlazada con E-13. No hay capturas guardadas de esta reejecución; agrega capturas solo si la rúbrica las exige y se obtienen en una ejecución real.
5. Coteja manual, presentación y notas de versión con la aplicación vigente.
6. Publica `v1.0.0` solo cuando el equipo apruebe los criterios pendientes.

## Estado público observado

El endpoint `https://stocks-con-3x.onrender.com/api/health` respondió HTTP 200 durante revisiones del 13 y 14-12-2026. Eso acredita disponibilidad en esos momentos, pero no confirma qué commit está desplegado ni que el archivo SQLite persista actualmente.
