# Matriz de pruebas del MVP STOXX

**Versión:** 1.0  
**Fecha de actualización:** 15 de diciembre de 2026; los resultados manuales anteriores se conservan como históricos y la verificación automatizada actual se registra en E-12.
**Responsable de QA/documentación:** Magdiel Siomn Grandidier Alegria

## Instrucciones

Ejecutar cada caso con datos ficticios. Antes de la ejecución, registrar la fecha y el entorno (local o Render). Guardar capturas en `QA/evidencias/` y nombrarlas con el ID del caso. No incluir contraseñas, tokens, datos personales ni secretos.

**Estados registrados:** TC-01–TC-13 y TC-14 conservan resultados históricos de sus respectivas fechas y configuraciones. No deben interpretarse como una comprobación del commit actual sin repetirlos.

> **Nota de vigencia:** el commit 43e92ee5fd6be45bb8458b4ea615f2b32f48af64 de integration/sqlite-delivery usa SQLite y está publicado en `origin/integration/sqlite-delivery`; aún no está integrado en `main`. TC-14 y E-10 documentan una ejecución histórica con SQL Server, no el proveedor actual. Los estados originales de TC-01–TC-13 y las evidencias E-08/E-09/E-11 son históricos; la reejecución local de TC-01–TC-13 en SQLite temporal el 15-12-2026 está registrada en E-13. E-12 acredita la suite automatizada local. Ni E-12 ni E-13 verifican el despliegue o la persistencia del archivo SQLite en Render.

| ID | Prueba y pasos | Resultado esperado | Estado | Evidencia |
|---|---|---|---|---|
| TC-01 | Abrir la URL pública y navegar hasta la pantalla inicial. | La página carga sin error; si falla, registrar el mensaje y la hora. | Aprobado: cargó el formulario inicial tras el arranque en frío. | [E-06 — Render](../evidencias/E-06-render-acceso-2026-10-20.md) |
| TC-02 | En un entorno de prueba limpio, seguir el flujo de creación del primer administrador. | La cuenta se crea una sola vez y permite iniciar sesión. | Aprobado: creado desde la interfaz; segundo intento de configuración respondió HTTP 409. | [E-09](../evidencias/E-09-pruebas-manuales-2026-12-06.md) |
| TC-03 | Iniciar sesión con una cuenta válida. | Se accede a las secciones autorizadas para el rol. | Aprobado: el administrador accedió a resumen, ventas, productos, compras, reportes y usuarios. | [E-09](../evidencias/E-09-pruebas-manuales-2026-12-06.md) |
| TC-04 | Intentar iniciar sesión con una contraseña incorrecta. | El acceso se rechaza sin revelar información sensible. | Aprobado: la interfaz rechazó la contraseña con mensaje genérico. | [E-09](../evidencias/E-09-pruebas-manuales-2026-12-06.md) |
| TC-05 | Crear un producto de prueba con cantidad inicial 10. | El producto aparece en el catálogo con stock 10. | Aprobado: producto de prueba creado desde el formulario con stock 10. | [E-09](../evidencias/E-09-pruebas-manuales-2026-12-06.md) |
| TC-06 | Vender 2 unidades de un producto con stock 10. | La venta se registra y el stock queda en 8. | Aprobado: venta #1 por Bs 20; stock 8. | [E-09](../evidencias/E-09-pruebas-manuales-2026-12-06.md) |
| TC-07 | Intentar vender más unidades que el stock disponible. | La operación se rechaza y el stock no cambia. | Aprobado: la interfaz limitó la cantidad al stock; la solicitud de 3 con 2 disponibles fue rechazada con HTTP 409 y stock quedó en 2. | [E-09](../evidencias/E-09-pruebas-manuales-2026-12-06.md) |
| TC-08 | Abrir caja con monto inicial ficticio y luego cerrar registrando efectivo contado. | Se muestran efectivo esperado y diferencia de forma coherente con los movimientos. | Aprobado: apertura Bs 100, efectivo esperado Bs 120, conteo Bs 120; diferencia Bs 0. | [E-09](../evidencias/E-09-pruebas-manuales-2026-12-06.md) |
| TC-09 | Registrar una compra recibida de 5 unidades. | El stock aumenta en 5 unidades tras confirmar la recepción. | Aprobado: compra de 5 unidades a Bs 5 cada una; stock subió de 8 a 13. | [E-09](../evidencias/E-09-pruebas-manuales-2026-12-06.md) |
| TC-10 | Consultar el resumen diario después de realizar ventas de prueba. | Los totales coinciden con el cálculo manual de esas ventas. | Aprobado: 1 venta, Bs 20 total, Bs 20 efectivo, Bs 10 de ganancia bruta. | [E-09](../evidencias/E-09-pruebas-manuales-2026-12-06.md) |
| TC-11 | Iniciar sesión con cada rol disponible e intentar acceder a operaciones de otros roles. | Las operaciones restringidas no pueden realizarse por un usuario sin permiso. | Aprobado: Cajero obtuvo HTTP 403 en usuarios y compras, y HTTP 200 en reporte permitido. | [E-09](../evidencias/E-09-pruebas-manuales-2026-12-06.md) |
| TC-12 | Crear un registro de prueba, reiniciar el servicio y volver a consultarlo. | El registro continúa disponible en el entorno con persistencia configurada. | Aprobado: tras reiniciar, persistieron producto, stock, venta, compra y usuario; API HTTP 200. | [E-09](../evidencias/E-09-pruebas-manuales-2026-12-06.md) |
| TC-13 | Consultar una alerta con stock por debajo del mínimo configurado. | El producto se identifica como stock bajo según la regla configurada. | Aprobado: stock 2 frente a mínimo 3; alerta visible en resumen. | [captura](../evidencias/TC-13-alerta-stock.png) y [E-09](../evidencias/E-09-pruebas-manuales-2026-12-06.md) |
| TC-14 | Caso histórico: iniciar una versión anterior configurada con SQL Server y comprobar el esquema inicial. | La app conecta y aparecen las siete tablas del modelo en esa configuración. | Aprobado en SQL Server 2025 Express local el 13-12-2026; no corresponde al proveedor actual. | [E-10](../evidencias/E-10-sqlserver-local-2026-12-13.md) |

