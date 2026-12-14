# ENGINEERING REVIEW - STOXX

**Jornada 01: Engineering Review**  
**Proyecto:** PR2-2026-STOXX  
**Fecha:** 30 de noviembre de 2026  
**Modalidad:** Individual y grupal

> **Nota de vigencia:** este documento es una revisión histórica fechada el 30-11-2026. Describe el estado anterior al commit `e34e472` del 13-12-2026. La aplicación volvió a SQLite en una revisión posterior; la descripción del proveedor coincide otra vez con el estado actual, pero el resto del análisis mantiene su fecha histórica. Para el estado vigente, consulta [arquitectura](docs/arquitectura.md) y [manual SQLite](docs/manuales/instalacion-y-ejecucion.md).

Preparé esta revisión mirando el código y la documentación que están en la rama `main` de STOXX. El README registra a Luis Miguel Yucra Terrazas, Magdiel Siomn Grandidier Alegria y Heydam Matias Cespedes Hurtado como integrantes. El contenido sirve como base para la revisión del equipo; no significa que el equipo ya haya aprobado la solicitud de infraestructura.

## Misión 01 - Technical Assessment

### 1. Lógica de programación

**Ubicación:** `src/Stoxx.Web/Program.cs`, endpoint `POST /api/sales`, líneas 352-372.

```csharp
if (request.PaymentMethod is not ("Efectivo" or "QR"))
    return Results.BadRequest(new { message = "El método de pago debe ser Efectivo o QR." });
if (request.Items is null || request.Items.Count == 0 || request.Items.Any(x => x.ProductId <= 0 || x.Quantity <= 0))
    return Results.BadRequest(new { message = "Agrega productos con cantidades mayores que cero." });

var groupedQuantities = request.Items.GroupBy(x => x.ProductId)
    .Select(group => new { ProductId = group.Key, Quantity = group.Sum(line => (long)line.Quantity) })
    .ToList();
if (groupedQuantities.Any(x => x.Quantity > int.MaxValue))
    return Results.BadRequest(new { message = "La cantidad solicitada es demasiado grande." });
var quantities = groupedQuantities.ToDictionary(x => x.ProductId, x => (int)x.Quantity);
```

Antes de registrar una venta, el programa revisa el método de pago y las cantidades. También agrupa productos repetidos para calcular bien cuántas unidades se piden. Esto es importante para evitar ventas con datos inválidos.

### 2. Arreglos o colecciones

**Ubicación:** `src/Stoxx.Web/Components/Pages/Home.razor.cs`, líneas 19-23 y 73-75.

```csharp
protected List<ProductDto> Products = [], SaleProducts = [];
protected List<SupplierDto> Suppliers = [];
protected List<PurchaseDto> Purchases = [];
protected List<UserDto> Users = [];
protected List<CartLine> Cart = [];

protected void AddToCart(ProductDto p) { var line = Cart.FirstOrDefault(x => x.ProductId == p.Id); if (line is null) Cart.Add(new(p.Id,p.Name,p.UnitPrice,1,p.Stock)); else if (line.Quantity < line.Stock) line.Quantity++; }
```

Las listas guardan temporalmente productos, compras, usuarios y el carrito que se está armando. En este ejemplo se busca si el producto ya está en el carrito; si está, aumenta la cantidad sin superar el stock.

### 3. Programación orientada a objetos

**Ubicación:** `src/Stoxx.Web/Data/Entities.cs`, clase `Sale`, líneas 45-55.

```csharp
public sealed class Sale
{
    public int Id { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string PaymentMethod { get; set; } = "Efectivo";
    public decimal Total { get; set; }
    public string CashierName { get; set; } = "";
    public int CashSessionId { get; set; }
    public CashSession CashSession { get; set; } = null!;
    public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();
}
```

`Sale` representa una venta como objeto. Tiene sus propios datos y una colección de detalles (`SaleItem`), además de su relación con `CashSession`. Entity Framework usa estas clases para guardar y consultar la información.

### 4. Formularios y eventos de Windows Forms

**Ubicación relacionada:** `src/Stoxx.Web/Components/Pages/Home.razor`, línea 45.

```razor
@if (CanSell) { <button class="nav-link @(View == "ventas" ? "active" : "")" @onclick="ShowSalesAsync"><span>＋</span> Registrar venta</button> }
```

STOXX sí tiene interfaz y eventos, pero está hecha con Blazor Server en el navegador. No encontré formularios ni eventos de **Windows Forms** en este proyecto. Por eso el fragmento muestra el evento equivalente que sí existe y dejo Windows Forms como **no implementado**; no sería correcto decir que la aplicación usa esa tecnología.

### 5. Integración de C# con SQL Server

