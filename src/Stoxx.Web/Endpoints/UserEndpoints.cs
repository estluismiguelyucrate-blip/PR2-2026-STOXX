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

public static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/users", async (AppDbContext db) =>
            Results.Ok(await db.Users.OrderBy(x => x.Name)
                .Select(x => new { x.Id, x.Name, userName = x.UserName, x.Role })
                .ToListAsync()))
            .RequireAuthorization(policy => policy.RequireRole(Roles.Admin));
        
        app.MapPost("/api/users", async (
            CreateUserRequest request,
            AppDbContext db,
            IPasswordHasher<AppUser> hasher) =>
        {
            var validation = RequestValidation.ValidateCredentials(request.Name, request.UserName, request.Password);
            if (validation is not null) return Results.BadRequest(new { message = validation });
            if (request.Role is not (Roles.Admin or Roles.Cashier or Roles.Inventory))
                return Results.BadRequest(new { message = "Selecciona un rol válido." });
        
            var userName = RequestValidation.NormalizeUserName(request.UserName);
            if (await db.Users.AnyAsync(x => x.UserName == userName))
                return Results.Conflict(new { message = "Ese usuario ya existe." });
        
            var user = new AppUser { Name = request.Name.Trim(), UserName = userName, Role = request.Role };
            user.PasswordHash = hasher.HashPassword(user, request.Password);
            db.Users.Add(user);
            await db.SaveChangesAsync();
            return Results.Created($"/api/users/{user.Id}", new { user.Id, user.Name, userName = user.UserName, user.Role });
        }).RequireAuthorization(policy => policy.RequireRole(Roles.Admin));
        return app;
    }
}