# Entrega Demo Day — STOXX

Este directorio organiza los materiales de entrega, defensa y demostración del sistema web STOXX.

## Archivos para entregar

| Elemento | Archivo | Uso |
|---|---|---|
| Presentación final | [Presentacion-STOXX-Defensa-Final.pptx](presentacion/Presentacion-STOXX-Defensa-Final.pptx) | Presentar el propósito, módulos, flujo de venta y persistencia SQLite del proyecto. |
| Video de demostración web | [STOXX-Presentacion-Web.mp4](video/STOXX-Presentacion-Web.mp4) | Recorrido narrado de la funcionalidad web, 3 min 43 s. |
| Manual de usuario | [MANUAL_USUARIO.md](../../MANUAL_USUARIO.md) | Flujos disponibles y opciones según rol. |
| Subtítulos | [STOXX-Presentacion-Web-subtitulos.srt](video/STOXX-Presentacion-Web-subtitulos.srt) | Subtítulos del video. |
| Aportes individuales | [Informe PDF de Luis Miguel](informe/Informe-aportes-individuales-Luis-Miguel.pdf), [fuente de Luis Miguel](informe/aportes-individuales-luis-miguel.md) y [contribución de Heydam](../equipo/aportes-individuales-heydam-matias-cespedes-hurtado.md) | El informe de Heydam está en Markdown; confirma si Moodle requiere también PDF. |
| Código | [`src/Stoxx.Web`](../../src/Stoxx.Web) | Aplicación ASP.NET Core y Blazor Server. |
| Documentación | [Índice](../README.md) | Arquitectura, instalación, datos, QA y guía de usuario. |

## Correspondencia con la rúbrica

| Criterio | Evidencia | Alcance que se explica |
|---|---|---|
| Implementación técnica | Código, [arquitectura](../arquitectura.md) y [modelo de datos](../modelo-de-datos.md). | Componentes, validaciones, API, persistencia SQLite y límites reales. |
| Calidad del producto | Video, matriz QA y guía de usuario. | Funciones que se han demostrado y pendientes de probar. |
| Defensa individual | Presentación y este guion. | Explicar el flujo de venta, stock, caja y las tablas principales. |
| GitHub y aportes | [Informe PDF](informe/Informe-aportes-individuales-Luis-Miguel.pdf). | Aportes enlazados con commits del repositorio. |
| Documentación | README, manuales y documentación de arquitectura. | Instalación, ejecución, uso y estructura del sistema. |
| Presentación y mercado | Presentación final, video y [costos y viabilidad](../presentacion/costos-y-viabilidad.md). | Producto, valor y costos sin atribuir servicios no implementados. |


## Qué subir a Moodle

Comparte el [repositorio oficial](https://github.com/estluismiguelyucrate-blip/PR2-2026-STOXX) y adjunta el [informe individual PDF](informe/Informe-aportes-individuales-Luis-Miguel.pdf). La presentación, el video y la documentación están publicados en el repositorio. Durante la defensa realiza también una demostración funcional en vivo.

## Guion de demostración

1. Presenta STOXX como una aplicación web para ventas e inventario de pequeños comercios.
2. Inicia sesión y muestra los roles y el resumen del día.
3. En **Productos**, explica código, costo, precio, existencias y mínimo de stock.
4. Abre una caja y registra una venta ficticia.
5. Muestra que la venta guarda cabecera y detalles y descuenta existencias.
6. Explica proveedores y compras recibidas, que aumentan el inventario.
7. Cierra caja y muestra efectivo esperado, monto contado y diferencia.
8. Muestra reportes y explica que EF Core guarda los datos en `stoxx.db` con `UseSqlite`.

Usa datos ficticios. Comprueba antes de la defensa que la aplicación publicada responde y que el archivo SQLite está en un disco persistente.

## Tablas principales

Las entidades están en `src/Stoxx.Web/Data/Entities.cs` y se registran en `AppDbContext.cs`.

| Tabla | Función | Relación principal |
|---|---|---|
| `Products` | Catálogo, precios y existencias. | Se relaciona con líneas de venta y compras. |
| `Sales` | Cabecera de venta: fecha, medio de pago, total y cajero. | Pertenece a una sesión de caja y contiene detalles. |
| `SaleItems` | Producto, cantidad, precio y costo guardados al vender. | Une una venta con un producto. |
| `CashSessions` | Apertura, cierre y montos de caja. | Puede agrupar varias ventas. |
| `Suppliers` | Datos de proveedores. | Se relaciona con compras. |
| `Purchases` | Recepción de productos, cantidades y costos. | Vincula proveedor y producto. |
| `Users` | Usuario, hash de contraseña y rol. | Controla permisos de acceso. |

`AppDbContext` declara los `DbSet`, índices únicos y restricciones relacionales. `EnsureCreated` crea el esquema cuando el archivo o las tablas no existen; no agrega datos de ejemplo.

## SQLite y ejecución local

La aplicación usa `UseSqlite`. Localmente el archivo predeterminado es `src/Stoxx.Web/data/stoxx.db`; en Render, `STOXX_DATA_DIR=/var/data` lo guarda como `/var/data/stoxx.db` en el disco persistente.

```powershell
dotnet run --project src/Stoxx.Web/Stoxx.Web.csproj --urls http://localhost:5080
```

La suite automatizada usa bases SQLite temporales.
