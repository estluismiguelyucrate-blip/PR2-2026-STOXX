# Arquitectura actual

Este documento describe los componentes presentes en `src/Stoxx.Web`. Las funciones no implementadas o no verificadas no se presentan como terminadas.

## Componentes

- **Interfaz:** Blazor Server y recursos estáticos en `src/Stoxx.Web/Components` y `wwwroot`.
- **Aplicación y API:** ASP.NET Core configura autenticación por cookie, autorización, rutas HTTP y manejo de errores en `Program.cs`.
- **Persistencia:** Entity Framework Core con SQL Server y `AppDbContext`; las tablas se crean al iniciar si la base está vacía.
- **Pruebas:** proyecto xUnit con `Microsoft.AspNetCore.Mvc.Testing` en `tests/Stoxx.Web.Tests`.
- **Integración continua:** `.github/workflows/dotnet-ci.yml` restaura, compila y ejecuta pruebas en GitHub Actions.
- **Despliegue:** `Dockerfile` publica la aplicación en el puerto 10000. `render.yaml` declara el servicio y un disco persistente montado en `/var/data`.

## Recorrido de una solicitud

1. El navegador carga la interfaz y envía solicitudes a los endpoints `/api/*`.
2. ASP.NET Core valida autenticación y autorización en las rutas protegidas.
3. Los manejadores de rutas validan la operación y usan `AppDbContext` para consultar o guardar datos.
4. Entity Framework Core persiste los cambios en SQL Server. Las pruebas automatizadas reemplazan el proveedor por SQLite en memoria/archivo temporal; no prueban la conexión productiva SQL Server.

## Decisiones y límites documentados

- `ConnectionStrings:DefaultConnection` selecciona el servidor y la base SQL Server. En Render se entrega como variable secreta `ConnectionStrings__DefaultConnection`. `STOXX_DATA_DIR` almacena las claves de protección de datos, no la base SQL.
- En Render, el volumen de `/var/data` debe mantenerse asociado al servicio para conservar base y claves entre reinicios.
- La autenticación usa cookies de sesión y hashes de contraseña. Los nombres de roles son `Admin`, `Cajero` e `Inventario`.
- El modelo actual usa `EnsureCreated`; no se observan migraciones de Entity Framework en el repositorio. Para cambios futuros de esquema que deban conservar datos se recomienda incorporar migraciones versionadas.
- El registro de ventas por QR no se integra con un banco ni confirma pagos externos.

Para el esquema persistido, consulta el [modelo de datos](modelo-de-datos.md) y su [diagrama](diagramas/modelo-de-datos.md). Para iniciar el sistema, sigue el [manual](manuales/instalacion-y-ejecucion.md).
