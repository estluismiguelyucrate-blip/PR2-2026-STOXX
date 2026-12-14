# E-11 — Reejecución de pruebas automatizadas

**Fecha:** 14-12-2026<br/>
**Entorno:** Windows, .NET SDK 10, configuración Release<br/>
**Versión probada:** `51b7512` (`main`), estado de código fuente igual al commit evaluado.<br/>
**Comando:** `dotnet test tests/Stoxx.Web.Tests/Stoxx.Web.Tests.csproj --configuration Release --verbosity minimal`

## Resultado

- Compilación de `Stoxx.Web`: aprobada, sin errores ni advertencias reportadas.
- Pruebas aprobadas: 5.
- Fallidas: 0.
- Omitidas: 0.

## Alcance

La suite verifica el endpoint de salud, configuración inicial de administrador, inicio de sesión y restricciones de autorización. La fábrica de pruebas usa SQLite temporal. Por lo tanto, esta ejecución acredita esas pruebas automatizadas en el commit indicado, pero no prueba el proveedor SQL Server ni los flujos de negocio contra SQL Server. Para SQL Server local, consulta [E-10](E-10-sqlserver-local-2026-12-13.md); para las limitaciones de Render, revisa el [estado de la entrega](../../entrega-hito-5.md).
