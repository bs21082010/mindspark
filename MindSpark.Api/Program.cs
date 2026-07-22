using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using MindSpark.Shared.Data;

var builder = WebApplication.CreateBuilder(args);

var connStr = Environment.GetEnvironmentVariable("DATABASE_URL")
    ?? builder.Configuration.GetConnectionString("DefaultConnection");

if (connStr is not null)
{
    builder.Services.AddDbContext<AppDbContext>(o => o.UseNpgsql(connStr));
}
else
{
    builder.Services.AddDbContext<AppDbContext>();
}

var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET")
    ?? builder.Configuration["Jwt:Secret"]
    ?? "dev-secret-key-change-in-production";
var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));
builder.Services.AddSingleton(key);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        o.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    SeedData.Initialize(db);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

var wasmPublishDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "MindSpark.Wasm", "publish", "wwwroot"));
if (Directory.Exists(wasmPublishDir))
{
    app.UseCors();
    app.Use(async (ctx, next) =>
    {
        var path = ctx.Request.Path.Value ?? "";
        if (!path.StartsWith("/api"))
        {
            var filePath = Path.Combine(wasmPublishDir, path.TrimStart('/'));
            if (!System.IO.File.Exists(filePath) && !path.StartsWith("/_framework") && path != "/")
                ctx.Request.Path = "/index.html";
        }
        await next();
    });
    var contentTypeProvider = new FileExtensionContentTypeProvider();
    contentTypeProvider.Mappings[".dat"] = "application/octet-stream";
    var staticFileOptions = new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(wasmPublishDir),
        ContentTypeProvider = contentTypeProvider
    };
    app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = new PhysicalFileProvider(wasmPublishDir) });
    app.UseStaticFiles(staticFileOptions);
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();
}
else
{
    app.UseCors();
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();
}
app.Run();
