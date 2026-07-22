using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using MindSpark.Shared.Data;
using MindSpark.Shared.Models;
using MindSparkWeb.Components;
using MindSparkWeb.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContext<WebDbContext>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.LogoutPath = "/login";
        options.AccessDeniedPath = "/login";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
    });

builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<WebDbContext>();
    SeedData.Initialize(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();
app.UseAuthentication();
app.UseAuthorization();

app.MapPost("/api/account/login", async (HttpContext http, LoginRequest req, WebDbContext db) =>
{
    var user = db.Users.FirstOrDefault(u => u.Username == req.Username);
    if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
        return Results.Json(new { success = false, error = "Invalid username or password" }, statusCode: 401);

    var claims = new List<Claim>
    {
        new(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new(ClaimTypes.Name, user.Username),
        new(ClaimTypes.GivenName, user.FullName),
        new(ClaimTypes.Role, user.Role.ToString()),
        new("TeacherType", user.TeacherType?.ToString() ?? ""),
        new("Points", user.Points.ToString())
    };

    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    var principal = new ClaimsPrincipal(identity);
    await http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

    return Results.Ok(new { success = true });
});

app.MapPost("/api/account/register", async (HttpContext http, RegisterRequest req, WebDbContext db) =>
{
    if (db.Users.Any(u => u.Username == req.Username || u.Email == req.Email))
        return Results.Json(new { success = false, error = "Username or email already exists" }, statusCode: 400);

    var user = new User
    {
        Username = req.Username,
        Email = req.Email,
        FullName = req.FullName,
        PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
        Role = req.Role,
        TeacherType = req.Role == UserRole.Teacher ? req.TeacherType : null,
    };

    db.Users.Add(user);
    await db.SaveChangesAsync();

    var claims = new List<Claim>
    {
        new(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new(ClaimTypes.Name, user.Username),
        new(ClaimTypes.GivenName, user.FullName),
        new(ClaimTypes.Role, user.Role.ToString()),
        new("TeacherType", user.TeacherType?.ToString() ?? ""),
        new("Points", "0")
    };

    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    var principal = new ClaimsPrincipal(identity);
    await http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

    return Results.Ok(new { success = true });
});

app.MapPost("/api/account/logout", async (HttpContext http) =>
{
    await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Ok(new { success = true });
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

public record LoginRequest(string Username, string Password);
public record RegisterRequest(string Username, string Email, string FullName, string Password, UserRole Role, TeacherType? TeacherType);
