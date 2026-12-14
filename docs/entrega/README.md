# Entrega Demo Day — STOXX

Esta carpeta reúne los archivos finales para presentar y entregar STOXX. El repositorio oficial incluye el código fuente, la documentación técnica, la presentación, el video de demostración y el informe individual solicitado.

## Entregables

| Elemento | Archivo | Uso |
|---|---|---|
| Presentación de defensa | [Presentacion-STOXX-Defensa-Final.pptx](presentacion/Presentacion-STOXX-Defensa-Final.pptx) | Exponer el propósito, los módulos web, el flujo de venta y la conexión del proyecto con SQL Server. |
| Video de demostración web | [STOXX-Presentacion-Web.mp4](video/STOXX-Presentacion-Web.mp4) | Recorrido narrado de la funcionalidad web. Duración: 3 min 43 s. |
| Subtítulos | [STOXX-Presentacion-Web-subtitulos.srt](video/STOXX-Presentacion-Web-subtitulos.srt) | Archivo accesible que acompaña el video. |
| Aportes individuales | [Informe PDF para adjuntar](informe/Informe-aportes-individuales-Luis-Miguel.pdf) y [fuente Markdown](informe/aportes-individuales-luis-miguel.md) | Informe personal de Luis Miguel Yucra Terrazas con enlaces a contribuciones rastreables en Git. |
| Código del producto | [src/Stoxx.Web](../../src/Stoxx.Web) | Aplicación web ASP.NET Core y Blazor Server. |
| Documentación técnica | [índice de documentación](../README.md) | Arquitectura, ejecución, modelo de datos, QA y guía de usuario. |

## Correspondencia con la rúbrica de defensa

