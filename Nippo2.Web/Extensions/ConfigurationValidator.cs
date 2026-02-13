using Microsoft.IdentityModel.Protocols.Configuration;

namespace Nippo2.Web.Extensions;

public static class ConfigurationValidator
{
    public static void ValidateConfiguration()
    {
        DotNetEnv.Env.Load();

        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ADMIN_PASSWORD")))
            throw new InvalidConfigurationException("Admin password is not set");

        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ADMIN_EMAIL")))
            throw new InvalidConfigurationException("Admin email is not set");
    }
}
