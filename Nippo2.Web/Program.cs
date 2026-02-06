// using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.OpenApi.Models;
using Nippo2.Data;
using Nippo2.Web.Extensions;

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;

// builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie();
builder.Services.AddAuthorization();

builder.Services.AddDbContextConfigured(configuration);

builder.Services.AddControllers();

builder.Services.AddIdentityApiEndpoints<IdentityUser>().AddEntityFrameworkStores<AppDbContext>();

// builder.Services.Configure<IdentityOptions>(options =>
// {
//     options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
//     options.Lockout.MaxFailedAccessAttempts = 5;
// });
// builder.Services.ConfigureApplicationCookie(options =>
// {
//     options.AccessDeniedPath = "/Identity/Account/AccessDenied";
//     options.Cookie.Name = "Nippo2";
//     options.Cookie.HttpOnly = true;
//     options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
//     options.LoginPath = "/Identity/Account/Login";
//     options.ReturnUrlParameter = CookieAuthenticationDefaults.ReturnUrlParameter;
//     options.SlidingExpiration = true;
// });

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

app.MapIdentityApi<IdentityUser>();
app.MapDefaultControllerRoute();

if (app.Environment.IsDevelopment())
{
    // app.MapSwagger().RequireAuthorization();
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

app.Run();
