using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Mycroft.Server.Application;
using Mycroft.Server.Infrastructure;
using Mycroft.Server.Infrastructure.Persistence;
using Mycroft.Server.Infrastructure.Security;
using Mycroft.Server.Application.Services.Identity;
using Mycroft.Server.Services.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

if (builder.Environment.IsDevelopment())
{
    AddDevelopmentJwtDefaults(builder);
}

JwtOptions jwtOptions = builder.Configuration
    .GetSection(JwtOptions.SectionName)
    .Get<JwtOptions>()
    ?? throw new InvalidOperationException("JWT configuration is required.");

IReadOnlyList<SecurityKey> validationKeys = jwtOptions.CreateValidationKeys();

// EF Core — SQL Server
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<MycroftDbContext>(options =>
    options.UseSqlServer(connectionString, sqlOptions =>
        sqlOptions.EnableRetryOnFailure(maxRetryCount: 5)));

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            RoleClaimType = "Role",
            ValidateIssuerSigningKey = true,
            IssuerSigningKeys = validationKeys,
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateLifetime = true,
            RequireExpirationTime = true,
            RequireSignedTokens = true,
            ValidAlgorithms = [SecurityAlgorithms.RsaSha256],
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = options.DefaultPolicy;
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, HttpCurrentUser>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
}

if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseExceptionHandler();
    if (string.Equals(
        Environment.GetEnvironmentVariable("CORE_TRACKING_PERF_ENABLE_SERVER_TIMING"),
        "true",
        StringComparison.OrdinalIgnoreCase))
    {
        app.Use(async (context, next) =>
        {
            if (!context.Request.Path.StartsWithSegments("/api/v1"))
            {
                await next();
                return;
            }

            Stream originalResponseBody = context.Response.Body;
            await using MemoryStream responseBuffer = new();
            context.Response.Body = responseBuffer;
            long startTimestamp = Stopwatch.GetTimestamp();
            try
            {
                await next();
            }
            finally
            {
                context.Response.Body = originalResponseBody;
            }

            string durationMilliseconds = Stopwatch.GetElapsedTime(startTimestamp)
                .TotalMilliseconds
                .ToString("F3", CultureInfo.InvariantCulture);
            context.Response.Headers["Server-Timing"] = $"app;dur={durationMilliseconds}";
            responseBuffer.Position = 0;
            await responseBuffer.CopyToAsync(originalResponseBody, context.RequestAborted);
        });
    }

app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("/index.html").AllowAnonymous();

app.Run();

static void AddDevelopmentJwtDefaults(WebApplicationBuilder builder)
{
    string[] requiredSettings =
    [
        $"{JwtOptions.SectionName}:Issuer",
        $"{JwtOptions.SectionName}:Audience",
        $"{JwtOptions.SectionName}:ActiveKeyId",
        $"{JwtOptions.SectionName}:ActivePrivateKeyPem"
    ];

    if (requiredSettings.Any(setting => !string.IsNullOrWhiteSpace(builder.Configuration[setting])))
    {
        return;
    }

    using RSA rsa = RSA.Create(3072);
    builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
    {
        [$"{JwtOptions.SectionName}:Issuer"] = "mycroft-local-development",
        [$"{JwtOptions.SectionName}:Audience"] = "mycroft-local-development",
        [$"{JwtOptions.SectionName}:ActiveKeyId"] = "mycroft-local-ephemeral",
        [$"{JwtOptions.SectionName}:ActivePrivateKeyPem"] = rsa.ExportRSAPrivateKeyPem()
    });
}
