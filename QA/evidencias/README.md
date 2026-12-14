# Evidencias de calidad

Guardar aquí las capturas y los registros que demuestren la ejecución real de los casos definidos en [la matriz de pruebas](../casos-prueba/MATRIZ_PRUEBAS_MVP.md).

## Convención de nombres

Usar los nombres TC-01 a TC-14 definidos en la matriz, por ejemplo:
- `TC-01-URL.png`
- `TC-06-venta-stock.png`
- `TC-11-roles.png`

## Reglas

1. Las capturas deben corresponder a una ejecución real y mostrar el resultado relevante.
2. Indicar en la matriz la fecha, responsable, entorno y resultado de cada prueba.
3. No crear capturas ficticias ni marcar pruebas como aprobadas sin ejecutarlas.
4. Ocultar contraseñas, cookies, tokens, información personal y datos de clientes.
5. Para cálculos de caja e inventario, incluir los datos de prueba necesarios para comprobar el resultado sin exponer información real.
6. Si la aplicación publicada no está disponible, guardar una captura del error con fecha y registrar la prueba como bloqueada; no sustituirla por una captura de otro entorno.

## Evidencias incorporadas el 20-10-2026

- `E-01-resumen.png` a `E-04-configuracion-inicial.png`: copias anonimizadas de capturas proporcionadas por el equipo; muestran pantallas de escritorio, no validan por sí solas una operación.
- [E-05 — ejecución local](qa-runtime-2026-10-20.md): registro de recorrido HTTP con base SQLite temporal y datos ficticios. No corresponde a Render.
- [E-06 — acceso público a Render](E-06-render-acceso-2026-10-20.md): comprobación de solo lectura; la URL cargó y solicitó configurar el primer administrador. No se creó una cuenta en producción.
- [E-07 — GitHub Actions](E-07-github-actions-2026-10-20.md): compilación correcta y 5 de 5 pruebas automatizadas aprobadas en el commit `32bed0c`.
- [E-10 — SQL Server local](E-10-sqlserver-local-2026-12-13.md): conexión local a SQL Server 2025 Express, creación de las siete tablas y respuesta HTTP 200.
- [E-11 — pruebas automatizadas](E-11-pruebas-automatizadas-2026-12-14.md): 5/5 aprobadas en Release sobre el commit de código revisado; la suite usa SQLite temporal y no reemplaza la verificación de SQL Server.

Para la exposición, usar la [presentación Hito 5 con SQL Server](../../docs/presentacion/Presentacion-Hito-5-SQLServer.pptx) y consultar la [nota técnica añadida al documento PDF](../../docs/proyecto/Proyecto_Programa_Unido_con_Gantt_actualizado.pdf). Los documentos fuente originales se conservaron sin cambios.

TC-01–TC-13 conservan resultados históricos de la versión anterior con SQLite. E-10 acredita conexión/esquema SQL Server local, no los flujos completos ni Render. E-05 acredita ejecución local histórica; E-06 acredita únicamente la carga de la URL pública en 2026-10; E-07 acredita la suite automatizada en un commit anterior. Lee la nota de vigencia en la matriz; ninguno de esos registros sustituye la validación de aceptación completa de la versión SQL Server.
