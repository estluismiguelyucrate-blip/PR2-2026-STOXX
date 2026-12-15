# Borrador de notas de versión — STOXX v1.0.0

**Estado:** borrador no publicado. No representa aprobación de la release.

## Resumen

STOXX es una aplicación web académica para administrar productos e inventario, registrar ventas, gestionar proveedores y compras, controlar aperturas y cierres de caja y consultar reportes diarios. La versión oficial utiliza ASP.NET Core 10, Blazor Server, Entity Framework Core y SQLite.

## Capacidades incluidas

- Inicio de sesión con cookies y autorización por roles.
- Catálogo de productos, códigos únicos, precios, existencias y alertas de stock mínimo.
- Ventas en efectivo o QR registradas en el sistema, con control de stock.
- Gestión de proveedores y registro de compras recibidas.
- Apertura y cierre de caja, con cálculo del efectivo esperado y diferencia.
- Resumen y reportes diarios.

El registro de QR no verifica pagos con un banco. El producto no emite facturas fiscales ni se integra con sistemas contables externos.

## Verificación local registrada

En una ejecución local sobre el commit 43e92ee5fd6be45bb8458b4ea615f2b32f48af64, publicado en `origin/integration/sqlite-delivery`, la solución restauró y compiló en Release sin advertencias ni errores; la suite automatizada obtuvo 12 aprobadas, 0 fallidas y 0 omitidas. Las pruebas de integración usan SQLite temporal. Consulta [E-12](../QA/evidencias/E-12-pruebas-automatizadas-2026-12-15.md).

## Pendientes antes de declarar v1.0.0

- Revisar y aceptar la reejecución local documentada en [E-13](../QA/evidencias/E-13-pruebas-hito5-local-2026-12-15.md); repetir en el entorno de despliegue los flujos que deban acreditar la versión publicada.
- Verificar disponibilidad, commit desplegado, configuración de disco y persistencia tras reiniciar el servicio.
- Obtener una ejecución de CI para el commit que se proponga publicar.
- Confirmar la licencia aprobada por el equipo.
- Revisar criterios de aceptación y resolver el issue de QA pendiente.
- Confirmar la atribución GitHub del informe individual y publicar la contribución mediante el flujo aprobado.

La pre-release v1.0.0-rc.1 sigue siendo el único release observado públicamente en la auditoría. Este borrador no crea ni publica una etiqueta o release.