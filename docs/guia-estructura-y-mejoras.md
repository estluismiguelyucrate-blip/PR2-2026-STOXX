# Guía de estructura, mantenimiento y mejoras

Este documento complementa la [arquitectura actual](arquitectura.md). Distingue lo que ya existe de las mejoras recomendadas para evitar presentar como implementado algo que todavía está pendiente.

## 1. Estructura actual

| Ruta | Responsabilidad |
|---|---|
| `.github/workflows/` | Automatización de compilación y pruebas con GitHub Actions. |
| `.github/ISSUE_TEMPLATE/` | Plantillas para reportar errores y proponer funcionalidades. |
| `src/Stoxx.Web/Components/` | Interfaz Blazor: aplicación, rutas y páginas. |
| `src/Stoxx.Web/Contracts/` | Contratos de entrada de la API, como los modelos de solicitud. |
| `src/Stoxx.Web/Data/` | Entidades y contexto de Entity Framework Core. |
| `src/Stoxx.Web/wwwroot/` | Archivos estáticos: CSS, JavaScript y HTML. |
| `src/Stoxx.Web/Program.cs` | Arranque, configuración de servicios, middleware y endpoints HTTP. |
| `tests/Stoxx.Web.Tests/` | Pruebas automatizadas del proyecto web. |
| `QA/` | Matriz de pruebas y evidencias de validación. |
| `docs/` | Arquitectura, requisitos, modelo de datos, manuales, planificación y entregables. |
| `Dockerfile` y `render.yaml` | Construcción del contenedor y configuración del despliegue. |

## 2. Recorrido técnico

1. El usuario interactúa con las páginas Blazor.
2. La interfaz envía solicitudes HTTP a los endpoints `/api/*`.
3. ASP.NET Core aplica autenticación y autorización según la ruta.
4. Los manejadores validan los datos y utilizan `AppDbContext`.
5. Entity Framework Core consulta o actualiza SQLite.
6. La API devuelve el resultado a la interfaz.

La configuración actual usa SQLite mediante `Microsoft.EntityFrameworkCore.Sqlite`. No requiere instalar ni administrar un servidor SQL para ejecutar el MVP localmente.

## 3. Aspectos positivos que conviene conservar

- Separación de interfaz, contratos, persistencia, pruebas y documentación.
- Contexto de datos centralizado en `AppDbContext`.
- Restricciones e índices definidos en el modelo de Entity Framework Core.
- Pruebas automatizadas independientes de la aplicación.
- Integración continua para compilar y ejecutar las pruebas.
- Configuración de despliegue y persistencia documentada.

## 4. Mejoras recomendadas, en orden

Estas son propuestas de evolución; no significan que ya estén implementadas.

### Prioridad alta: separar responsabilidades de Program.cs

Actualmente `Program.cs` concentra configuración y numerosos endpoints. Para facilitar el mantenimiento, conviene mover gradualmente los grupos de rutas a archivos separados, por ejemplo:

```text
src/Stoxx.Web/
├── Components/
├── Contracts/
├── Data/
├── Endpoints/
│   ├── AuthEndpoints.cs
│   ├── UserEndpoints.cs
│   ├── ProductEndpoints.cs
│   ├── SupplierEndpoints.cs
│   ├── SalesEndpoints.cs
│   └── CashEndpoints.cs
├── Services/
│   └── (reglas de negocio reutilizables)
├── wwwroot/
└── Program.cs
```

El objetivo es que `Program.cs` registre servicios y conecte los grupos de endpoints, mientras cada archivo mantiene un área funcional. Esta reorganización debe hacerse por partes y acompañarse de pruebas para conservar las rutas, respuestas y permisos actuales.

### Prioridad alta: incorporar migraciones de base de datos

El proyecto inicializa el esquema con `EnsureCreated`. Es sencillo para un MVP nuevo, pero no sustituye un sistema de migraciones para evolucionar una base que ya contiene datos.

Antes de cambiarlo:
- respaldar el archivo SQLite;
- definir y revisar una migración inicial compatible con el esquema existente;
- probar actualización y recuperación sobre una copia de la base;
- documentar el procedimiento de despliegue.

No se debe reemplazar `EnsureCreated` por migraciones directamente en producción sin una transición probada.

### Prioridad media: fortalecer las pruebas

- Añadir pruebas para validaciones y reglas de negocio de ventas, inventario y caja.
- Cubrir permisos por rol y respuestas de error de los endpoints.
- Mantener la base de pruebas aislada de los datos reales.
- Registrar en QA la fecha, commit, entorno y resultado de cada ejecución.
- Usar la ejecución de GitHub Actions como comprobación obligatoria antes de integrar cambios.

### Prioridad media: mejorar observabilidad y configuración

- Mantener secretos y credenciales fuera del repositorio.
- Documentar las variables de entorno realmente utilizadas.
- Registrar errores con contexto técnico, sin guardar contraseñas ni datos sensibles.
- Comprobar que el almacenamiento persistente está disponible antes de una demostración o despliegue.

### Prioridad media: reducir ambigüedades documentales

- Marcar claramente los documentos históricos y las presentaciones que describen configuraciones anteriores.
- Mantener SQLite como tecnología actual en README, manuales y arquitectura.
- No declarar una prueba aprobada si no se ejecutó sobre el commit y entorno indicados.
- Conservar los entregables históricos, pero señalar cuál es la versión vigente.

## 5. Criterios para aceptar una mejora

Antes de integrar un cambio:

1. La solución compila en configuración Release.
2. La suite automatizada termina sin fallos.
3. Las rutas y permisos existentes siguen funcionando.
4. Los cambios de persistencia se prueban con una copia de la base.
5. La documentación describe el comportamiento observado, no el comportamiento esperado.
6. El cambio se integra mediante una rama y un pull request revisable.

## 6. Comandos de comprobación

Desde la raíz del repositorio:

```powershell
dotnet restore STOXX.sln
dotnet build STOXX.sln --configuration Release
dotnet test tests/Stoxx.Web.Tests/Stoxx.Web.Tests.csproj --configuration Release
```

Un resultado correcto debe mostrar compilación sin errores y pruebas aprobadas. Guarda el resultado real de la ejecución en QA; no copies resultados de ejecuciones anteriores.

## 7. Estado de esta guía

Esta guía documenta la estructura que existe y propone una ruta gradual de mejora. No reorganiza todavía los endpoints ni introduce migraciones de EF Core. Esas modificaciones requieren cambios de código y validación específicos para no alterar el funcionamiento ni poner en riesgo la base SQLite.
