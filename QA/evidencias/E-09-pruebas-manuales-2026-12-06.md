# Registro de pruebas manuales STOXX

**Fecha:** 6 de diciembre de 2026  
**Entorno:** clon local limpio, ejecución Release en `http://127.0.0.1:5080`  
**Versión comprobada:** `8f55a09` (rama `main`, antes de este registro)  
**Persistencia:** SQLite aislado en una carpeta temporal de QA; datos ficticios.  
**Método:** interacción en la interfaz y comprobaciones manuales de endpoints HTTP para validar respuestas y datos persistidos.

## Resultados

| Caso | Comprobación realizada | Resultado |
|---|---|---|
| TC-02 | Creación del primer administrador desde la pantalla inicial; nuevo intento de configuración inicial. | Aprobado. La cuenta creada permitió iniciar sesión; el segundo setup fue rechazado con HTTP 409. |
| TC-03 | Inicio de sesión válido y navegación por módulos. | Aprobado. Se abrió el resumen y se accedió a ventas, productos, compras, reportes y usuarios. |
| TC-04 | Inicio de sesión con contraseña incorrecta. | Aprobado. La interfaz mostró “Usuario o contraseña incorrectos.” y no inició sesión. |
| TC-05 | Alta por formulario de Producto prueba (código QA001), costo Bs 5, precio Bs 10, stock 10 y mínimo 3. | Aprobado. Apareció en el catálogo con stock inicial 10. |
| TC-06 | Venta en efectivo de 2 unidades. | Aprobado. Venta #1 por Bs 20; las existencias bajaron de 10 a 8. |
| TC-07 | Intento visual de incrementar la cantidad por encima de las unidades disponibles y solicitud HTTP de venta por 3 unidades con stock 2. | Aprobado. La interfaz limitó el carrito; el servidor rechazó la solicitud con HTTP 409 y el stock permaneció en 2. |
| TC-08 | Apertura de caja con Bs 100, venta en efectivo de Bs 20 y cierre con Bs 120 contados. | Aprobado. Efectivo esperado Bs 120 y diferencia de cierre Bs 0. |
| TC-09 | Registro desde el formulario de compra de 5 unidades a Bs 5 por unidad. | Aprobado. Compra total Bs 25; existencias subieron de 8 a 13. |
| TC-10 | Consulta visual del reporte diario y comprobación del total. | Aprobado. 1 venta; total Bs 20, efectivo Bs 20, QR Bs 0, costo Bs 10 y ganancia bruta Bs 10. |
| TC-11 | Creación de usuario Cajero y comprobación de acceso a rutas de usuarios, compras y reportes. | Aprobado. Usuarios y compras respondieron HTTP 403; reportes HTTP 200. |
| TC-12 | Reinicio del proceso web y nueva consulta de datos. | Aprobado. Tras el reinicio, la API recuperó 1 producto (stock 2), 1 venta, 1 compra y 2 usuarios. Productos sin sesión respondieron HTTP 401; salud del servicio HTTP 200. |
| TC-13 | Edición de stock a 2 con mínimo 3 y consulta del resumen. | Aprobado. El tablero mostró 1 producto con stock bajo; se adjunta captura real de la interfaz. |

## Alcance de base de datos

El código revisado en `src/Stoxx.Web/Program.cs` configura Entity Framework Core con SQLite (`UseSqlite`) y crea la base local. En esta ejecución no hay servidor SQL Server ni cadena de conexión SQL Server configurados. Por ello no se afirma que se haya probado un fallo de conexión a SQL Server: ese escenario no aplica a esta configuración. La persistencia comprobada corresponde a SQLite local y sobrevivió al reinicio del proceso.

La prueba de venta excedente incluyó tanto el límite de cantidad de la interfaz como una solicitud HTTP directa al servidor. No se detectaron fallos en los resultados esperados de los casos ejecutados; no hubo correcciones de código derivadas de esta ronda.

## Evidencia

- [Captura del tablero con alerta de stock bajo](TC-13-alerta-stock.png).
- Los valores y estados de los demás casos se registraron durante el flujo de la aplicación y se resumen en la [matriz manual](../casos-prueba/MATRIZ_PRUEBAS_MVP.md). No se guardaron capturas independientes de cada pantalla; este registro no las presenta como adjuntas.

