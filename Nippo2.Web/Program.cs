using System.IdentityModel.Tokens.Jwt;
using Microsoft.OpenApi.Models;
using Nippo2.Data.Extensions;
using Nippo2.Data.Helpers;
using Nippo2.Infrastructure.Extensions;
using Nippo2.Web.Extensions;
using Nippo2.Web.Filters;

ConfigurationValidator.ValidateConfiguration();

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;

builder.Services.AddDbContextConfigured(configuration);
builder.Services.AddDataServices();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.MaxDepth = 64;
    });
builder.Services.AddScoped<DebugAuthFilter>();

builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "AllowFrontend",
        policy =>
        {
            policy
                .WithOrigins("http://localhost:3000")
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials()
                .WithMethods("GET", "PUT", "POST", "DELETE", "PATCH", "OPTIONS");
        }
    );
});

// Отключаем маппинг claim типов для корректной работы с JWT
JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

builder.Services.AddInfrastructureServices();
builder.Services.AddAuthServices(configuration);

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc(
        "v1",
        new OpenApiInfo
        {
            Title = "API автоматизированной информационной системы поддержки образовательного процесса",
            Version = "v1",
        }
    );

    options.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            Description =
                "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer",
        }
    );

    options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" },
                },
                Array.Empty<string>()
            },
        }
    );
});
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.UseDeveloperExceptionPage();

app.UseCors("AllowFrontend");

// app.MapIdentityApi<IdentityUser>();
app.MapDefaultControllerRoute();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet(
        "/weatherforecast",
        (HttpContext httpContext) =>
        {
            var forecast = Enumerable
                .Range(1, 5)
                .Select(index => new
                {
                    Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    TemperatureC = Random.Shared.Next(-20, 55),
                })
                .ToArray();
            return forecast;
        }
    )
    .WithName("GetWeatherForecast")
    .RequireAuthorization();

using var scope = app.Services.CreateScope();
var seeder = scope.ServiceProvider.GetRequiredService<SeedDataInitializer>();
await seeder.SeedData();

app.Run();
