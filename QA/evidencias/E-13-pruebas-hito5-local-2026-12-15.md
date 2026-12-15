# E-13 — Reejecución funcional local de TC-01–TC-13

- **Fecha:** 15-12-2026.
- **Entorno:** Windows, instancia local en `http://127.0.0.1:5081`, binario Release ya compilado.
- **Código:** rama `integration/sqlite-delivery`, commit `43e92ee5fd6be45bb8458b4ea615f2b32f48af64`.
- **Persistencia:** base SQLite temporal y aislada fuera del repositorio.
- **Datos:** exclusivamente ficticios (`qa-admin-local`, `QA-001`, `LOW-001`, proveedor y usuarios QA).
- **Alcance:** sin llamadas a Render, producción o servicios de datos compartidos.

| Caso | Resultado obtenido | Estado |
|---|---|---|
| TC-01 | La raíz local mostró la pantalla inicial de configuración. | Aprobado |
| TC-02 | Alta del administrador ficticio desde la interfaz; un segundo setup vía API respondió HTTP 409. | Aprobado |
| TC-03 | El inicio de sesión válido abrió el resumen con rol Administrador. | Aprobado |
| TC-04 | La contraseña incorrecta fue rechazada y la interfaz mostró el mensaje genérico esperado. | Aprobado |
| TC-05 | Interfaz: `QA-001` visible con precio Bs 10 y stock 10. Consulta SQLite de solo lectura: costo Bs 5 y mínimo 2. | Aprobado |
| TC-06 | Apertura de caja HTTP 201 con Bs 100; venta de 2 unidades HTTP 201 por Bs 20; stock bajó de 10 a 8. | Aprobado |
| TC-07 | Solicitud de venta por 14 con stock 13 respondió HTTP 409; el stock permaneció en 13. | Aprobado |
| TC-08 | Cierre HTTP 200 con Bs 120 contados; efectivo esperado Bs 120 y diferencia Bs 0. | Aprobado |
| TC-09 | Proveedor ficticio HTTP 201; compra de 5 unidades a Bs 5 HTTP 201, total Bs 25; stock aumentó de 8 a 13. | Aprobado |
| TC-10 | Reporte diario devolvió 1 venta, total Bs 20, costo Bs 10 y ganancia bruta Bs 10. | Aprobado |
| TC-11 | Cajero: login HTTP 200, usuarios/compras HTTP 403 y reportes/ventas HTTP 200. Inventario: login HTTP 200, ventas/usuarios HTTP 403 y compras/productos HTTP 200. | Aprobado |
| TC-12 | Se detuvo y reinició solo el proceso local usando la misma base. Después del reinicio: login HTTP 200; 3 usuarios, `QA-001` con stock 13, 1 venta y 1 compra disponibles; caja cerrada. | Aprobado |
| TC-13 | `LOW-001` creado HTTP 201 con stock 1 y mínimo 2; API devolvió `lowStock=true` y el dashboard contó 1 alerta. | Aprobado |

## Límites de esta evidencia

TC-01–TC-05 se observaron en la interfaz local; las comprobaciones de segundo setup, operaciones de caja/venta/compra, permisos, reinicio y alertas se verificaron mediante endpoints HTTP locales. No se afirma una verificación visual de TC-06–TC-13. No se guardaron capturas de pantalla en el repositorio. Esta ejecución no valida Render, el commit publicado, persistencia remota ni GitHub Actions.

Una primera rutina de PowerShell no leyó el cuerpo de algunas respuestas 4xx; se repitieron esas consultas con captura de estado HTTP y se verificaron 409/403 y el stock sin cambios. La base temporal se conserva; no se borró.