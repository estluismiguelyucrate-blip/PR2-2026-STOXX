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

public static class CashEndpoints
{
    public static IEndpointRouteBuilder MapCashEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/cash", async (AppDbContext db) =>
        {
            var session = await db.CashSessions.AsNoTracking().Where(x => x.ClosedAtUtc == null)
                .OrderByDescending(x => x.OpenedAtUtc).FirstOrDefaultAsync();
            if (session is null) return Results.Ok(new { open = false });
            var cashSales = await db.Sales.AsNoTracking()
                .Where(x => x.CashSessionId == session.Id && x.PaymentMethod == "Efectivo")
                .Select(x => x.Total).ToListAsync();
            var expected = session.OpeningAmount + cashSales.Sum();
            return Results.Ok(new
            {
                open = true, session.Id, openedAtUtc = session.OpenedAtUtc,
                session.OpeningAmount, expectedCash = expected, openedBy = session.OpenedBy
            });
        }).RequireAuthorization();
        
        app.MapPost("/api/cash/open", async (OpenCashRequest request, AppDbContext db, ClaimsPrincipal user) =>
        {
            if (request.OpeningAmount < 0) return Results.BadRequest(new { message = "El monto inicial no puede ser negativo." });
            if (!MoneyLimits.IsValid(request.OpeningAmount)) return Results.BadRequest(new { message = "El monto inicial debe tener como máximo dos decimales y no superar Bs 9.999.999.999,99." });
            if (await db.CashSessions.AnyAsync(x => x.ClosedAtUtc == null))
                return Results.Conflict(new { message = "Ya existe una caja abierta." });
            var session = new CashSession
            {
                OpeningAmount = decimal.Round(request.OpeningAmount, 2),
                OpenedBy = user.Identity?.Name ?? ""
            };
            db.CashSessions.Add(session);
            await db.SaveChangesAsync();
            return Results.Created($"/api/cash/{session.Id}", new { session.Id, session.OpenedAtUtc, session.OpeningAmount });
        }).RequireAuthorization(policy => policy.RequireRole(Roles.Admin, Roles.Cashier));
        
        app.MapPost("/api/cash/close", async (CloseCashRequest request, AppDbContext db, ClaimsPrincipal user) =>
        {
            if (request.CountedAmount < 0) return Results.BadRequest(new { message = "El monto contado no puede ser negativo." });
            if (!MoneyLimits.IsValid(request.CountedAmount)) return Results.BadRequest(new { message = "El monto contado debe tener como máximo dos decimales y no superar Bs 9.999.999.999,99." });
            var session = await db.CashSessions.Where(x => x.ClosedAtUtc == null).OrderByDescending(x => x.OpenedAtUtc).FirstOrDefaultAsync();
            if (session is null) return Results.Conflict(new { message = "No hay una caja abierta." });
            var cashSales = await db.Sales.AsNoTracking()
                .Where(x => x.CashSessionId == session.Id && x.PaymentMethod == "Efectivo")
                .Select(x => x.Total).ToListAsync();
            var expected = session.OpeningAmount + cashSales.Sum();
            session.ClosedAtUtc = DateTime.UtcNow;
            session.ClosingAmount = decimal.Round(request.CountedAmount, 2);
            session.ClosedBy = user.Identity?.Name ?? "";
            await db.SaveChangesAsync();
            return Results.Ok(new { expectedCash = expected, countedCash = session.ClosingAmount, difference = session.ClosingAmount - expected });
        }).RequireAuthorization(policy => policy.RequireRole(Roles.Admin, Roles.Cashier));
        return app;
    }
}