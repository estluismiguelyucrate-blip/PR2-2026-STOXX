# E-10 — Arranque local con SQL Server

**Fecha:** 13-12-2026<br/>
**Entorno:** Windows, SQL Server 2025 Express (`.\SQLEXPRESS`), ASP.NET Core 10 local<br/>
**Versión de código:** repositorio `PR2-2026-STOXX`, commit `e34e472` de migración a SQL Server.<br/>
**Datos:** no se creó ninguna cuenta ni registro comercial durante esta comprobación.

## Procedimiento y resultado

1. Se confirmó la instancia SQL Server con `sqlcmd -S .\SQLEXPRESS -E` y una consulta de versión. **Aprobado:** respondió SQL Server 2025 Express.
2. Se ejecutó `sqlserver/01-create-database.sql`. **Aprobado:** la base `Stoxx` quedó `ONLINE`; el script no elimina ni recrea una base existente.
3. Se inició `src/Stoxx.Web` con `ConnectionStrings__DefaultConnection` apuntando a `.SQLEXPRESS`. **Aprobado:** ASP.NET Core arrancó y Entity Framework Core ejecutó `EnsureCreatedAsync`.
4. Se consultaron los nombres de las tablas de `Stoxx`. **Aprobado:** `CashSessions`, `Products`, `Purchases`, `SaleItems`, `Sales`, `Suppliers` y `Users` estaban presentes.
5. Se consultó `/api/health` en `http://127.0.0.1:5080/api/health`. **Aprobado:** HTTP 200, `{"status":"ok"}`.
6. Se ejecutó la suite `dotnet test tests/Stoxx.Web.Tests/Stoxx.Web.Tests.csproj --configuration Release --verbosity minimal`. **Aprobado:** 5 de 5 pruebas. La fábrica de pruebas sustituye el proveedor por SQLite temporal; este resultado valida endpoints, no la integración con SQL Server.

## Alcance y limitaciones

Esta ejecución verifica conexión SQL Server, creación inicial del esquema y disponibilidad HTTP local. No ejercita ventas, compras, caja, permisos o persistencia de transacciones mediante SQL Server; tampoco verifica la base o el commit actualmente desplegados en Render. No se cambió ni publicó configuración privada de Render.\n