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

public static class DashboardEndpoints
{
    public static IEndpointRouteBuilder MapDashboardEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/dashboard", async (AppDbContext db) =>
        {
            var today = BusinessTime.Today;
            var (startUtc, endUtc) = BusinessTime.UtcRangeForDay(today);
            var sales = await db.Sales.AsNoTracking().Include(x => x.Items)
                .Where(x => x.CreatedAtUtc >= startUtc && x.CreatedAtUtc < endUtc).ToListAsync();
            var products = await db.Products.AsNoTracking().Where(x => x.Active).ToListAsync();
            var session = await db.CashSessions.AsNoTracking().Where(x => x.ClosedAtUtc == null)
                .OrderByDescending(x => x.OpenedAtUtc).FirstOrDefaultAsync();
            decimal? expectedCash = null;
            if (session is not null)
            {
                var cashSales = await db.Sales.AsNoTracking().Where(x => x.CashSessionId == session.Id && x.PaymentMethod == "Efectivo")
                    .Select(x => x.Total).ToListAsync();
                expectedCash = session.OpeningAmount + cashSales.Sum();
            }
            var recentSales = sales.OrderByDescending(x => x.CreatedAtUtc).Take(5)
                .Select(x => new { x.Id, x.CreatedAtUtc, x.PaymentMethod, x.Total, x.CashierName }).ToList();
            return Results.Ok(new
            {
                date = today.ToString("yyyy-MM-dd"),
                salesCount = sales.Count,
                salesTotal = sales.Sum(x => x.Total),
                grossProfit = sales.Sum(x => x.Items.Sum(i => (i.UnitPrice - i.UnitCost) * i.Quantity)),
                activeProducts = products.Count,
                lowStockCount = products.Count(x => x.Stock <= x.MinimumStock),
                lowStock = products.Where(x => x.Stock <= x.MinimumStock).OrderBy(x => x.Stock).Take(8)
                    .Select(x => new { x.Id, x.Code, x.Name, x.Stock, minimumStock = x.MinimumStock }),
                cash = session is null ? null : new { open = true, session.OpeningAmount, expectedCash },
                recentSales
            });
        }).RequireAuthorization();
        
        app.MapGet("/api/reports/daily", async ([FromQuery] DateOnly? date, AppDbContext db) =>
        {
            var day = date ?? BusinessTime.Today;
            var (startUtc, endUtc) = BusinessTime.UtcRangeForDay(day);
            var sales = await db.Sales.AsNoTracking().Include(x => x.Items)
                .Where(x => x.CreatedAtUtc >= startUtc && x.CreatedAtUtc < endUtc).ToListAsync();
            var items = sales.SelectMany(x => x.Items).ToList();
            var topProducts = items.GroupBy(x => x.ProductName)
                .Select(group => new { product = group.Key, units = group.Sum(x => x.Quantity), total = group.Sum(x => x.UnitPrice * x.Quantity) })
                .OrderByDescending(x => x.units).Take(10).ToList();
            return Results.Ok(new
            {
                date = day.ToString("yyyy-MM-dd"),
                saleCount = sales.Count,
                totalSales = sales.Sum(x => x.Total),
                cashTotal = sales.Where(x => x.PaymentMethod == "Efectivo").Sum(x => x.Total),
                qrTotal = sales.Where(x => x.PaymentMethod == "QR").Sum(x => x.Total),
                costOfGoods = items.Sum(x => x.UnitCost * x.Quantity),
                grossProfit = items.Sum(x => (x.UnitPrice - x.UnitCost) * x.Quantity),
                topProducts,
                sales = sales.OrderByDescending(x => x.CreatedAtUtc).Select(x => new
                {
                    x.Id, x.CreatedAtUtc, x.PaymentMethod, x.Total, x.CashierName,
                    items = x.Items.Select(i => new { i.ProductName, i.Quantity, i.UnitPrice, subtotal = i.UnitPrice * i.Quantity })
                })
            });
        }).RequireAuthorization(policy => policy.RequireRole(Roles.Admin, Roles.Cashier));
        return app;
    }
}