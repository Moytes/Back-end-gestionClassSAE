using Dapper;
using Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using Repositories;
using Repositories.IRepositories;
using Scalar.AspNetCore;
using Services;
using Services.IServices;
using System.Data;
using System.Text;
using Utilities.Filters;
using Utilities.Middleware;

var builder = WebApplication.CreateBuilder(args);

// ====================================================================
// CONFIGURACIÓN DE BASE DE DATOS
// ====================================================================

var connectionString = builder.Configuration.GetConnectionString("SupabaseConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(connectionString);
    options.UseSnakeCaseNamingConvention();
});

DefaultTypeMap.MatchNamesWithUnderscores = true;

builder.Services.AddScoped<IDbConnection>(sp => 
    new NpgsqlConnection(connectionString));

// ====================================================================
// SERVICIOS
// ====================================================================

builder.Services.AddScoped<IPasswordHashService, PasswordHashService>();
builder.Services.AddScoped<IJWTService, JWTService>();

// ====================================================================
// REPOSITORIOS (MS 2: Student & Academic)
// ====================================================================

builder.Services.AddScoped<IStudentRepositorie, StudentRepositorie>();
builder.Services.AddScoped<IStudentSupportRepositorie, StudentSupportRepositorie>();
builder.Services.AddScoped<IMaterialRepositorie, MaterialRepositorie>();
builder.Services.AddScoped<IAssignmentRepositorie, AssignmentRepositorie>();
builder.Services.AddScoped<IServiceRepositorie, ServiceRepositorie>();

// ====================================================================
// SEGURIDAD (JWT)
// ====================================================================

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]!))
        };
    });

// ====================================================================
// CONTROLADORES Y FILTROS
// ====================================================================

builder.Services.AddControllers(options =>
{
    options.Filters.Add<JSchemaResultFilter>();
});

// OpenAPI and Scalar Documentation (Más compatible con .NET 10)
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// Middleware de Excepciones Global (ST_ prefix)
app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options
            .WithTitle("USEBEQ - Clases MS API")
            .WithTheme(ScalarTheme.Purple)
            .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Redireccionar raíz a Scalar
app.MapGet("/", () => Results.Redirect("/scalar/v1")).ExcludeFromDescription();

app.Run();
