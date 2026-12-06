using System.Text;
using catdog_backend_api.Middleware;
using catdog_backend_domain;
using catdog_backend_domain.models;
using catdog_backend_domain.services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Rewrite;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();

// Database provider (Sqlite default for local dev & containerized publishing, SqlServer optional)
var dbProvider = builder.Configuration["Database:Provider"] ?? "Sqlite";
var sqliteConnectionString = builder.Configuration.GetConnectionString("Sqlite") ?? "Data Source=catdog.db";
if (!dbProvider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
{
    var sqliteBuilder = new SqliteConnectionStringBuilder(sqliteConnectionString);
    if (!string.IsNullOrWhiteSpace(sqliteBuilder.DataSource) &&
        !sqliteBuilder.DataSource.Equals(":memory:", StringComparison.OrdinalIgnoreCase))
    {
        var dbDirectory = Path.GetDirectoryName(sqliteBuilder.DataSource);
        if (!string.IsNullOrWhiteSpace(dbDirectory))
        {
            Directory.CreateDirectory(dbDirectory);
        }
    }
}

builder.Services.AddDbContext<Context>(options =>
{
    if (dbProvider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
    {
        options.UseSqlServer(builder.Configuration.GetConnectionString("WebApiDatabase"));
    }
    else
    {
        options.UseSqlite(sqliteConnectionString);
    }
});

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

// Domain services & DI
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITipoEventoService, TipoEventoService>();
builder.Services.AddScoped<IEntidadeService, EntidadeService>();
builder.Services.AddScoped<IAnimalService, AnimalService>();
builder.Services.AddScoped<IEventoService, EventoService>();

// CORS for Angular frontend
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:4200", "http://127.0.0.1:4200" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("CatDogFrontend", policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Authentication: JWT Bearer (+ optional Google OAuth only when configured)
var authBuilder = builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer();

builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IConfiguration>((options, config) =>
    {
        var jwtKey = config["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(jwtKey))
        {
            jwtKey = "CatDogDevSecretKey_ChangeInProduction_AtLeast32Chars!";
        }
        var jwtIssuer = config["Jwt:Issuer"] ?? "CatDogApi";
        var jwtAudience = config["Jwt:Audience"] ?? "CatDogFrontend";

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

var googleSection = builder.Configuration.GetSection("Authentication:Google");
var googleClientId = googleSection["ClientId"];
var googleClientSecret = googleSection["ClientSecret"];
if (!string.IsNullOrWhiteSpace(googleClientId) && !string.IsNullOrWhiteSpace(googleClientSecret))
{
    authBuilder.AddGoogle(options =>
    {
        options.ClientId = googleClientId;
        options.ClientSecret = googleClientSecret;
    });
}

builder.Services.AddAuthorization();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "CatDog API",
        Version = "v1",
        Description = "API REST para a plataforma CatDog de linha do tempo e cuidados de pets."
    });

    var bearerScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Informe o token JWT no formato: Bearer {seu_token}",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Reference = new OpenApiReference
        {
            Type = ReferenceType.SecurityScheme,
            Id = "Bearer"
        }
    };

    c.AddSecurityDefinition("Bearer", bearerScheme);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { bearerScheme, Array.Empty<string>() }
    });
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseForwardedHeaders();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    var configuredUrls = builder.Configuration["ASPNETCORE_URLS"] ?? string.Empty;
    var hasHttpsPort = !string.IsNullOrWhiteSpace(builder.Configuration["HTTPS_PORT"])
        || !string.IsNullOrWhiteSpace(builder.Configuration["ASPNETCORE_HTTPS_PORTS"])
        || configuredUrls.Contains("https://", StringComparison.OrdinalIgnoreCase);
    if (hasHttpsPort)
    {
        app.UseHttpsRedirection();
    }
}

// Ensure uploads directory exists and serve static files (+ Angular SPA bundle when present)
var webRoot = string.IsNullOrWhiteSpace(app.Environment.WebRootPath)
    ? Path.Combine(app.Environment.ContentRootPath, "wwwroot")
    : app.Environment.WebRootPath;
Directory.CreateDirectory(Path.Combine(webRoot, "uploads"));
var hasSpaBundle = File.Exists(Path.Combine(webRoot, "index.html"));

if (hasSpaBundle)
{
    app.UseDefaultFiles();
}

app.UseStaticFiles();
app.UseCors("CatDogFrontend");
app.UseAuthentication();
app.UseAuthorization();

// Initialize DB schema and idempotent seed data on startup
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<Context>();
    var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<Usuario>>();
    await DbInitializer.InitializeAsync(context, passwordHasher);
}

app.MapGet("/health", () => Results.Ok(new { status = "healthy" })).AllowAnonymous();
app.MapControllers();

if (hasSpaBundle)
{
    app.MapFallbackToFile("index.html");
}
else if (app.Environment.IsDevelopment())
{
    var rewriteOptions = new RewriteOptions();
    rewriteOptions.AddRedirect("^$", "swagger");
    app.UseRewriter(rewriteOptions);
}

app.Run();

public partial class Program { }
