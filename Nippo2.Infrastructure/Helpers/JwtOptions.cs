using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Protocols.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Nippo2.Infrastructure.Helpers;

public class JwtOptions
{
    public readonly string ValidIssuer;
    public readonly string ValidAudience;
    public readonly SymmetricSecurityKey IssuerSigningKey;
    public readonly bool ValidateIssuer;
    public readonly bool ValidateAudience;
    public readonly bool ValidateLifetime;
    public readonly bool ValidateIssuerSigningKey;

    public JwtOptions(IConfiguration configuration)
    {
        var jwtSection = configuration.GetSection("Jwt");

        ValidIssuer = jwtSection.GetValue<string>(nameof(ValidIssuer)) ?? throw new InvalidConfigurationException();

        ValidAudience = jwtSection.GetValue<string>(nameof(ValidAudience)) ?? throw new InvalidConfigurationException();

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(
                jwtSection.GetValue<string>(nameof(IssuerSigningKey)) ?? throw new InvalidConfigurationException()
            )
        );

        ValidateIssuer =
            jwtSection.GetValue<bool?>(nameof(ValidateIssuer)) ?? throw new InvalidConfigurationException();

        ValidateAudience =
            jwtSection.GetValue<bool?>(nameof(ValidateAudience)) ?? throw new InvalidConfigurationException();

        ValidateLifetime =
            jwtSection.GetValue<bool?>(nameof(ValidateLifetime)) ?? throw new InvalidConfigurationException();

        ValidateIssuerSigningKey =
            jwtSection.GetValue<bool?>(nameof(ValidateIssuerSigningKey)) ?? throw new InvalidConfigurationException();
    }
}
