using Microsoft.Extensions.DependencyInjection;
using Nippo2.Data.Helpers;

namespace Nippo2.Data.Extensions;

public static class ServiceCollectionExtension
{
    public static void AddDataServices(this IServiceCollection services)
    {
        services.AddScoped<SeedDataInitializer>();
    }
}
