using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Stoxx.Web;
using Stoxx.Web.Contracts;
using Stoxx.Web.Data;

namespace Stoxx.Web.Endpoints;

public static class SalesEndpoints
{
    public static IEndpointRouteBuilder MapSalesEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/sales", async (
            SaleRequest request,
            AppDbContext db,
            ClaimsPrincipal user,
            CancellationToken cancellationToken) =>
        {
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
            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
            var session = await db.CashSessions.Where(x => x.ClosedAtUtc == null)
                .OrderByDescending(x => x.OpenedAtUtc).FirstOrDefaultAsync(cancellationToken);
            if (session is null) return Results.Conflict(new { message = "Abre la caja antes de registrar ventas." });
        
            var products = await db.Products.Where(x => quantities.Keys.Contains(x.Id) && x.Active).ToListAsync(cancellationToken);
            if (products.Count != quantities.Count) return Results.BadRequest(new { message = "Uno o más productos ya no están disponibles." });
            foreach (var product in products)
                if (product.Stock < quantities[product.Id])
                    return Results.Conflict(new { message = $"Stock insuficiente para {product.Name}. Disponible: {product.Stock}." });
        
            var sale = new Sale
            {
                PaymentMethod = request.PaymentMethod,
                CashierName = user.Identity?.Name ?? "",
                CashSessionId = session.Id
            };
            foreach (var product in products)
            {
                var quantity = quantities[product.Id];
                var lineTotal = product.UnitPrice * quantity;
                if (lineTotal > MoneyLimits.MaximumAmount - sale.Total)
                    return Results.BadRequest(new { message = "El total de la venta supera el máximo permitido." });
                product.Stock -= quantity;
                sale.Items.Add(new SaleItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Quantity = quantity,
                    UnitPrice = product.UnitPrice,
                    UnitCost = product.CostPrice
                });
                sale.Total += lineTotal;
            }
            sale.Total = decimal.Round(sale.Total, 2);
            db.Sales.Add(sale);
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Results.Created($"/api/sales/{sale.Id}", new
            {
                sale.Id, sale.CreatedAtUtc, sale.PaymentMethod, sale.Total,
                items = sale.Items.Select(x => new { x.ProductName, x.Quantity, x.UnitPrice, subtotal = x.UnitPrice * x.Quantity })
            });
        }).RequireAuthorization(policy => policy.RequireRole(Roles.Admin, Roles.Cashier));
        
        app.MapGet("/api/sales", async (AppDbContext db, int limit = 50) =>
        {
            limit = Math.Clamp(limit, 1, 200);
            var sales = await db.Sales.AsNoTracking().OrderByDescending(x => x.CreatedAtUtc).Take(limit)
                .Select(x => new { x.Id, x.CreatedAtUtc, x.PaymentMethod, x.Total, x.CashierName,
                    items = x.Items.Select(i => new { i.ProductName, i.Quantity, i.UnitPrice }) })
                .ToListAsync();
            return Results.Ok(sales);
        }).RequireAuthorization(policy => policy.RequireRole(Roles.Admin, Roles.Cashier));
        return app;
    }
}