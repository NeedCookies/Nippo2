using Microsoft.OpenApi.Models;
using Nippo2.Data.Extensions;
using Nippo2.Data.Helpers;
using Nippo2.Infrastructure.Extensions;
using Nippo2.Web.Extensions;

ConfigurationValidator.ValidateConfiguration();

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;

builder.Services.AddDbContextConfigured(configuration);
builder.Services.AddDataServices();

builder.Services.AddControllers();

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
});
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.UseDeveloperExceptionPage();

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
