# STOXX

Aplicación web académica para registrar ventas, controlar inventario y consultar cierres de caja de pequeños comercios.

## Estado del proyecto

- **Proyecto:** PR2-2026-STOXX.
- **Tipo:** MVP académico en desarrollo y validación.
- **Aplicación publicada:** [stocks-con-3x.onrender.com](https://stocks-con-3x.onrender.com/). Verifica su disponibilidad y la configuración de la cuenta administradora antes de una demostración.
- **Base de datos actual:** SQLite mediante Entity Framework Core. Localmente se utiliza `stoxx.db` dentro del directorio de datos configurado; en Render se usa el disco persistente montado en `/var/data`.
- **Calidad:** consulta la [matriz de QA](QA/casos-prueba/MATRIZ_PRUEBAS_MVP.md) y las [evidencias](QA/evidencias/README.md). Distingue siempre las pruebas históricas de las ejecutadas sobre el commit actual.

## Propósito y alcance

STOXX reúne el catálogo, ventas, inventario, compras, caja y reportes diarios para reducir errores al registrar operaciones de un pequeño comercio. Está dirigido a administradores, cajeros y responsables de inventario.

El MVP no valida pagos QR con un banco, no emite facturas fiscales y no integra sistemas contables externos. El alcance y los criterios de aceptación se encuentran en [documentación del proyecto](docs/proyecto/ALCANCE_OBJETIVOS_CRITERIOS.md).

## Funcionalidades principales

- Configuración de la primera cuenta administradora, inicio de sesión y roles.
- Catálogo de productos, precios, existencias y stock mínimo.
- Registro de ventas en efectivo o QR con control de stock.
- Apertura y cierre de caja.
- Registro de proveedores y compras recibidas.
- Resumen diario y alertas de stock bajo.
- Persistencia local mediante SQLite.

## Tecnologías

- C# y ASP.NET Core 10.
- Componentes Blazor Server.
- Entity Framework Core 10 con SQLite.
- xUnit para pruebas automatizadas.
- Docker y Render para despliegue.

Para desarrollar necesitas .NET SDK 10. No hace falta instalar un servidor de base de datos para la configuración SQLite actual.

## Requisitos previos

- .NET SDK 10.
- Git para clonar el repositorio.
- Docker solo si deseas construir o ejecutar el contenedor.

## Ejecución local

1. Clona el repositorio y abre una terminal en su raíz.
2. Restaura y compila la solución:

   ```powershell
   dotnet restore STOXX.sln
   dotnet build STOXX.sln --configuration Release
   ```

3. Inicia la aplicación:

   ```powershell
   dotnet run --project src/Stoxx.Web/Stoxx.Web.csproj --urls http://localhost:5080
   ```

4. Abre [http://localhost:5080](http://localhost:5080).
5. Si la base está vacía, completa el flujo de configuración inicial de la cuenta administradora.

La variable `STOXX_DATA_DIR` permite indicar dónde guardar la base SQLite y las claves de Data Protection. No agregues contraseñas ni bases con datos personales al repositorio. Usa información ficticia para desarrollo y demostraciones.

Consulta el [manual de instalación y ejecución](docs/manuales/instalacion-y-ejecucion.md) para más detalles.

## Pruebas automatizadas

Desde la raíz del repositorio:

```powershell
dotnet test tests/Stoxx.Web.Tests/Stoxx.Web.Tests.csproj --configuration Release
```

La suite también se ejecuta en GitHub Actions mediante `.github/workflows/dotnet-ci.yml`. Revisa el resultado de la ejecución asociada al commit que deseas validar; no supongas que una ejecución anterior representa el estado actual.

## Estructura del repositorio

```text
.
├── .github/                  # CI, plantillas y propiedad de código
├── docs/                     # Arquitectura, requisitos, manuales y entregables
├── equipo/                   # Registro del equipo y responsabilidades
├── QA/                       # Casos de prueba y evidencias
├── resources/                # Recursos del proyecto
├── src/
│   └── Stoxx.Web/             # Aplicación ASP.NET Core y Blazor
│       ├── Components/        # Interfaz Blazor
│       ├── Contracts/         # Contratos de solicitudes
│       ├── Data/              # Entidades y AppDbContext
│       └── wwwroot/           # CSS, JavaScript y archivos estáticos
├── tests/
│   └── Stoxx.Web.Tests/       # Pruebas automatizadas
├── Dockerfile                 # Construcción de la imagen
├── render.yaml                # Configuración de Render
└── STOXX.sln                  # Solución .NET
```

La descripción detallada de cada carpeta está en la [guía de estructura y mejoras](docs/guia-estructura-y-mejoras.md).

## Documentación principal

- [Índice de documentación](docs/README.md).
- [Arquitectura actual](docs/arquitectura.md).
- [Guía de estructura, mantenimiento y mejoras](docs/guia-estructura-y-mejoras.md).
- [Modelo de datos](docs/modelo-de-datos.md).
- [Manual de instalación y ejecución](docs/manuales/instalacion-y-ejecucion.md).
- [Requisitos del MVP](docs/requisitos.md).
- [Matriz de pruebas](QA/casos-prueba/MATRIZ_PRUEBAS_MVP.md).
- [Evidencias de QA](QA/evidencias/README.md).
- [Entrega Demo Day](docs/entrega/README.md).
- [Lista de entrega del Hito 5](docs/entrega-hito-5.md).

## Equipo

- **Luis Miguel Yucra Terrazas:** desarrollo principal.
- **Magdiel Siomn Grandidier Alegria:** QA y documentación.
- **Heydam Matias Cespedes Hurtado:** análisis y base de datos.

Consulta [integrantes y roles](docs/equipo/integrantes-y-roles.md) para el detalle de responsabilidades.

## Contribución

Lee [CONTRIBUTING.md](CONTRIBUTING.md) antes de proponer cambios. Los cambios deben revisarse mediante pull request. La integración continua compila y ejecuta las pruebas para cambios dirigidos a `main`.

## Seguridad y licencia

Consulta [SECURITY.md](SECURITY.md) para reportar vulnerabilidades. Revisa el archivo [LICENSE](LICENSE) antes de reutilizar o distribuir el código; el estado de la licencia debe ser confirmado por el equipo.

## Notas de versión y validación

- [Notas de versión RC1](docs/RELEASE_NOTES_v1.0.0-rc.1.md).
- [Plan de cierre y madurez](docs/proyecto/PLAN_CIERRE_MADUREZ.md).
- [Seguimiento del Hito 5](docs/entrega-hito-5.md).

Los documentos y evidencias con fechas anteriores se conservan como historial. Si describen tecnologías o resultados distintos de la versión actual, utiliza el código de la rama y el commit correspondiente como referencia y actualiza la documentación cuando se vuelva a ejecutar la validación.
