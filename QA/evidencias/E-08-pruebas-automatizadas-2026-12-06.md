# E-08 - Ejecución automatizada local de STOXX

- **Fecha:** 6 de diciembre de 2026
- **Entorno:** clon limpio de `PR2-2026-STOXX`, Windows x64, .NET SDK 10.0.401
- **Comando:** `dotnet test tests/Stoxx.Web.Tests/Stoxx.Web.Tests.csproj --configuration Release`
- **Resultado:** 5 aprobadas, 0 fallidas, 0 omitidas
- **Alcance:** health check, alta inicial de administrador, inicio de sesión, rechazo sin autenticación y restricción de gestión de usuarios para el rol cajero.

La salida se obtuvo al ejecutar la suite desde una copia local del repositorio. Las cinco pruebas no equivalen a los recorridos manuales del MVP. En `QA/casos-prueba/MATRIZ_PRUEBAS_MVP.md`, TC-01 es la única prueba manual registrada como aprobada y TC-02 a TC-13 siguen pendientes de ejecución/evidencia. No se adjuntan capturas ficticias ni se afirma que esas pruebas manuales hayan pasado.
