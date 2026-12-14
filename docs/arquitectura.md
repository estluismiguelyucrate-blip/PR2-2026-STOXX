# Arquitectura actual

Este documento describe la implementación que existe en la rama principal del proyecto. Las mejoras propuestas se encuentran en la [guía de estructura y mantenimiento](guia-estructura-y-mejoras.md).

## 1. Vista general

STOXX es una aplicación web desarrollada con C#, ASP.NET Core 10 y componentes Blazor Server. La aplicación expone endpoints HTTP para las operaciones del sistema y utiliza Entity Framework Core con SQLite para persistir la información.

## 2. Componentes y ubicación

| Componente | Ubicación | Función |
|---|---|---|
| Interfaz | `Components/` y `wwwroot/` | Páginas Blazor, rutas, estilos y JavaScript. |
| Contratos | `Contracts/` | Modelos de solicitudes recibidas por la API. |
| Arranque y API | `Program.cs` | Registro de servicios, middleware, autenticación, autorización y endpoints. |
| Modelo de persistencia | `Data/Entities.cs` | Entidades del dominio. |
| Contexto de datos | `Data/AppDbContext.cs` | DbSets, índices, precisión decimal y relaciones. |
| Pruebas | `tests/Stoxx.Web.Tests/` | Pruebas automatizadas con xUnit y SQLite. |
| Integración continua | `.github/workflows/dotnet-ci.yml` | Restaura, compila y ejecuta las pruebas. |
| Despliegue | `Dockerfile` y `render.yaml` | Publicación mediante contenedor y disco persistente. |

## 3. Recorrido de una solicitud

1. El navegador carga la interfaz Blazor.
2. La interfaz realiza solicitudes a los endpoints `/api/*`.
3. ASP.NET Core procesa la solicitud y aplica autenticación y autorización.
4. El manejador correspondiente valida los datos y utiliza `AppDbContext`.
5. Entity Framework Core consulta o actualiza el archivo SQLite.
6. El endpoint devuelve una respuesta HTTP que la interfaz presenta al usuario.

## 4. Persistencia

- El proveedor utilizado es `Microsoft.EntityFrameworkCore.Sqlite`.
- La base predeterminada se guarda como `stoxx.db` dentro del directorio de datos configurado.
- En Render, `STOXX_DATA_DIR=/var/data` permite guardar la base y las claves de Data Protection en el disco persistente declarado por `render.yaml`.
- `ConnectionStrings:DefaultConnection` puede proporcionar una ruta SQLite alternativa.
- `AppDbContext` define las entidades, índices únicos, precisión decimal y relaciones entre ventas, productos, compras, proveedores y sesiones de caja.

### Inicialización del esquema

La aplicación utiliza `EnsureCreatedAsync` para crear el esquema cuando la base todavía no existe. Actualmente no se observan migraciones versionadas de Entity Framework Core.

Este enfoque facilita el inicio de una base nueva, pero no ofrece el flujo de evolución controlada del esquema que brindan las migraciones. Para cambiar tablas en una instalación con datos, primero se debe diseñar y probar una transición respaldada; no se debe sustituir el mecanismo actual sin esa validación.

## 5. Seguridad de la aplicación

- La autenticación de usuarios se realiza mediante cookies.
- Las contraseñas se procesan mediante `IPasswordHasher<AppUser>`.
- La autorización de operaciones se aplica según roles.
- Las cookies se configuran con atributos de seguridad y duración limitada.
- Las claves de Data Protection se guardan en el directorio de datos configurado.

No deben guardarse credenciales, contraseñas ni bases con información personal en el repositorio.

## 6. Pruebas e integración continua

El proyecto de pruebas utiliza xUnit, `Microsoft.AspNetCore.Mvc.Testing` y SQLite. El flujo de GitHub Actions ejecuta:

```powershell
dotnet test tests/Stoxx.Web.Tests/Stoxx.Web.Tests.csproj --configuration Release --verbosity normal
```

La existencia del flujo automatizado no demuestra por sí sola que la última ejecución haya sido exitosa. Para conocer el estado real, consulta la ejecución correspondiente en GitHub Actions y registra el commit probado en la matriz de QA.

## 7. Límites funcionales conocidos

- El pago QR se registra como método de pago, pero no se conecta con una entidad bancaria ni confirma una transferencia.
- El MVP no emite facturas fiscales ni se integra con sistemas contables externos.
- La inicialización actual con `EnsureCreated` debe evolucionar a migraciones antes de realizar cambios de esquema que deban conservar datos.

## 8. Documentos relacionados

- [Modelo de datos](modelo-de-datos.md).
- [Diagrama del modelo de datos](diagramas/modelo-de-datos.md).
- [Manual de instalación y ejecución](manuales/instalacion-y-ejecucion.md).
- [Guía de estructura, mantenimiento y mejoras](guia-estructura-y-mejoras.md).
