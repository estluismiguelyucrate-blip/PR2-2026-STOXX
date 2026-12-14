# Manual técnico de instalación y ejecución

## Requisitos

- .NET SDK 10.
- Una instancia SQL Server accesible desde la máquina que ejecuta la aplicación (SQL Server Developer/Express, LocalDB u otra instancia compatible).
- Acceso a NuGet en la primera restauración.

La aplicación web usa Entity Framework Core con `Microsoft.EntityFrameworkCore.SqlServer`. No usa SQLite para su base de datos de negocio. Las pruebas automatizadas sí sustituyen SQL Server por SQLite para trabajar con una base desechable y aislada.

## Crear una base local

En SSMS o `sqlcmd`, ejecuta el script [sqlserver/01-create-database.sql](../../sqlserver/01-create-database.sql) con una cuenta autorizada para crear bases. El nombre predeterminado es `Stoxx`; el script solo prepara la base vacía. Al iniciar por primera vez, la aplicación crea sus tablas mediante `EnsureCreated`.

Ejemplos de cadena de conexión (usa solo el que corresponda a tu instancia):

```text
Server=.\SQLEXPRESS;Database=Stoxx;Trusted_Connection=True;TrustServerCertificate=True
Server=(localdb)\MSSQLLocalDB;Database=Stoxx;Trusted_Connection=True;TrustServerCertificate=True
```

La autenticación integrada depende de la cuenta de Windows que ejecute la aplicación y de los permisos que tenga en SQL Server. Para SQL Authentication, usa un usuario de aplicación con permisos mínimos y no pongas su contraseña en archivos versionados.

## Ejecutar localmente

El perfil Development usa `src/Stoxx.Web/appsettings.Development.json`, con conexión a SQL Server Express local (`.\SQLEXPRESS`) y base `Stoxx`. En Visual Studio selecciona el perfil `Stoxx.Web`; desde terminal ejecuta:

```powershell
dotnet restore src/Stoxx.Web/Stoxx.Web.csproj
dotnet run --project src/Stoxx.Web/Stoxx.Web.csproj --urls http://localhost:5080
```

Si tu instancia o base tiene otro nombre, define `ConnectionStrings__DefaultConnection` como variable de entorno para sobrescribir el valor de Development. La configuración de producción de Render sigue usando su secreto separado.

Abre `http://localhost:5080`. En una base vacía, crea la primera cuenta administradora con datos de prueba. No uses credenciales reales en demostraciones ni las captures en evidencias.

En Development ya se incluye una conexión local predeterminada; en otros entornos la aplicación se detiene al iniciar si falta `ConnectionStrings__DefaultConnection`. `STOXX_DATA_DIR` no configura la base SQL: guarda las claves persistentes de ASP.NET Data Protection. En local, si no se especifica, estas claves se guardan bajo `data/` en el directorio de contenido.

## Configurar Render

El servicio descrito en `render.yaml` declara `ConnectionStrings__DefaultConnection` como secreto externo (`sync: false`). En el panel de Render se debe asignar ese valor a una instancia SQL Server accesible desde el servicio. Render no proporciona por sí mismo una instancia SQL Server con esta configuración. Sin la variable válida y conectividad de red, la aplicación no puede iniciar.

El disco montado en `/var/data` conserva las claves Data Protection indicadas por `STOXX_DATA_DIR`; no contiene la base de negocio. Confirma la disponibilidad, cadena, reglas de red, persistencia y restauración de la instancia SQL Server de Render antes de la demostración. No subas secretos a GitHub.

## Esquema y cambios

El arranque ejecuta `EnsureCreatedAsync`, que crea el esquema cuando la base aún no tiene tablas. No hay migraciones EF Core en el repositorio. `EnsureCreated` no actualiza un esquema existente; para cambios futuros que deban conservar datos, incorpora migraciones versionadas y aplícalas con un procedimiento controlado.

## Ejecutar pruebas

```powershell
dotnet test tests/Stoxx.Web.Tests/Stoxx.Web.Tests.csproj --configuration Release
```

Las pruebas reemplazan `AppDbContext` por SQLite temporal. Comprueban comportamiento de endpoints sin requerir SQL Server, por lo que un resultado verde no sustituye una prueba de integración con SQL Server.

## Diagnóstico

- **Falta la cadena de conexión:** define `ConnectionStrings__DefaultConnection` antes de arrancar.
- **No conecta:** verifica nombre de host/instancia, puerto, firewall, credenciales, permisos y cifrado del servidor.
- **Login failed:** confirma que el modo de autenticación habilitado coincide con la cadena y que la cuenta tiene acceso a `Stoxx`.
- **Cambiaste entidades pero las tablas no cambian:** `EnsureCreated` no migra bases existentes. Respaldar y aplicar una estrategia de migraciones antes de actualizar el esquema.
