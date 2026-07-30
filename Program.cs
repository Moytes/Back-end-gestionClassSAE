using Back_end_clases.Infrastructure.Data;
using Back_end_clases.Infrastructure.Data.Interceptors;
using Back_end_clases.Infrastructure.Storage;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(builder.Environment.ContentRootPath, ".keys")))
    .SetApplicationName("Back-end-gestionClassSAE");

// ====================================================================
// CONFIGURACIÓN DE BASE DE DATOS
// ====================================================================

var connectionString = builder.Configuration.GetConnectionString("MaterialsDb");

builder.Services.AddScoped<UpdateAuditableEntitiesInterceptor>();

builder.Services.AddDbContext<MaterialsDbContext>((sp, options) =>
{
    var interceptor = sp.GetRequiredService<UpdateAuditableEntitiesInterceptor>();
    options.UseNpgsql(connectionString, npgsqlOptions =>
           {
               npgsqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
               npgsqlOptions.CommandTimeout(120);
           })
           .UseSnakeCaseNamingConvention()
           .AddInterceptors(interceptor);
});

// ====================================================================
// ALMACENAMIENTO DE ARCHIVOS (Cloudflare R2) Y LÍMITES DE UPLOAD
// ====================================================================

builder.Services.Configure<R2Options>(builder.Configuration.GetSection(R2Options.SectionName));
builder.Services.AddSingleton<IR2StorageService, R2StorageService>();

const long maxUploadBytes = 209_715_200; // 200 MB
builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = maxUploadBytes);
builder.Services.Configure<FormOptions>(options => options.MultipartBodyLengthLimit = maxUploadBytes);

// ====================================================================
// MEDIATR (CQRS)
// ====================================================================

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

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
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "defaultIssuer",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "defaultAudience",
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"] ?? "default_secret_key_needs_to_be_long_enough"))
        };

        // El token puede llegar como Bearer header o como cookie httpOnly "jwt"
        // (reenviada por el Gateway). Mismo patrón que Back-end-SAEV3.
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var token = context.Request.Headers["Authorization"]
                    .FirstOrDefault()?.Split(" ").Last();

                if (string.IsNullOrEmpty(token))
                    token = context.Request.Cookies["jwt"];

                if (!string.IsNullOrEmpty(token))
                    context.Token = token;

                return Task.CompletedTask;
            }
        };
    });

// ====================================================================
// CONTROLADORES
// ====================================================================

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Sin esto, enums como EstadoAsignacion se serializan como su valor
        // numérico (0,1,2,3) en vez de "PENDIENTE"/"EN_PROGRESO"/etc., que es
        // lo que ya espera el frontend (alumno.ts compara contra strings).
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

// OpenAPI and Scalar Documentation
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options
            .WithTitle("MaterialsManagement.Microservice API")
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

// ====================================================================
// APLICAR MIGRACIONES AUTOMÁTICAMENTE AL INICIAR
// ====================================================================
if (builder.Configuration.GetValue("Database:ApplyMigrationsOnStartup", true))
{
    try
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<MaterialsDbContext>();
        dbContext.Database.Migrate();
    }
    catch (Exception ex) when (ex is NpgsqlException or TimeoutException or InvalidOperationException)
    {
        app.Logger.LogError(ex, "No se pudieron aplicar migraciones al iniciar. La API seguirá levantando; revisa conexión a PostgreSQL/Neon.");
    }
}

app.Run();
