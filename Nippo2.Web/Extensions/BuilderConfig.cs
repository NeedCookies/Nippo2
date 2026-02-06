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

    // public static IServiceCollection AddAuth(this IServiceCollection services)
    // {
    //     services
    //         .AddAuthentication(options =>
    //         {
    //             options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    //             options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    //             options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    //         })
    //         .AddJwtBearer(options =>
    //         {
    //             options.TokenValidationParameters = new TokenValidationParameters
    //             {
    //                 ValidateIssuer = true,
    //                 ValidateAudience = true,
    //                 ValidateLifetime = true,
    //                 ValidateIssuerSigningKey = true,
    //                 ValidIssuer = configuration["Jwt:Issuer"],
    //                 ValidAudience = configuration["Jwt:Audience"],
    //                 IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!)),
    //             };
    //         });

    //     services.AddAuthorization();

    //     return services;
    // }
}
