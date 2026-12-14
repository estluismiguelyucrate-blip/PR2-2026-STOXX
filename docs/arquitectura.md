# Arquitectura actual

Este documento describe la versión actual del código de `src/Stoxx.Web`.

## Componentes

- **Interfaz:** Blazor Server y recursos estáticos en `src/Stoxx.Web/Components` y `wwwroot`.
- **Aplicación y API:** ASP.NET Core configura autenticación por cookie, autorización, rutas HTTP y manejo de errores en `Program.cs`.
- **Persistencia:** Entity Framework Core con SQLite y `AppDbContext`; las tablas se crean al iniciar si todavía no existen.
- **Pruebas:** proyecto xUnit con `Microsoft.AspNetCore.Mvc.Testing` y SQLite temporal.
- **Integración continua:** `.github/workflows/dotnet-ci.yml` restaura, compila y ejecuta pruebas en GitHub Actions.
- **Despliegue:** `Dockerfile` publica la aplicación en el puerto 10000. `render.yaml` declara un disco persistente montado en `/var/data`.

## Recorrido de una solicitud

1. El navegador carga la interfaz y envía solicitudes a los endpoints `/api/*`.
2. ASP.NET Core valida autenticación y autorización en las rutas protegidas.
3. Los manejadores validan la operación y usan `AppDbContext` para consultar o guardar datos.
4. Entity Framework Core persiste los cambios en el archivo `stoxx.db`.

## Persistencia y límites

- Localmente, la base predeterminada es `src/Stoxx.Web/data/stoxx.db`.
- En Render, `STOXX_DATA_DIR=/var/data` guarda `stoxx.db` y las claves Data Protection en el disco persistente declarado por `render.yaml`.
- `ConnectionStrings:DefaultConnection` puede sobrescribir la ruta del archivo, pero no hace falta configurar un servidor de base de datos.
- El modelo usa `EnsureCreated`; no hay migraciones EF Core. Para cambios futuros que deban conservar datos se recomienda incorporar migraciones versionadas.
- La autenticación usa cookies y hashes de contraseña. Los roles son `Admin`, `Cajero` e `Inventario`.
- El registro de ventas por QR no se integra con un banco ni confirma pagos externos.

Para el esquema persistido, consulta el [modelo de datos](modelo-de-datos.md) y su [diagrama](diagramas/modelo-de-datos.md). Para iniciar el sistema, sigue el [manual](manuales/instalacion-y-ejecucion.md).
