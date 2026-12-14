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

public static class PurchaseEndpoints
{
    public static IEndpointRouteBuilder MapPurchaseEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/purchases", async (
            PurchaseRequest request,
            AppDbContext db,
            ClaimsPrincipal user) =>
        {
            if (request.Quantity <= 0 || request.UnitCost < 0)
                return Results.BadRequest(new { message = "La cantidad debe ser positiva y el costo no puede ser negativo." });
            if (!MoneyLimits.IsValid(request.UnitCost))
                return Results.BadRequest(new { message = "El costo debe tener como máximo dos decimales y no superar Bs 9.999.999.999,99." });
            var supplier = await db.Suppliers.SingleOrDefaultAsync(x => x.Id == request.SupplierId && x.Active);
            var product = await db.Products.SingleOrDefaultAsync(x => x.Id == request.ProductId && x.Active);
            if (supplier is null) return Results.BadRequest(new { message = "Selecciona un proveedor activo." });
            if (product is null) return Results.BadRequest(new { message = "Selecciona un producto activo." });
            if ((long)product.Stock + request.Quantity > int.MaxValue)
                return Results.BadRequest(new { message = "La cantidad excede el límite permitido." });
        
            var unitCost = request.UnitCost;
            if (unitCost > MoneyLimits.MaximumAmount / request.Quantity)
                return Results.BadRequest(new { message = "El costo total de la compra supera el máximo permitido." });
            var purchase = new Purchase
            {
                SupplierId = supplier.Id, SupplierName = supplier.Name,
                ProductId = product.Id, ProductName = product.Name,
                Quantity = request.Quantity, UnitCost = unitCost,
                TotalCost = unitCost * request.Quantity,
                RecordedBy = user.Identity?.Name ?? ""
            };
            product.Stock += request.Quantity;
            product.CostPrice = unitCost;
            db.Purchases.Add(purchase);
            await db.SaveChangesAsync();
            return Results.Created($"/api/purchases/{purchase.Id}", new { purchase.Id, purchase.ProductName, purchase.Quantity, purchase.TotalCost });
        }).RequireAuthorization(policy => policy.RequireRole(Roles.Admin, Roles.Inventory));
        
        app.MapGet("/api/purchases", async (AppDbContext db, int limit = 100) =>
        {
            limit = Math.Clamp(limit, 1, 300);
            var purchases = await db.Purchases.AsNoTracking().OrderByDescending(x => x.CreatedAtUtc).Take(limit)
                .Select(x => new { x.Id, x.CreatedAtUtc, x.SupplierName, x.ProductName, x.Quantity, x.UnitCost, x.TotalCost, x.RecordedBy })
                .ToListAsync();
            return Results.Ok(purchases);
        }).RequireAuthorization(policy => policy.RequireRole(Roles.Admin, Roles.Inventory));
        return app;
    }
}