using Agenda.Api.Data;
using Agenda.Api.Repositories;
using Agenda.Api.Services;
using Agenda.Api.Mappings;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System;

var builder = WebApplication.CreateBuilder(args);

// Configuration
var configuration = builder.Configuration;

// DbContext: support env override and SQLite fallback for local development
var envConn = Environment.GetEnvironmentVariable("DEFAULT_CONNECTION");
var connectionString = !string.IsNullOrWhiteSpace(envConn)
    ? envConn
    : configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    // No connection string configured — use a local SQLite file for easy local development
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlite("Data Source=agenda_dev.db"));
}
else
{
    // Try to detect MySQL-style connection strings (simple heuristic)
    if (connectionString.IndexOf("Server=", StringComparison.OrdinalIgnoreCase) >= 0 ||
        connectionString.IndexOf("Port=", StringComparison.OrdinalIgnoreCase) >= 0 ||
        connectionString.IndexOf("Uid=", StringComparison.OrdinalIgnoreCase) >= 0 ||
        connectionString.IndexOf("User=", StringComparison.OrdinalIgnoreCase) >= 0)
    {
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
    }
    else
    {
        // Treat as SQLite connection string
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(connectionString));
    }
}

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// FluentValidation
builder.Services.AddControllers().AddFluentValidation(fv => fv.RegisterValidatorsFromAssemblyContaining<Program>());

// Repositories & Services
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IContactRepository, ContactRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IContactService, ContactService>();

// Authentication - JWT
var jwtSection = configuration.GetSection("Jwt");
var jwtKeyValue = jwtSection.GetValue<string>("Key");
if (string.IsNullOrWhiteSpace(jwtKeyValue))
{
    throw new InvalidOperationException("JWT Key is not configured. Set Jwt:Key in appsettings or the environment.");
}
var key = Encoding.ASCII.GetBytes(jwtKeyValue);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSection.GetValue<string>("Issuer"),
        ValidAudience = jwtSection.GetValue<string>("Audience"),
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

// Swagger with JWT support
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Agenda API", Version = "v1" });
    var jwtScheme = new OpenApiSecurityScheme
    {
        Scheme = "bearer",
        BearerFormat = "JWT",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\""
    };
    c.AddSecurityDefinition("Bearer", jwtScheme);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { jwtScheme, new string[] { } }
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Development: enable Swagger and do NOT force HTTPS redirection to avoid
    // developer certificate issues when calling the API via HTTP from tools
    // (PowerShell, browser with untrusted dev certs, etc.).
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    // Production (or non-development): enforce HTTPS redirection and HSTS as usual.
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
