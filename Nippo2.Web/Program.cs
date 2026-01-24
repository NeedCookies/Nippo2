// using Microsoft.OpenApi.Models;
using Nippo2.Web.Extensions;

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;

builder.Services.AddDbContextConfigured(configuration);

// builder.Services.AddSwaggerGen(options =>
// {
//     options.SwaggerDoc(
//         "v1",
//         new OpenApiInfo
//         {
//             Title = "API автоматизированной информационной системы поддержки образовательного процесса",
//             Version = "v1",
//         }
//     );
// });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => "Hello World!");

app.Run();
