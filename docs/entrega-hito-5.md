# Entrega Hito 5: lista de verificación y estado

**Proyecto:** STOXX, PR2-2026-STOXX<br/>
**Fecha de revisión del repositorio:** 14-12-2026<br/>
**Propósito:** reunir los entregables indicados para “Final Product Release” y distinguir lo que está respaldado de lo que aún requiere una ejecución externa.

## Entregables pedidos

| Entregable | Evidencia disponible en el repositorio | Estado para la versión SQL Server |
|---|---|---|
| Producto y código fuente | Aplicación ASP.NET Core 10/Blazor Server, API y componentes bajo `src/Stoxx.Web/`; CI en `.github/workflows/dotnet-ci.yml`. | El proveedor SQL Server está configurado en código. Falta validar conexión y recorridos en la versión final. |
| Repositorio | Código, README, licencia, dependencias, manuales, registros de QA y presentación en la rama `main`. | Cambios de documentación/script de esta entrega deben revisarse y registrarse en Git. La Release `v1.0.0` no debe publicarse hasta completar los criterios de QA vigentes. |
| Manual de usuario | [Manual de usuario](../MANUAL_USUARIO.md). | Describe los flujos de interfaz; volver a cotejar con la versión final antes de la demo. |
| Guía técnica y despliegue | [Arquitectura](arquitectura.md), [modelo de datos](modelo-de-datos.md), [instalación y ejecución](manuales/instalacion-y-ejecucion.md), [script de base vacía](../sqlserver/01-create-database.sql). | Documentación alineada con SQL Server. Render necesita una cadena secreta y un SQL Server accesible. |
| QA y aceptación | [Matriz de casos](../QA/casos-prueba/MATRIZ_PRUEBAS_MVP.md), [E-10 SQL Server](../QA/evidencias/E-10-sqlserver-local-2026-12-13.md) y [E-11 pruebas automatizadas](../QA/evidencias/E-11-pruebas-automatizadas-2026-12-14.md). | La suite aprueba 5/5, pero usa SQLite temporal. E-10 verifica conexión y esquema en SQL Server local. Faltan los recorridos completos de negocio en SQL Server y la verificación de persistencia/proveedor en Render. |
| Video de demostración web | [Video narrado STOXX](entrega/video/STOXX-Presentacion-Web.mp4) y [subtítulos](entrega/video/STOXX-Presentacion-Web-subtitulos.srt). | Recorrido narrado de 3 min 43 s por la funcionalidad web, con pantallas reales del sistema; cumple el rango de 3–5 min de la rúbrica. |
| Presentación y defensa | [Presentación final STOXX](entrega/presentacion/Presentacion-STOXX-Defensa-Final.pptx), [presentación Hito 5 SQL Server](presentacion/Presentacion-Hito-5-SQLServer.pptx), [diagrama ER](diagramas/modelo-de-datos.md), [supuestos de costos y viabilidad](presentacion/costos-y-viabilidad.md). | La guía de orden para presentar y el resumen de tablas están en [Entrega Demo Day](entrega/README.md). |
| Informe individual de aportes | [Informe PDF para Moodle](entrega/informe/Informe-aportes-individuales-Luis-Miguel.pdf) y [fuente Markdown](equipo/aportes-individuales-luis-miguel.md), con commits enlazados. | Identifica contribuciones por su autor Git y no atribuye a Luis la migración SQL Server registrada bajo otro autor. |

## Comprobaciones para cerrar y publicar la versión final

1. Configura en Render `ConnectionStrings__DefaultConnection` con una instancia SQL Server persistente y accesible desde el servicio. El valor es secreto y se mantiene fuera de Git.
2. Confirma la versión desplegada y ejecuta `/api/health`; luego inicia sesión y realiza flujos con datos ficticios. `/api/health` confirma que responde el proceso, pero no revela el commit desplegado ni reemplaza la comprobación de persistencia.
3. La suite automatizada se ejecutó en Release el 14-12 y aprobó 5/5; conserva la limitación de usar SQLite temporal. Consulta [E-11](../QA/evidencias/E-11-pruebas-automatizadas-2026-12-14.md).
4. Ejecuta pruebas de integración de los recorridos críticos contra SQL Server: alta inicial, autenticación/roles, producto, compra, venta con transacción y actualización de stock, caja, reporte y persistencia tras reinicio.
5. Actualiza la matriz/evidencias con fecha, entorno, commit, resultado obtenido y captura anonimizada. Mantén los resultados históricos separados.
6. Coteja el manual y la presentación con la versión grabada. El README ya enlaza la presentación, el video y el índice de entrega; aprueba las notas de versión con el equipo antes de publicar.
7. Cuando todos los criterios anteriores estén satisfechos, prepara y publica la GitHub Release `v1.0.0` con el commit final y sus notas.

## Estado del servicio público observado

El endpoint público `https://stocks-con-3x.onrender.com/api/health` respondió HTTP 200 durante las revisiones del 13 y 14-12-2026. Ese endpoint no informa el proveedor ni el identificador del commit desplegado. Por ello, esta observación acredita disponibilidad HTTP en esos momentos, pero no certifica que Render esté ejecutando el commit SQL Server ni que la base remota sea SQL Server.\n