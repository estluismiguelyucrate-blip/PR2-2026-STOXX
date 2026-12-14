# STOXX v1.0.0-rc.1

## Alcance

MVP web académico para catálogo e inventario, ventas en efectivo/QR, compras, caja y reportes diarios. ASP.NET Core 10, Blazor Server y SQLite mediante Entity Framework Core.

## Preparación

- Requisito local: .NET 10 SDK.
- Ejecutar: `dotnet run --project src/Stoxx.Web/Stoxx.Web.csproj --urls http://localhost:5080`.
- Abrir `http://localhost:5080` y crear la primera cuenta administradora en una base vacía.
- Localmente la base se crea en `src/Stoxx.Web/data/stoxx.db` (o bajo `STOXX_DATA_DIR` si se define).
- En Render, `STOXX_DATA_DIR=/var/data` guarda `stoxx.db` en el disco persistente.
- La URL pública y la persistencia tras reinicio deben comprobarse antes de presentar.

## Verificación efectuada

- Los resultados de QA anteriores están fechados y ligados a commits previos; consulta la [matriz QA](../QA/casos-prueba/MATRIZ_PRUEBAS_MVP.md).
- La evidencia E-10 corresponde a una configuración anterior de SQL Server y no acredita la configuración SQLite actual.
- El endpoint público `/api/health` no prueba por sí solo la persistencia de los datos.

## Límites conocidos

- No valida pagos QR con un banco, no emite facturas fiscales y no integra contabilidad externa.
- `EnsureCreated` crea tablas, pero no inserta datos de ejemplo ni actualiza un esquema SQLite existente.
- La licencia todavía necesita aprobación del equipo; revisar `LICENSE` antes de redistribuir.
- Esta es una Release Candidate y no declara aprobados los casos manuales pendientes.
