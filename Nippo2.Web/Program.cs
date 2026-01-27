// using Microsoft.OpenApi.Models;
using Microsoft.OpenApi.Models;
using Nippo2.Data;
using Nippo2.Domain.Models.User;
using Nippo2.Web.Extensions;

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;

builder.Services.AddAuthentication();

builder.Services.AddAuthorization();

builder.Services.AddIdentityApiEndpoints<User>().AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddDbContextConfigured(configuration);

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

app.MapIdentityApi<User>();

if (app.Environment.IsDevelopment())
{
    // app.MapSwagger().RequireAuthorization();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => "Hello World!");

app.Run();