## Reejecución funcional local — 15-12-2026

La instancia aislada se ejecutó en `127.0.0.1:5081` con SQLite temporal y datos ficticios. TC-01–TC-05 se observaron en la interfaz; se usaron endpoints locales para verificar el rechazo del segundo setup y los casos TC-06–TC-13. El registro está en [E-13](../evidencias/E-13-pruebas-hito5-local-2026-12-15.md). No se guardaron capturas de pantalla en el repositorio.

| ID | Resultado de la reejecución | Estado |
|---|---|---|
| TC-01 | Pantalla inicial de configuración visible en la raíz local. | Aprobado |
| TC-02 | Administrador ficticio creado desde la interfaz; segundo setup rechazado con HTTP 409. | Aprobado |
| TC-03 | Inicio de sesión válido abrió el resumen con rol Administrador. | Aprobado |
| TC-04 | Contraseña incorrecta rechazada con mensaje genérico esperado. | Aprobado |
| TC-05 | Interfaz: `QA-001` visible con precio Bs 10 y stock 10. Consulta SQLite de solo lectura: costo Bs 5 y mínimo 2. | Aprobado |
| TC-06 | Caja abierta con Bs 100; venta de dos unidades por Bs 20; stock bajó de 10 a 8. | Aprobado |
| TC-07 | Venta de 14 unidades con 13 disponibles rechazó con HTTP 409; stock permaneció en 13. | Aprobado |
| TC-08 | Caja cerrada con Bs 120 contados; efectivo esperado Bs 120 y diferencia Bs 0. | Aprobado |
| TC-09 | Proveedor ficticio y compra de 5 unidades a Bs 5: total Bs 25; stock subió de 8 a 13. | Aprobado |
| TC-10 | Reporte del 15-12-2026: 1 venta, total Bs 20, costo Bs 10 y ganancia bruta Bs 10. | Aprobado |
| TC-11 | Cajero: usuarios/compras HTTP 403, reportes/ventas HTTP 200. Inventario: ventas/usuarios HTTP 403, compras/productos HTTP 200. | Aprobado |
| TC-12 | Tras reiniciar el proceso local, login HTTP 200 y persistieron 3 usuarios, producto con stock 13, 1 venta y 1 compra. | Aprobado |
| TC-13 | `LOW-001` creado con stock 1/mínimo 2; `lowStock=true` y el resumen informó una alerta. | Aprobado |

## Ejecución local adicional del 20-10-2026

Se realizó un recorrido HTTP aislado con datos ficticios y una base SQLite temporal. Pasaron alta inicial de administrador (incluido el rechazo del segundo alta), 401 sin sesión, permisos muestreados de Cajero e Inventario, compra y actualización de existencias, venta en efectivo y QR, rechazo de sobreventa, cierre de caja, totales de reporte y recuperación de usuarios/productos/compras/ventas después de reiniciar el proceso local. El registro detallado está en [E-05](../evidencias/qa-runtime-2026-10-20.md).

