# Matriz de pruebas del MVP STOXX

**Versión:** 1.0  
**Fecha de preparación:** 20 de octubre de 2026; ejecución local adicional: 6 de diciembre de 2026
**Responsable de QA/documentación:** Magdiel Siomn Grandidier Alegria

## Instrucciones

Ejecutar cada caso con datos ficticios. Antes de la ejecución, registrar la fecha y el entorno (local o Render). Guardar capturas en `QA/evidencias/` y nombrarlas con el ID del caso. No incluir contraseñas, tokens, datos personales ni secretos.

**Estados registrados:** TC-01–TC-13 contienen resultados históricos del entorno y fechas indicados. TC-14 documenta la comprobación SQL Server local más reciente. Ninguno se amplía más allá de su alcance anotado.

> **Nota de vigencia (14-12-2026):** los resultados históricos TC-01–TC-13 se obtuvieron antes del commit `e34e472` que cambió el proveedor de la aplicación web de SQLite a SQL Server. No acreditan el funcionamiento de la versión SQL Server actual. La suite automatizada sí se reejecutó el 14-12 y aprobó 5/5 casos en Release (ver [E-11](../evidencias/E-11-pruebas-automatizadas-2026-12-14.md)), pero usa SQLite temporal y no prueba SQL Server. La comprobación local SQL Server está en [E-10](../evidencias/E-10-sqlserver-local-2026-12-13.md); falta ejecutar los recorridos pertinentes contra SQL Server y verificar la persistencia/versión desplegada en Render. El endpoint `/api/health` por sí solo no identifica el commit ni el proveedor conectado.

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
| TC-14 | Iniciar la versión actual con una cadena de conexión SQL Server y comprobar la creación del esquema inicial. | La app conecta, completa el arranque y aparecen las siete tablas del modelo. | Aprobado en SQL Server 2025 Express local el 13-12-2026; no prueba flujos de negocio ni Render. | [E-10](../evidencias/E-10-sqlserver-local-2026-12-13.md) |

## Ejecución local adicional del 20-10-2026

Se realizó un recorrido HTTP aislado con datos ficticios y una base SQLite temporal. Pasaron alta inicial de administrador (incluido el rechazo del segundo alta), 401 sin sesión, permisos muestreados de Cajero e Inventario, compra y actualización de existencias, venta en efectivo y QR, rechazo de sobreventa, cierre de caja, totales de reporte y recuperación de usuarios/productos/compras/ventas después de reiniciar el proceso local. El registro detallado está en [E-05](../evidencias/qa-runtime-2026-10-20.md).

Esta ejecución no se hizo contra Render y no cubre todos los pasos/datos específicos de TC-01–TC-13. Por eso se mantiene el resumen formal de casos como pendiente de registro, y no se afirma aprobación del cuestionario.

## Pruebas automatizadas

Se incorporó un proyecto de pruebas de integración en `tests/Stoxx.Web.Tests/` y un flujo de GitHub Actions en `.github/workflows/dotnet-ci.yml`. Las pruebas automatizadas cubren el endpoint de salud, la creación inicial de administrador de un solo uso, inicio de sesión, rechazo de usuarios no autenticados y restricción de gestión de usuarios para el rol cajero.

**Estado histórico:** el flujo del commit `f84e1d5` falló (3 de 5 pruebas) porque la configuración inicial de administrador respondió 409 en vez de 200. Se corrigió el aislamiento de la base temporal por fábrica de prueba. En el commit `32bed0c`, GitHub Actions compiló sin advertencias ni errores y aprobó las 5 pruebas automáticas. Ver [E-07 — CI](../evidencias/E-07-github-actions-2026-10-20.md). Estos resultados anteceden a la migración a SQL Server y deben repetirse en el commit final; no acreditan el proveedor SQL Server.

**Reejecución local:** el 6 de diciembre de 2026 se ejecutó la suite Release desde un clon limpio y pasaron 5 de 5 pruebas (0 fallidas, 0 omitidas). Ver [E-08 — ejecución local](../evidencias/E-08-pruebas-automatizadas-2026-12-06.md). Esta reejecución automatizada no cambia los estados manuales TC-02 a TC-13.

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

| Indicador | Valor actual |
|---|---:|
| Casos definidos | 14 |
| Aprobados históricamente | 13 (TC-01 en Render, 20-10-2026; TC-02 a TC-13 en local, 06-12-2026) |
| Validados contra SQL Server actual | 1 (TC-14, solo conexión y esquema inicial local) |
| Pendientes para aceptación de la versión actual | Reejecutar los casos requeridos con SQL Server; probar conexión y persistencia en Render |

Los valores históricos cuentan únicamente los casos manuales TC-01–TC-13 en las fechas indicadas. No deben presentarse como aceptación de la versión SQL Server actual. El resultado automatizado de GitHub Actions se informa por separado arriba.