**Ubicación:** `src/Stoxx.Web/Program.cs`, configuración de `AppDbContext`, líneas 18-25.

```csharp
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? $"Data Source={Path.Combine(dataDirectory, "stoxx.db")}";

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));
```

El código conecta C# con una base SQLite usando Entity Framework Core. No encontré conexión a **SQL Server** ni uso de `Microsoft.Data.SqlClient`. Entonces la integración con SQL Server se marca como **no implementada**. La tecnología de base de datos que sí usa STOXX es SQLite.

**Fuentes del código:** [lógica de ventas](https://github.com/estluismiguelyucrate-blip/PR2-2026-STOXX/blob/main/src/Stoxx.Web/Program.cs#L346), [listas del formulario](https://github.com/estluismiguelyucrate-blip/PR2-2026-STOXX/blob/main/src/Stoxx.Web/Components/Pages/Home.razor.cs#L19), [entidad Sale](https://github.com/estluismiguelyucrate-blip/PR2-2026-STOXX/blob/main/src/Stoxx.Web/Data/Entities.cs#L45), [evento de interfaz](https://github.com/estluismiguelyucrate-blip/PR2-2026-STOXX/blob/main/src/Stoxx.Web/Components/Pages/Home.razor#L44), [configuración de datos](https://github.com/estluismiguelyucrate-blip/PR2-2026-STOXX/blob/main/src/Stoxx.Web/Program.cs#L18).

## Misión 02 - Database Assessment

### Tablas y entidades encontradas

El `AppDbContext` declara siete conjuntos de datos: `Users`, `Products`, `Suppliers`, `Sales`, `SaleItems`, `Purchases` y `CashSessions`. Corresponden a las entidades `AppUser`, `Product`, `Supplier`, `Sale`, `SaleItem`, `Purchase` y `CashSession`. La aplicación crea el esquema al iniciar con `EnsureCreatedAsync`; en la rama revisada no vi migraciones de EF Core.

### Matriz CRUD

En la matriz, **Sí** significa que encontré la operación en el código. La columna final aclara si la eliminación borra el dato o solo lo archiva. La existencia de una ruta no significa que todos los casos manuales hayan sido probados.

| Tabla | Create | Read | Update | Delete |
|---|---|---|---|---|
| `AppUser` | Sí: configuración inicial y alta de usuarios. | Sí: estado de acceso, autenticación y lista de usuarios. | No hay ruta para editar usuarios. | No hay ruta para borrar usuarios. |
| `Product` | Sí: `POST /api/products`. | Sí: `GET /api/products`. | Sí: `PUT /api/products/{id}`. | Sí, como archivo lógico: `DELETE` cambia `Active` a `false`; no borra la fila. |
| `Supplier` | Sí: `POST /api/suppliers`. | Sí: `GET /api/suppliers`. | Sí: `PUT /api/suppliers/{id}`. | Sí, como archivo lógico: `DELETE` cambia `Active` a `false`. |
| `Sale` | Sí: `POST /api/sales`. | Sí: `GET /api/sales` y reportes. | No hay edición de ventas. | No hay borrado de ventas. Se conservan como historial. |
| `SaleItem` | Sí, como parte de una venta. | Sí, dentro del resultado de ventas. | No tiene edición independiente. | No tiene borrado independiente. |
| `Purchase` | Sí: `POST /api/purchases`. | Sí: `GET /api/purchases`. | No hay edición de compras. | No hay borrado de compras. Se conservan como historial. |
| `CashSession` | Sí: `POST /api/cash/open`. | Sí: `GET /api/cash` y reportes. | Sí: `POST /api/cash/close` completa los datos de cierre. | No hay borrado de sesiones de caja. |

### Qué se pudo verificar y qué falta

En la carpeta `QA/evidencias/` hay un registro de una ejecución local del 20 de octubre de 2026 con SQLite temporal. Ese registro muestra resultados de rutas HTTP para usuarios, productos, proveedores, compras, ventas, caja, reportes y reinicio del proceso. También hay un registro de GitHub Actions con cinco pruebas automatizadas aprobadas en el commit `32bed0c`. Son evidencias existentes del proyecto, pero no prueban el despliegue en Proxmox.

La matriz manual del repositorio mantiene 12 casos pendientes. La documentación también aclara que el recorrido local no probó persistencia en Render ni cubre todos los casos manuales. No marqué como aprobados esos casos pendientes.

**Mejoras pendientes:** ejecutar otra vez las pruebas en el commit actual; completar los casos manuales pendientes y guardar evidencia; agregar migraciones de EF Core para actualizar el esquema de forma controlada; probar respaldos y recuperación; y decidir si hace falta edición de usuarios o eliminación administrativa, conservando el historial de ventas y compras.

**Evidencias del repositorio:** [recorrido funcional local](https://github.com/estluismiguelyucrate-blip/PR2-2026-STOXX/blob/main/QA/evidencias/qa-runtime-2026-10-20.md), [resultado de GitHub Actions](https://github.com/estluismiguelyucrate-blip/PR2-2026-STOXX/blob/main/QA/evidencias/E-07-github-actions-2026-10-20.md), [matriz manual](https://github.com/estluismiguelyucrate-blip/PR2-2026-STOXX/blob/main/QA/casos-prueba/MATRIZ_PRUEBAS_MVP.md).

## Misión 03 - Infrastructure Request

Esta solicitud es una propuesta preliminar para una prueba de pocos usuarios en Proxmox. El repositorio configura actualmente un servicio web en Docker y guarda los datos en SQLite. SQLite es un archivo usado por la aplicación; no requiere instalar otro servidor de base de datos.

| Pregunta | Solicitud preliminar para STOXX |
|---|---|
| ¿Qué componentes necesitan instalarse en el servidor? | La aplicación web STOXX en un contenedor Docker y un volumen persistente para `stoxx.db` y las claves de protección de datos. No hace falta una VM separada para la base SQLite. |
| ¿Qué sistema operativo y software? | Una VM con Ubuntu Server 24.04 LTS de 64 bits, Docker Engine y el contenedor construido desde el `Dockerfile` del proyecto con ASP.NET Core/.NET 10. Se recomienda un proxy inverso con HTTPS para el acceso por navegador. La configuración debe probarse y aprobarse antes de solicitar la VM. |
| ¿Cuántos recursos? | Propuesta inicial: 2 vCPU, 4 GB de RAM y 30 GB de disco virtual, con almacenamiento persistente para datos. Es una estimación para la demostración de un MVP con pocos usuarios; el equipo debe revisar consumo real y respaldos. |
| ¿Qué motor y versión de base de datos se utilizan? | SQLite mediante `Microsoft.EntityFrameworkCore.Sqlite` 10.0.12. No se usa SQL Server ni PostgreSQL en la configuración de la rama revisada. SQLite no tiene un servicio de base de datos separado que instalar. |
| ¿Cómo se conectarán los usuarios? | Los usuarios abrirán el sitio desde un navegador en sus equipos y se conectarán a la VM por la red de la institución usando HTTPS. El proxy enviará el tráfico al contenedor web y debe permitir la conexión interactiva que necesita Blazor Server. No se debe publicar el archivo SQLite como recurso de red. |
| ¿Qué justifica los recursos solicitados? | Para el MVP, el servidor ejecuta una aplicación web y una base local de bajo volumen. Dos vCPU y 4 GB son un punto inicial para una prueba pequeña; 30 GB dejan espacio para el sistema, la imagen, la base y registros. No son valores medidos ni una asignación oficial. Si aumenta el número de usuarios o los datos, se mide y se ajusta. |

El repositorio actual configura despliegue en Render y un volumen de 1 GB. La propuesta anterior describe cómo llevar la misma arquitectura a una VM de Proxmox, pero no afirma que la VM, el proxy HTTPS o el despliegue ya estén instalados. La solicitud debe revisarse con el equipo y el docente antes de asignar recursos.

**Fuentes de configuración:** [Dockerfile](https://github.com/estluismiguelyucrate-blip/PR2-2026-STOXX/blob/main/Dockerfile), [servicio y volumen declarados](https://github.com/estluismiguelyucrate-blip/PR2-2026-STOXX/blob/main/render.yaml), [proyecto y versión de EF Core SQLite](https://github.com/estluismiguelyucrate-blip/PR2-2026-STOXX/blob/main/src/Stoxx.Web/Stoxx.Web.csproj), [arquitectura documentada](https://github.com/estluismiguelyucrate-blip/PR2-2026-STOXX/blob/main/docs/arquitectura.md).

La elección de Ubuntu 24.04 LTS es compatible con las imágenes Linux de .NET 10 y con las versiones de Ubuntu admitidas por Docker Engine. Fuentes: [compatibilidad de .NET con Ubuntu](https://learn.microsoft.com/en-us/dotnet/core/install/linux-ubuntu-decision) y [Ubuntu compatibles con Docker Engine](https://docs.docker.com/engine/install/ubuntu/).

## Estado de la revisión

La misión 01 identifica lo que sí está en STOXX y marca Windows Forms y SQL Server como pendientes porque el código usa Blazor Server y SQLite. La matriz CRUD describe las rutas encontradas; las pruebas manuales que siguen pendientes conservan ese estado. La solicitud de Proxmox es una estimación para revisión, no una petición aprobada por el docente ni una VM ya implementada.

