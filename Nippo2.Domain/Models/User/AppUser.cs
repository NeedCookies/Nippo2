using Microsoft.AspNetCore.Identity;

namespace Nippo2.Domain.Models.User;

public class AppUser : IdentityUser<Guid>
{
    private AppUser() { } // TODO: For EF, Bad moment that domain depeneds on it :(

    public string FirstName { get; private set; } = null!;

    public string LastName { get; private set; } = null!;

    public string Nickname { get; private set; } = null!;

    public Roles Role { get; set; } = Roles.Student;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public static AppUser Create(
        string email,
        string firstName,
        string lastName,
        string nickname,
        Roles role = Roles.Student
    )
    {
        if ((nickname.StartsWith("__") || nickname.EndsWith("__")) && role != Roles.Admin)
            throw new ArgumentException("Nickname can't start with underscore");

        return new AppUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            NormalizedEmail = email.ToUpperInvariant(),
            NormalizedUserName = email.ToUpperInvariant(),
            FirstName = firstName,
            LastName = lastName,
            Nickname = nickname,
            Role = role,
            EmailConfirmed = false,
            SecurityStamp = Guid.NewGuid().ToString(),
        };
    }

    public void ChangeRole(Roles newRole)
    {
        if (Role == Roles.Admin && newRole != Roles.Admin)
            throw new ArgumentException("Admin role cannot be changed");

        Role = newRole;
    }
}
