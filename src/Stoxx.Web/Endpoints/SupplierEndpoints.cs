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

public static class SupplierEndpoints
{
    public static IEndpointRouteBuilder MapSupplierEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/suppliers", async (AppDbContext db, bool all = false) =>
        {
            var query = db.Suppliers.AsNoTracking();
            if (!all) query = query.Where(x => x.Active);
            return Results.Ok(await query.OrderBy(x => x.Name).ToListAsync());
        }).RequireAuthorization();
        
        app.MapPost("/api/suppliers", async (SupplierRequest request, AppDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(request.Name)) return Results.BadRequest(new { message = "El nombre del proveedor es obligatorio." });
            var supplier = new Supplier
            {
                Name = request.Name.Trim(), ContactName = request.ContactName?.Trim() ?? "",
                Phone = request.Phone?.Trim() ?? "", Email = request.Email?.Trim() ?? "", Notes = request.Notes?.Trim() ?? ""
            };
            db.Suppliers.Add(supplier);
            await db.SaveChangesAsync();
            return Results.Created($"/api/suppliers/{supplier.Id}", new { supplier.Id, supplier.Name });
        }).RequireAuthorization(policy => policy.RequireRole(Roles.Admin, Roles.Inventory));
        
        app.MapPut("/api/suppliers/{id:int}", async (int id, SupplierRequest request, AppDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(request.Name)) return Results.BadRequest(new { message = "El nombre del proveedor es obligatorio." });
            var supplier = await db.Suppliers.FindAsync(id);
            if (supplier is null) return Results.NotFound(new { message = "No se encontró el proveedor." });
            supplier.Name = request.Name.Trim();
            supplier.ContactName = request.ContactName?.Trim() ?? "";
            supplier.Phone = request.Phone?.Trim() ?? "";
            supplier.Email = request.Email?.Trim() ?? "";
            supplier.Notes = request.Notes?.Trim() ?? "";
            await db.SaveChangesAsync();
            return Results.NoContent();
        }).RequireAuthorization(policy => policy.RequireRole(Roles.Admin, Roles.Inventory));
        
        app.MapDelete("/api/suppliers/{id:int}", async (int id, AppDbContext db) =>
        {
            var supplier = await db.Suppliers.FindAsync(id);
            if (supplier is null) return Results.NotFound(new { message = "No se encontró el proveedor." });
            supplier.Active = false;
            await db.SaveChangesAsync();
            return Results.NoContent();
        }).RequireAuthorization(policy => policy.RequireRole(Roles.Admin, Roles.Inventory));
        return app;
    }
}