Esta ejecución no se hizo contra Render y no cubre todos los pasos/datos específicos de TC-01–TC-13. Por eso se mantiene el resumen formal de casos como pendiente de registro, y no se afirma aprobación del cuestionario.

## Pruebas automatizadas

Se incorporó un proyecto de pruebas de integración en `tests/Stoxx.Web.Tests/` y un flujo de GitHub Actions en `.github/workflows/dotnet-ci.yml`. Las pruebas automatizadas cubren el endpoint de salud, la creación inicial de administrador de un solo uso, inicio de sesión, rechazo de usuarios no autenticados y restricción de gestión de usuarios para el rol cajero.

**Estado histórico:** el flujo del commit `f84e1d5` falló (3 de 5 pruebas) porque la configuración inicial de administrador respondió 409 en vez de 200. Se corrigió el aislamiento de la base temporal por fábrica de prueba. En el commit `32bed0c`, GitHub Actions compiló sin advertencias ni errores y aprobó las 5 pruebas automáticas. Ver [E-07 — CI](../evidencias/E-07-github-actions-2026-10-20.md). Esos resultados son históricos; repite la suite para acreditar el commit actual.

**Reejecución local:** el 6 de diciembre de 2026 se ejecutó la suite Release desde un clon limpio y pasaron 5 de 5 pruebas (0 fallidas, 0 omitidas). Ver [E-08 — ejecución local](../evidencias/E-08-pruebas-automatizadas-2026-12-06.md). Esta reejecución automatizada no cambia los estados manuales TC-02 a TC-13.

## Verificación automatizada actual

El 15-12-2026 se restauró la solución, se compiló en Release y se ejecutó la suite completa localmente sobre el commit 43e92ee5fd6be45bb8458b4ea615f2b32f48af64, publicado en `origin/integration/sqlite-delivery`. Resultado: 12 aprobadas, 0 fallidas y 0 omitidas; compilación con 0 advertencias y 0 errores. Siete casos unitarios comprueban MoneyLimits.IsValid; cinco pruebas de integración utilizan una base SQLite temporal configurada por la fábrica de pruebas. Consulta [E-12](../evidencias/E-12-pruebas-automatizadas-2026-12-15.md). Esta ejecución no probó el servicio desplegado ni realizó los casos manuales TC-01–TC-13.

## Registro de ejecución

Copiar este bloque por cada prueba ejecutada:

- **ID de caso:**
- **Fecha y hora:**
- **Responsable:**
- **Entorno:** local / Render
- **Versión o commit probado:**
- **Datos de prueba utilizados:**
- **Resultado obtenido:**
- **Estado:** aprobado / fallido / bloqueado
- **Evidencia (ruta dentro del repositorio):**
- **Incidencia encontrada y seguimiento:**

## Regla para declarar aprobado

Marcar una prueba como **aprobada** únicamente después de ejecutarla y comprobar el resultado esperado. Si no se puede ejecutar, usar **bloqueada** y explicar el motivo. Si el resultado no coincide, usar **fallida**, guardar evidencia y registrar la corrección pendiente.

## Resumen de resultados

| Clasificación | Estado comprobable |
|---|---|
| Pruebas automatizadas actuales | 12 aprobadas, 0 fallidas y 0 omitidas en el commit local indicado; suite con SQLite temporal. Evidencia: E-12. |
| Compilación Release actual | Correcta, 0 advertencias y 0 errores; registrada junto con E-12. |
| Resultados históricos de los casos manuales | Los estados originales de TC-01–TC-13 corresponden a las fechas y entornos indicados en E-09 y otras evidencias. |
| Caso histórico de SQL Server | TC-14/E-10 corresponde a otra configuración y queda excluido de la verificación actual SQLite. |
| Reejecución funcional local | TC-01–TC-13 aprobadas en instancia aislada con SQLite temporal el 15-12-2026; TC-01–TC-05 observadas en interfaz y TC-02/TC-06–TC-13 verificadas también por HTTP según E-13. |
| Pendientes para aceptación final | TC-01–TC-13 se reejecutaron localmente con SQLite temporal el 15-12-2026 según E-13; pendientes: comprobar despliegue, versión desplegada y persistencia tras reinicio en Render. |

Las cantidades históricas describen únicamente las ejecuciones documentadas en sus fechas y entornos. No deben sumarse a los resultados actuales ni interpretarse como aceptación final del producto.
