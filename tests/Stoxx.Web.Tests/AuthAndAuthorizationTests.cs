using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.TestHost;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Stoxx.Web.Data;
using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace Stoxx.Web.Tests;

public sealed class AuthAndAuthorizationTests
{
    [Fact]
    public async Task Health_endpoint_is_public()
    {
        using var factory = new StoxxWebApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Initial_admin_setup_is_one_time_and_admin_can_sign_in()
    {
        using var factory = new StoxxWebApplicationFactory();
        using var client = factory.CreateClient();

        var setup = await client.PostAsJsonAsync("/api/auth/setup", new
        {
            name = "Admin de prueba",
            userName = "admin_test",
            password = "PruebaSegura123!"
        });
        Assert.Equal(HttpStatusCode.OK, setup.StatusCode);

        var secondSetup = await client.PostAsJsonAsync("/api/auth/setup", new
        {
            name = "Segundo admin",
            userName = "admin_test2",
            password = "OtraClaveSegura123!"
        });
        Assert.Equal(HttpStatusCode.Conflict, secondSetup.StatusCode);

        var login = await client.PostAsJsonAsync("/api/auth/login", new
        {
            userName = "admin_test",
            password = "PruebaSegura123!"
        });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);

        var users = await client.GetAsync("/api/users");
        Assert.Equal(HttpStatusCode.OK, users.StatusCode);
    }

    [Fact]
    public async Task Unauthenticated_user_cannot_read_products()
    {
        using var factory = new StoxxWebApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/products");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Cashier_cannot_manage_user_accounts()
    {
        using var factory = new StoxxWebApplicationFactory();
        using var adminClient = factory.CreateClient();

        var setup = await adminClient.PostAsJsonAsync("/api/auth/setup", new
        {
            name = "Admin de prueba",
            userName = "admin_test",
            password = "PruebaSegura123!"
        });
        Assert.Equal(HttpStatusCode.OK, setup.StatusCode);

        var adminLogin = await adminClient.PostAsJsonAsync("/api/auth/login", new
        {
            userName = "admin_test",
            password = "PruebaSegura123!"
        });
        Assert.Equal(HttpStatusCode.OK, adminLogin.StatusCode);

        var createCashier = await adminClient.PostAsJsonAsync("/api/users", new
        {
            name = "Cajero de prueba",
            userName = "cashier_test",
            password = "CajeroSeguro123!",
            role = "Cajero"
        });
        Assert.Equal(HttpStatusCode.Created, createCashier.StatusCode);

        using var cashierClient = factory.CreateClient();
        var cashierLogin = await cashierClient.PostAsJsonAsync("/api/auth/login", new
        {
            userName = "cashier_test",
            password = "CajeroSeguro123!"
        });
        Assert.Equal(HttpStatusCode.OK, cashierLogin.StatusCode);

        var usersResponse = await cashierClient.GetAsync("/api/users");
        Assert.Equal(HttpStatusCode.Forbidden, usersResponse.StatusCode);
    }


    [Fact]
    public async Task Sale_reduces_stock_and_rejects_quantity_above_available_stock()
    {
        using var factory = new StoxxWebApplicationFactory();
        using var client = factory.CreateClient();

        var setup = await client.PostAsJsonAsync("/api/auth/setup", new
        {
            name = "Admin de prueba",
            userName = "admin_sale",
            password = "PruebaSegura123!"
        });
        Assert.Equal(HttpStatusCode.OK, setup.StatusCode);

        var login = await client.PostAsJsonAsync("/api/auth/login", new
        {
            userName = "admin_sale",
            password = "PruebaSegura123!"
        });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);

        var productResponse = await client.PostAsJsonAsync("/api/products", new
        {
            code = "TEST-001",
            name = "Producto de prueba",
            category = "Pruebas",
            costPrice = 2.50m,
            unitPrice = 5.00m,
            stock = 10,
            minimumStock = 2
        });
        Assert.Equal(HttpStatusCode.Created, productResponse.StatusCode);
        var product = await productResponse.Content.ReadFromJsonAsync<ProductCreated>();
        Assert.NotNull(product);

        var openCash = await client.PostAsJsonAsync("/api/cash/open", new { openingAmount = 100m });
        Assert.Equal(HttpStatusCode.Created, openCash.StatusCode);

        var sale = await client.PostAsJsonAsync("/api/sales", new
        {
            paymentMethod = "Efectivo",
            items = new[] { new { productId = product.Id, quantity = 2 } }
        });
        Assert.Equal(HttpStatusCode.Created, sale.StatusCode);

        var products = await client.GetFromJsonAsync<List<ProductStock>>("/api/products");
        Assert.NotNull(products);
        Assert.Equal(8, products.Single(x => x.Id == product.Id).Stock);

        var oversell = await client.PostAsJsonAsync("/api/sales", new
        {
            paymentMethod = "Efectivo",
            items = new[] { new { productId = product.Id, quantity = 9 } }
        });
        Assert.Equal(HttpStatusCode.Conflict, oversell.StatusCode);

        products = await client.GetFromJsonAsync<List<ProductStock>>("/api/products");
        Assert.NotNull(products);
        Assert.Equal(8, products.Single(x => x.Id == product.Id).Stock);
    }

    private sealed record ProductCreated(int Id, string Name);
    private sealed record ProductStock(int Id, string Name, int Stock);

    private sealed class StoxxWebApplicationFactory : WebApplicationFactory<Program>
    {
        private readonly string _dataDirectory = Path.Combine(
            Path.GetTempPath(), "stoxx-tests", Guid.NewGuid().ToString("N"));

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.UseSetting("STOXX_DATA_DIR", _dataDirectory);
            builder.UseSetting("ConnectionStrings:DefaultConnection", "Server=localhost;Database=StoxxTests;Integrated Security=True;TrustServerCertificate=True");
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
                services.RemoveAll<DbContextOptions<AppDbContext>>();
                services.RemoveAll<DbContextOptions>();
                services.AddDbContext<AppDbContext>(options =>
                    options.UseSqlite($"Data Source={Path.Combine(_dataDirectory, "stoxx-tests.db")}"));
            });
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (!disposing) return;

            try
            {
                if (Directory.Exists(_dataDirectory))
                    Directory.Delete(_dataDirectory, recursive: true);
            }
            catch (IOException)
            {
                // Los archivos temporales no deben hacer fallar la prueba al limpiarse.
            }
            catch (UnauthorizedAccessException)
            {
                // La limpieza es auxiliar; el resultado de la prueba es lo importante.
            }
        }
    }
}
