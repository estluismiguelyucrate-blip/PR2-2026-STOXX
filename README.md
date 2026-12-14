# STOXX

Aplicación web académica para registrar ventas, controlar inventario y consultar cierres de caja de pequeños comercios.

## Estado

- **Entrega en Moodle:** consulta [`PROGRAMACION.md`](PROGRAMACION.md) para compartir el enlace del repositorio y adjuntar el informe individual.
- **Proyecto:** PR2-2026-STOXX.
- **Tipo:** MVP académico en desarrollo y validación.
- **Aplicación publicada:** [stocks-con-3x.onrender.com](https://stocks-con-3x.onrender.com/). La [nota rápida de acceso para la demostración](DEMO_STOXX.txt) permite compartir el enlace; la disponibilidad y la configuración de la cuenta administradora deben verificarse antes de cada demostración.
- **Base de datos:** el código actual de la aplicación web usa SQL Server mediante Entity Framework Core. Render debe tener configurada la variable secreta `ConnectionStrings__DefaultConnection` con acceso a una instancia SQL Server. El repositorio no incluye esa credencial ni permite confirmar desde aquí el estado actual de Render.
- **Estado de calidad:** los resultados históricos están descritos en la [matriz de QA](QA/casos-prueba/MATRIZ_PRUEBAS_MVP.md) y en [E-09](QA/evidencias/E-09-pruebas-manuales-2026-12-06.md). Esas pruebas se realizaron antes del cambio de proveedor y no demuestran que SQL Server haya sido validado.

## Propósito y alcance

STOXX reúne el catálogo, ventas, inventario, compras, caja y reportes diarios para reducir errores al registrar operaciones de un pequeño comercio. Está dirigido a administradores, cajeros y responsables de inventario. El MVP no valida pagos QR con un banco, no emite facturas fiscales y no integra sistemas contables externos.

Las [metas, usuarios, límites y criterios de aceptación](docs/proyecto/ALCANCE_OBJETIVOS_CRITERIOS.md) y los [requisitos verificables](docs/requisitos.md) describen el alcance acordado para revisión del equipo.

## Equipo

- **Luis Miguel Yucra Terrazas:** desarrollo principal.
- **Magdiel Siomn Grandidier Alegria:** QA y documentación.
- **Heydam Matias Cespedes Hurtado:** análisis y base de datos.

El detalle de responsabilidades está en [documentación del equipo](docs/equipo/integrantes-y-roles.md).

## Funcionalidades principales

- Configuración de la primera cuenta administradora, inicio de sesión y roles.
- Catálogo de productos, precios, existencias y stock mínimo.
- Registro de ventas en efectivo o QR con control de stock.
- Apertura y cierre de caja, incluyendo efectivo esperado y diferencia.
- Registro de proveedores y compras recibidas que aumentan el inventario.
- Resumen diario, alertas de stock bajo y totales por forma de pago.
- Persistencia en SQL Server.

## Tecnologías y requisitos

- C# y ASP.NET Core 10 con componentes Blazor Server.
- .NET SDK 10 para desarrollo y pruebas.
- SQL Server mediante Entity Framework Core 10 y el proveedor `Microsoft.EntityFrameworkCore.SqlServer`.
- Docker para la publicación configurada en Render.

El repositorio contiene un ejecutable web ASP.NET Core y un proyecto de pruebas; no contiene una aplicación C# de consola independiente. En el perfil de desarrollo de Visual Studio, la aplicación usa por defecto `.\SQLEXPRESS` y la base `Stoxx`; Render debe apuntar a una instancia SQL Server accesible.

Para ejecutar localmente necesitas una instancia SQL Server y una cadena de conexión. Consulta el [manual técnico de instalación](docs/manuales/instalacion-y-ejecucion.md). En el primer inicio, Entity Framework Core crea las tablas con `EnsureCreated` si la base está vacía.

## Ejecución local

1. Instala el [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).
2. Clona el repositorio. Para abrirlo en Visual Studio, usa **Archivo → Abrir → Proyecto o solución** y selecciona `STOXX.sln` en la raíz. En el Explorador de soluciones, `Program.cs` aparece dentro de `src/Stoxx.Web`.
3. Para ejecutarlo desde terminal, abre una terminal en la raíz y ejecuta:

   ```powershell
   dotnet run --project src/Stoxx.Web/Stoxx.Web.csproj --urls http://localhost:5080
   ```

4. Con el perfil **Stoxx.Web** de Visual Studio o `dotnet run`, el entorno Development toma la conexión predeterminada de `src/Stoxx.Web/appsettings.Development.json`. Si usas otra instancia, define `ConnectionStrings__DefaultConnection` para sobrescribirla. No guardes secretos en ese archivo.
5. Abre [http://localhost:5080](http://localhost:5080). En una base vacía, completa el flujo de configuración inicial de la cuenta administradora.

`STOXX_DATA_DIR` guarda las claves de protección de datos; la base está en el servidor SQL configurado, no en ese directorio. No agregues contraseñas, cadenas de conexión ni datos reales al repositorio. Usa información ficticia para desarrollo y demostraciones.

### Pruebas

Ejecuta la suite de pruebas automatizadas desde la raíz:

```powershell
dotnet test tests/Stoxx.Web.Tests/Stoxx.Web.Tests.csproj --configuration Release
```

La matriz de [pruebas manuales](QA/casos-prueba/MATRIZ_PRUEBAS_MVP.md) indica cómo registrar fecha, entorno, responsable, versión y evidencia. No marques como aprobada una prueba que no se haya ejecutado.

## Documentación

- [Entrega Demo Day](docs/entrega/README.md): presentación final, video narrado, subtítulos, guion para la demostración, resumen de tablas principales e informe individual para Moodle.
- [Índice de documentación](docs/README.md): guía de ubicación de alcance, requisitos, arquitectura, datos, planificación, diagramas, manuales y equipo.
- [Arquitectura](docs/arquitectura.md), [modelo de datos](docs/modelo-de-datos.md) y [manual de ejecución local](docs/manuales/instalacion-y-ejecucion.md).
- [Script SQL Server para preparar una base vacía](sqlserver/01-create-database.sql) y [lista de entrega del Hito 5](docs/entrega-hito-5.md).
- [Informe individual de aportes verificables](docs/equipo/aportes-individuales-luis-miguel.md).
- [Criterios de cierre y madurez](docs/proyecto/PLAN_CIERRE_MADUREZ.md).
- [Planificación y cronograma de cierre](docs/planificacion/CRONOGRAMA_MADUREZ.md) y [seguimiento del Gantt](docs/gantt/seguimiento.md).
- [Responsabilidades y riesgos](docs/gestion/RIESGOS_Y_RESPONSABILIDADES.md).
- [Matriz de pruebas](QA/casos-prueba/MATRIZ_PRUEBAS_MVP.md) y [cómo guardar evidencias](QA/evidencias/README.md).
- [Documento del proyecto](docs/proyecto/Proyecto_Programa_Unido_con_Gantt_actualizado.pdf), [presentación final STOXX](docs/entrega/presentacion/Presentacion-STOXX-Defensa-Final.pptx), [presentación Hito 5 SQL Server](docs/presentacion/Presentacion-Hito-5-SQLServer.pptx), [video de demostración](docs/entrega/video/STOXX-Presentacion-Web.mp4) y [Gantt editable](docs/gantt/Diagrama_Gantt_tabla.xlsx). Se conservaron las fuentes originales; consulta la nota sobre discrepancias técnicas en el [plan de cierre](docs/proyecto/PLAN_CIERRE_MADUREZ.md).

## Estructura del repositorio

```text
.
├── .github/                 # CI, plantillas y propiedad de código
├── docs/                    # Documentación del producto, arquitectura y equipo
├── equipo/                  # Registro fuente de integrantes y responsabilidades
├── QA/                      # Casos de prueba y evidencias reales
├── src/Stoxx.Web/           # Aplicación ASP.NET Core
├── tests/Stoxx.Web.Tests/   # Pruebas automatizadas
├── Dockerfile               # Imagen para despliegue
└── render.yaml              # Configuración de Render
```

## Contribución

Lee [CONTRIBUTING.md](CONTRIBUTING.md) antes de proponer cambios. Los cambios se revisan mediante pull request; el flujo de integración continua compila y ejecuta la suite de pruebas para cambios dirigidos a `main`.

## Seguridad y licencia

Consulta [SECURITY.md](SECURITY.md) para reportar vulnerabilidades. La licencia del proyecto todavía debe ser seleccionada y aprobada por el equipo; revisa [LICENSE](LICENSE) antes de reutilizar o distribuir el código.

## Preparación RC1 y QA

- [Notas de versión v1.0.0-rc.1](docs/RELEASE_NOTES_v1.0.0-rc.1.md) documentan dependencias, ejecución y estado real de validación.
- Issue de seguimiento para los recorridos manuales pendientes: [QA RC1, TC-02 a TC-13](https://github.com/estluismiguelyucrate-blip/PR2-2026-STOXX/issues/2).
- En el clon limpio, la suite automatizada se ejecutó en Release con **5 aprobadas, 0 fallidas y 0 omitidas**. La matriz manual mantiene sus 12 casos restantes pendientes de ejecución/evidencia.