| Criterio | Evidencia organizada en el repositorio | Alcance que se explica en la defensa |
|---|---|---|
| Implementación técnica | Código en [`src/Stoxx.Web`](../../src/Stoxx.Web), arquitectura y [esquema SQL Server](../../sqlserver/01-create-database.sql). | POO, validaciones de venta, manejo de errores y configuración de persistencia; no declarar una prueba que no se ejecutó. |
| Calidad del producto | [Video web de 3:42](video/STOXX-Presentacion-Web.mp4), capturas funcionales y guía de demostración. | El video recorre pantallas reales; la rúbrica también pide una demostración en vivo durante la exposición. |
| Defensa técnica individual | [Presentación final](presentacion/Presentacion-STOXX-Defensa-Final.pptx) y [guía de tablas y flujo](#tablas-principales-para-defender-el-proyecto). | Explicar el código propio y seguir el recorrido de venta, actualización de stock y cierre. |
| GitHub y aportes individuales | [Informe individual PDF](informe/Informe-aportes-individuales-Luis-Miguel.pdf) y [fuente Markdown](informe/aportes-individuales-luis-miguel.md). | Los commits enlazados son verificables. La release final de `v1.0.0` queda pendiente hasta completar los criterios QA indicados en [Entrega Hito 5](../entrega-hito-5.md). |
| Documentación | [README raíz](../../README.md), [manual de usuario](../../MANUAL_USUARIO.md), [manual técnico](../manuales/instalacion-y-ejecucion.md) e índice de documentación. | Un tercero encuentra requisitos, configuración, instalación, uso y estructura de datos. |
| Pruebas y aceptación | [Matriz QA](../../QA/casos-prueba/MATRIZ_PRUEBAS_MVP.md), [E-10 SQL Server local](../../QA/evidencias/E-10-sqlserver-local-2026-12-13.md), [E-11 pruebas automatizadas](../../QA/evidencias/E-11-pruebas-automatizadas-2026-12-14.md). | Separar resultados históricos SQLite, pruebas automatizadas actuales, conexión/esquema local SQL Server y lo que falta verificar en Render. |
| Presentación y mercado | [Presentación final](presentacion/Presentacion-STOXX-Defensa-Final.pptx), [video](video/STOXX-Presentacion-Web.mp4) y [costos y viabilidad](../presentacion/costos-y-viabilidad.md). | La presentación aborda producto, valor, costos estimados y viabilidad; el video se concentra en el uso de la web. |

## Qué entregar en Moodle

La modalidad indicada para esta actividad es individual en Moodle. Comparte el [repositorio oficial](https://github.com/estluismiguelyucrate-blip/PR2-2026-STOXX) y adjunta el [informe individual en PDF](informe/Informe-aportes-individuales-Luis-Miguel.pdf). El video, la presentación y la documentación quedan disponibles desde este repositorio. El día de la defensa realiza también el recorrido funcional en vivo que aparece en el guion siguiente.

## Guion de demostración en vivo

1. Presenta STOXX como una aplicación web para ventas e inventario de pequeños comercios.
2. Inicia sesión y muestra los roles y el resumen del día.
3. Abre **Productos** y explica código, costo, precio, existencias y mínimo de stock.
4. Abre o confirma una caja, registra una venta y muestra el total antes de confirmarla.
5. Explica que la operación valida cantidades y existencias; una venta persiste su encabezado y sus detalles, y descuenta el stock dentro de una transacción.
6. Muestra compras y proveedores, y cómo recibir una compra incrementa existencias.
7. Cierra caja y explica efectivo esperado, monto contado y diferencia.
8. Abre reportes y termina mostrando en el código dónde se configura EF Core con `UseSqlServer`.

Usa datos ficticios para la exposición. La aplicación desplegada y sus credenciales deben comprobarse antes del evento. El código configura SQL Server, pero el repositorio no contiene el secreto de conexión de Render ni permite certificar por sí solo qué proveedor usa la instancia actualmente desplegada; revisa la nota de estado en el [README principal](../../README.md).

## Tablas principales para defender el proyecto

Las clases de entidad y el contexto están en `src/Stoxx.Web/Data/Entities.cs` y `src/Stoxx.Web/Data/AppDbContext.cs`.

| Tabla / entidad | Función | Relación principal |
|---|---|---|
| `Products` | Catálogo, precios, existencias y umbral de stock bajo. | Se relaciona con líneas de venta y compras. |
| `Sales` | Encabezado de venta: fecha, medio de pago, total y cajero. | Pertenece a una sesión de caja; contiene líneas de venta. |
| `SaleItems` | Producto, cantidad, precio y costo unitario guardados al vender. | Une una venta con un producto. |
| `CashSessions` | Apertura y cierre, montos y responsables. | Una sesión puede agrupar varias ventas. |
| `Suppliers` | Datos de proveedores. | Se relaciona con compras. |
| `Purchases` | Recepción de productos, cantidades y costos. | Vincula proveedor y producto. |
| `Users` | Nombre de usuario, hash de contraseña y rol. | Identidad usada por los módulos con permisos. |

`AppDbContext` declara los `DbSet`, índices únicos para nombre de usuario y código de producto, precisión decimal para dinero y restricciones de borrado para conservar referencias históricas. Consulta el [modelo de datos completo](../modelo-de-datos.md) para el diagrama y las decisiones adicionales.

## SQL Server y ejecución local

La aplicación web registra `UseSqlServer` en `src/Stoxx.Web/Program.cs`. El perfil Development ya apunta a `.\SQLEXPRESS`, base `Stoxx`, desde `src/Stoxx.Web/appsettings.Development.json`. Si necesitas otra instancia, puedes sustituirla con una variable de entorno:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=MI_INSTANCIA;Database=Stoxx;Trusted_Connection=True;TrustServerCertificate=True"
dotnet run --project src/Stoxx.Web/Stoxx.Web.csproj --urls http://localhost:5080
```

Luego abre `http://localhost:5080`. La guía completa de requisitos, configuración y diagnóstico está en [instalación y ejecución](../manuales/instalacion-y-ejecucion.md). No subas credenciales ni cadenas privadas al repositorio.

## Estado de comprobaciones

La documentación distingue las pruebas históricas de SQLite de la evidencia nueva para SQL Server. Revisa [E-10: verificación local de SQL Server](../../QA/evidencias/E-10-sqlserver-local-2026-12-13.md) y la [matriz QA](../../QA/casos-prueba/MATRIZ_PRUEBAS_MVP.md). Que el código tenga `UseSqlServer` no demuestra que Render esté conectado a SQL Server: esa verificación necesita acceso al entorno y a su configuración privada.
