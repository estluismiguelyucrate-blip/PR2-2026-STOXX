# Manual técnico de instalación y ejecución

## Requisitos

- .NET SDK 10.
- Acceso a NuGet en la primera restauración.

La aplicación web usa Entity Framework Core con `Microsoft.EntityFrameworkCore.Sqlite`. SQLite es un archivo local y no requiere instalar ni administrar un servidor de base de datos.

## Ejecutar localmente

Desde la raíz del repositorio:

```powershell
dotnet restore src/Stoxx.Web/Stoxx.Web.csproj
dotnet run --project src/Stoxx.Web/Stoxx.Web.csproj --urls http://localhost:5080
```

Abre `http://localhost:5080`. Si no defines `STOXX_DATA_DIR`, la aplicación crea la carpeta `src/Stoxx.Web/data/` y el archivo `stoxx.db` allí. En una base vacía, crea la primera cuenta administradora desde la pantalla inicial.

## Configurar almacenamiento persistente

La misma variable `STOXX_DATA_DIR` determina dónde se guarda el archivo SQLite y las claves de ASP.NET Data Protection. En Render, `render.yaml` la establece en `/var/data`, que debe estar asociado al disco persistente declarado para el servicio. La base queda en `/var/data/stoxx.db`.

Si se establece `ConnectionStrings__DefaultConnection`, su valor debe ser una cadena SQLite, por ejemplo `Data Source=C:\datos\stoxx.db`. En Render no se necesita una conexión a un servidor SQL externo.

## Esquema y cambios

Al arrancar, `EnsureCreatedAsync` crea el archivo y las tablas si no existen. No inserta datos de ejemplo y no actualiza un esquema SQLite ya existente. Para cambios futuros que deban conservar registros, incorpora migraciones versionadas y aplica un procedimiento de respaldo antes de actualizarlas.

## Ejecutar pruebas

```powershell
dotnet test tests/Stoxx.Web.Tests/Stoxx.Web.Tests.csproj --configuration Release
```

Las pruebas usan una base SQLite temporal aislada; no modifican el archivo local ni la base persistente de Render.

## Diagnóstico

- **No crea la base:** confirma que el proceso tenga permiso de escritura en `STOXX_DATA_DIR`.
- **No conserva datos en Render:** confirma que `/var/data` esté montado en el disco persistente del servicio y que `STOXX_DATA_DIR=/var/data`.
- **Cambiaste entidades pero las tablas no cambian:** `EnsureCreated` no migra bases existentes. Respalda el archivo y agrega una estrategia de migraciones antes de actualizar el esquema.
