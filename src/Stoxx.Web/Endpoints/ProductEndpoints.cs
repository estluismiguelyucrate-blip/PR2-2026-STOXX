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

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/products", async (AppDbContext db, bool all = false) =>
        {
            var query = db.Products.AsNoTracking();
            if (!all) query = query.Where(x => x.Active);
            var products = await query.OrderBy(x => x.Name).Select(x => new
            {
                x.Id, x.Code, x.Name, x.Category, costPrice = x.CostPrice,
                unitPrice = x.UnitPrice, x.Stock, minimumStock = x.MinimumStock, x.Active,
                lowStock = x.Stock <= x.MinimumStock
            }).ToListAsync();
            return Results.Ok(products);
        }).RequireAuthorization();
        
        app.MapPost("/api/products", async (ProductRequest request, AppDbContext db) =>
        {
            var validation = RequestValidation.ValidateProduct(request);
            if (validation is not null) return Results.BadRequest(new { message = validation });
            var code = request.Code.Trim();
            if (await db.Products.AnyAsync(x => x.Code == code)) return Results.Conflict(new { message = "Ya existe un producto con ese código." });
        
            var product = new Product
            {
                Code = code,
                Name = request.Name.Trim(),
                Category = request.Category?.Trim() ?? "",
                CostPrice = decimal.Round(request.CostPrice, 2),
                UnitPrice = decimal.Round(request.UnitPrice, 2),
                Stock = request.Stock,
                MinimumStock = request.MinimumStock
            };
            db.Products.Add(product);
            await db.SaveChangesAsync();
            return Results.Created($"/api/products/{product.Id}", new { product.Id, product.Name });
        }).RequireAuthorization(policy => policy.RequireRole(Roles.Admin, Roles.Inventory));
        
        app.MapPut("/api/products/{id:int}", async (int id, ProductRequest request, AppDbContext db) =>
        {
            var validation = RequestValidation.ValidateProduct(request);
            if (validation is not null) return Results.BadRequest(new { message = validation });
            var product = await db.Products.FindAsync(id);
            if (product is null) return Results.NotFound(new { message = "No se encontró el producto." });
            var code = request.Code.Trim();
            if (await db.Products.AnyAsync(x => x.Id != id && x.Code == code)) return Results.Conflict(new { message = "Ya existe otro producto con ese código." });
        
            product.Code = code;
            product.Name = request.Name.Trim();
            product.Category = request.Category?.Trim() ?? "";
            product.CostPrice = decimal.Round(request.CostPrice, 2);
            product.UnitPrice = decimal.Round(request.UnitPrice, 2);
            product.Stock = request.Stock;
            product.MinimumStock = request.MinimumStock;
            await db.SaveChangesAsync();
            return Results.NoContent();
        }).RequireAuthorization(policy => policy.RequireRole(Roles.Admin, Roles.Inventory));
        
        app.MapDelete("/api/products/{id:int}", async (int id, AppDbContext db) =>
        {
            var product = await db.Products.FindAsync(id);
            if (product is null) return Results.NotFound(new { message = "No se encontró el producto." });
            product.Active = false;
            await db.SaveChangesAsync();
            return Results.NoContent();
        }).RequireAuthorization(policy => policy.RequireRole(Roles.Admin, Roles.Inventory));
        return app;
    }
}