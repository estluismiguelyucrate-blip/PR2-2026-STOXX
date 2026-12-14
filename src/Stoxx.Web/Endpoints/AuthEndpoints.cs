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

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/auth/status", async (AppDbContext db, ClaimsPrincipal user) =>
        {
            var setupRequired = !await db.Users.AnyAsync();
            return Results.Ok(new
            {
                setupRequired,
                setupAuthorizationRequired = false,
                authenticated = user.Identity?.IsAuthenticated == true,
                user = user.Identity?.IsAuthenticated == true
                    ? new { name = user.Identity.Name, role = user.FindFirstValue(ClaimTypes.Role) }
                    : null
            });
        });
        
        app.MapPost("/api/auth/setup", async (
            SetupRequest request,
            AppDbContext db,
            IPasswordHasher<AppUser> hasher) =>
        {
            var validation = RequestValidation.ValidateCredentials(request.Name, request.UserName, request.Password);
            if (validation is not null) return Results.BadRequest(new { message = validation });
            if (await db.Users.AnyAsync()) return Results.Conflict(new { message = "La configuración inicial ya se completó." });
        
            var user = new AppUser
            {
                Name = request.Name.Trim(),
                UserName = RequestValidation.NormalizeUserName(request.UserName),
                Role = Roles.Admin
            };
            user.PasswordHash = hasher.HashPassword(user, request.Password);
            db.Users.Add(user);
            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Results.Conflict(new { message = "No se pudo crear la cuenta inicial. Recarga la página e inténtalo otra vez." });
            }
        
            return Results.Ok(new { message = "Cuenta administradora creada. Inicia sesión para continuar." });
        }).AllowAnonymous();
        
        app.MapPost("/api/auth/login", async (
            LoginRequest request,
            AppDbContext db,
            IPasswordHasher<AppUser> hasher,
            HttpContext context) =>
        {
            if (string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrEmpty(request.Password))
                return Results.Json(new { message = "Usuario o contraseña incorrectos." }, statusCode: StatusCodes.Status401Unauthorized);
            var userName = RequestValidation.NormalizeUserName(request.UserName);
            var user = await db.Users.SingleOrDefaultAsync(x => x.UserName == userName);
            if (user is null || hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
                return Results.Json(new { message = "Usuario o contraseña incorrectos." }, statusCode: StatusCodes.Status401Unauthorized);
        
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("username", user.UserName)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
            return Results.Ok(new { name = user.Name, role = user.Role, userName = user.UserName });
        }).AllowAnonymous();
        
        app.MapPost("/api/auth/logout", async (HttpContext context) =>
        {
            await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.NoContent();
        }).RequireAuthorization();
        return app;
    }
}