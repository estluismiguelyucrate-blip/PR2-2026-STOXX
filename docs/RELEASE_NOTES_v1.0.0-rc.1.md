# STOXX v1.0.0-rc.1

## Alcance

MVP web académico para catálogo e inventario, ventas en efectivo/QR, compras, caja y reportes diarios. ASP.NET Core 10, Blazor Server y SQL Server.

## Preparación

- Requisito local: .NET 10 SDK.
- Ejecutar: `dotnet run --project src/Stoxx.Web/Stoxx.Web.csproj --urls http://localhost:5080`.
- Abrir `http://localhost:5080` y crear la primera cuenta administradora en una base vacía.
- La aplicación usa SQL Server desde `ConnectionStrings:DefaultConnection` y crea las tablas al iniciar si la base está vacía. `STOXX_DATA_DIR` conserva las claves de protección de datos. Para demostración usar datos ficticios.
- La conexión de Render requiere configurar `ConnectionStrings__DefaultConnection` como variable secreta con una instancia SQL Server disponible.
- La URL de Render, configuración de administrador y disponibilidad deben confirmarse antes de presentar.

## Verificación efectuada

- Suite local en clon limpio: `dotnet test tests/Stoxx.Web.Tests/Stoxx.Web.Tests.csproj --configuration Release`: 5 aprobadas, 0 fallidas, 0 omitidas.
- CI registrado previamente para el commit base: correcto.
- La matriz QA registra TC-01 aprobado en Render y TC-02–TC-13 pendientes; véase [issue #2](https://github.com/estluismiguelyucrate-blip/PR2-2026-STOXX/issues/2). Un recorrido HTTP local anterior se documenta por separado y no sustituye esa matriz.

## Límites conocidos

- No valida pagos QR con un banco, no emite facturas fiscales y no integra contabilidad externa.
- Las pruebas manuales de creación inicial, roles, operaciones, cierres, reportes y persistencia en Render requieren ejecución y evidencia por el equipo.
- La licencia todavía necesita aprobación del equipo; revisar `LICENSE` antes de redistribuir.
- Esta es una Release Candidate y no declara aprobados los casos manuales pendientes.
