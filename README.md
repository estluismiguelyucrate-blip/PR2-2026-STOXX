# STOXX

Aplicación web académica para registrar ventas, controlar inventario y consultar cierres de caja de pequeños comercios.

## Estado

- **Entrega en Moodle:** consulta [`PROGRAMACION.md`](PROGRAMACION.md) para compartir el enlace del repositorio y adjuntar el informe individual.
- **Proyecto:** PR2-2026-STOXX.
- **Tipo:** MVP académico en desarrollo y validación.
- **Aplicación publicada:** [stocks-con-3x.onrender.com](https://stocks-con-3x.onrender.com/). La [nota rápida de acceso para la demostración](DEMO_STOXX.txt) permite compartir el enlace; la disponibilidad y la configuración de la cuenta administradora deben verificarse antes de cada demostración.
- **Base de datos:** la aplicación web usa SQLite mediante Entity Framework Core. Localmente crea `src/Stoxx.Web/data/stoxx.db`; en Render usa el disco persistente montado en `/var/data`.
- **Estado de calidad:** los resultados históricos y la reejecución local TC-01–TC-13 se distinguen en la [matriz de QA](QA/casos-prueba/MATRIZ_PRUEBAS_MVP.md) y [E-13](QA/evidencias/E-13-pruebas-hito5-local-2026-12-15.md). No acreditan la versión desplegada en Render.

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
- Persistencia en SQLite.

## Tecnologías y requisitos

- C# y ASP.NET Core 10 con componentes Blazor Server.
- .NET SDK 10 para desarrollo y pruebas.
- SQLite mediante Entity Framework Core 10 y el proveedor `Microsoft.EntityFrameworkCore.Sqlite`.
- Docker para la publicación configurada en Render.

El repositorio contiene una aplicación web ASP.NET Core y un proyecto de pruebas; no contiene una aplicación C# de consola independiente. SQLite persiste en `data/stoxx.db` bajo el directorio de datos configurado.

Para ejecutar localmente necesitas .NET SDK 10; no hace falta instalar un servidor de base de datos. Consulta el [manual técnico de instalación](docs/manuales/instalacion-y-ejecucion.md). En el primer inicio, Entity Framework Core crea las tablas con `EnsureCreated` si el archivo de base aún no existe.

## Ejecución local

1. Instala el [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).
2. Clona el repositorio y abre una terminal en su raíz.
3. Ejecuta:

   ```powershell
   dotnet build STOXX.sln --configuration Release
   dotnet run --project src/Stoxx.Web/Stoxx.Web.csproj --urls http://localhost:5080
   ```

4. La aplicación crea automáticamente la base `data/stoxx.db` bajo su directorio de datos. En Render, `STOXX_DATA_DIR=/var/data` apunta al disco persistente.
5. Abre [http://localhost:5080](http://localhost:5080). En una base vacía, completa el flujo de configuración inicial de la cuenta administradora.

`STOXX_DATA_DIR` indica dónde guardar la base SQLite y las claves de protección de datos. No agregues contraseñas ni bases con datos personales al repositorio. Usa información ficticia para desarrollo y demostraciones.

### Pruebas

Ejecuta la suite de pruebas automatizadas desde la raíz:

```powershell
dotnet test tests/Stoxx.Web.Tests/Stoxx.Web.Tests.csproj --configuration Release
```

La matriz de [pruebas manuales](QA/casos-prueba/MATRIZ_PRUEBAS_MVP.md) indica cómo registrar fecha, entorno, responsable, versión y evidencia. No marques como aprobada una prueba que no se haya ejecutado.

## Documentación

- [Entrega Demo Day](docs/entrega/README.md): presentación final, video narrado, subtítulos, guion para la demostración, resumen de tablas principales e informe individual para Moodle.
- [Índice de documentación](docs/README.md): guía de ubicación de alcance, requisitos, arquitectura, datos, planificación, diagramas, manuales y equipo.
- [Manual de usuario](MANUAL_USUARIO.md), [arquitectura](docs/arquitectura.md), [modelo de datos](docs/modelo-de-datos.md) y [manual de instalación y ejecución](docs/manuales/instalacion-y-ejecucion.md).
- [Lista de entrega del Hito 5](docs/entrega-hito-5.md).
- [Informe individual de aportes verificables de Luis Miguel](docs/equipo/aportes-individuales-luis-miguel.md) y [contribución de Heydam](docs/equipo/aportes-individuales-heydam-matias-cespedes-hurtado.md); el commit de Heydam aún no se ha publicado.
- [Criterios de cierre y madurez](docs/proyecto/PLAN_CIERRE_MADUREZ.md).
- [Planificación y cronograma de cierre](docs/planificacion/CRONOGRAMA_MADUREZ.md) y [seguimiento del Gantt](docs/gantt/seguimiento.md).
- [Responsabilidades y riesgos](docs/gestion/RIESGOS_Y_RESPONSABILIDADES.md).
- [Matriz de pruebas](QA/casos-prueba/MATRIZ_PRUEBAS_MVP.md) y [cómo guardar evidencias](QA/evidencias/README.md).
- [Documento del proyecto](docs/proyecto/Proyecto_Programa_Unido_con_Gantt_actualizado.pdf), [presentación final STOXX](docs/entrega/presentacion/Presentacion-STOXX-Defensa-Final.pptx), [video](docs/entrega/video/STOXX-Presentacion-Web.mp4) y [Gantt editable](docs/gantt/Diagrama_Gantt_tabla.xlsx). Consulta la nota sobre discrepancias técnicas en el [plan de cierre](docs/proyecto/PLAN_CIERRE_MADUREZ.md).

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
- [Borrador no publicado de v1.0.0](docs/RELEASE_NOTES_v1.0.0.md) enumera las comprobaciones que faltan para la release final.
- Issue de seguimiento para los recorridos manuales pendientes: [QA RC1, TC-02 a TC-13](https://github.com/estluismiguelyucrate-blip/PR2-2026-STOXX/issues/2).
- En una ejecución local sobre el commit 43e92ee5fd6be45bb8458b4ea615f2b32f48af64, publicado en `origin/integration/sqlite-delivery`, la suite automatizada se verificó en Release: **12 aprobadas, 0 fallidas y 0 omitidas**. Incluye siete pruebas unitarias de MoneyLimits y cinco pruebas de integración con SQLite temporal; el registro está en [E-12](QA/evidencias/E-12-pruebas-automatizadas-2026-12-15.md). Este commit aún no tiene una ejecución de CI en GitHub. TC-01–TC-13 se reejecutaron localmente en SQLite aislado según E-13; el despliegue y la persistencia en Render siguen sin verificarse.
