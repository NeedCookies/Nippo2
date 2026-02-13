using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Nippo2.Domain.Models.User;

namespace Nippo2.Data.Helpers;

public class SeedDataInitializer(ILogger<SeedDataInitializer> logger, IServiceProvider serviceProvider)
{
    public async Task SeedData()
    {
        using var scope = serviceProvider.CreateScope();

        await SeedRoles(scope);
        await SeedAdminRole(scope);
    }

    private async Task SeedRoles(IServiceScope scope)
    {
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        var customRoles = Enum.GetNames<Roles>();

        foreach (var roleName in customRoles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(
                    new IdentityRole<Guid> { Name = roleName, NormalizedName = roleName.ToUpper() }
                );

                logger.LogInformation($"Role {roleName} seeded");
            }
        }
    }

    private async Task SeedAdminRole(IServiceScope scope)
    {
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

        var email =
            Environment.GetEnvironmentVariable("ADMIN_EMAIL") ?? throw new ArgumentException("Admin email is not set");
        var password =
            Environment.GetEnvironmentVariable("ADMIN_PASSWORD")
            ?? throw new ArgumentException("Admin password is not set");

        var admin = AppUser.Create(email, "Admin", "System", "__System Admin__", Roles.Admin);
        IdentityResult? result = null;
        var existingAdmin = await userManager.FindByEmailAsync(email!);

        // Reset password for existing admin
        if (existingAdmin is not null)
        {
            var token = await userManager.GeneratePasswordResetTokenAsync(existingAdmin);

            var passwordResult = await userManager.ResetPasswordAsync(existingAdmin, token, password);

            if (!passwordResult.Succeeded)
            {
                logger.LogError(
                    $"Failed to update admin password: {string.Join(", ", passwordResult.Errors.Select(e => e.Description))}"
                );
            }

            existingAdmin.ChangeRole(Roles.Admin);
            result = await userManager.UpdateAsync(existingAdmin);
        }
        else
        {
            result = await userManager.CreateAsync(admin);
        }

        if (result.Succeeded)
        {
            logger.LogInformation(existingAdmin is null ? "Admin created" : "Admin updated");
        }
        else
        {
            logger.LogError(
                $"Failed to create or update admin: {string.Join(", ", result.Errors.Select(e => e.Description))}"
            );
        }
    }
}
