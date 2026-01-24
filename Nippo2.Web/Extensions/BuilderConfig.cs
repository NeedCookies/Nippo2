using Microsoft.EntityFrameworkCore;
using Nippo2.Data;

namespace Nippo2.Web.Extensions;

public static class BuilderConfig
{
    public static IServiceCollection AddDbContextConfigured(
        this IServiceCollection services,
        IConfiguration configuration
    ) =>
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("NippoDatabase"),
                b => b.MigrationsAssembly("Nippo2.Data")
            )
        );
}
