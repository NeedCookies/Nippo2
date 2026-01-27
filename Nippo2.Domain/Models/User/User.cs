using Microsoft.AspNetCore.Identity;

namespace Nippo2.Domain.Models.User;

public class User : IdentityUser<Guid>
{
    public string? FirstName { get; private set; } = null!;

    public string? LastName { get; private set; } = null!;

    public string? Nickname { get; private set; } = null!;

    public Roles Role { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<UserLogin> UserLogins { get; set; } = new List<UserLogin>();
}

public class UserLogin : IdentityUserLogin<Guid>
{
    public DateTime LoginDate { get; set; } = DateTime.UtcNow;

    public string? IpAddress { get; set; }

    public string? UserAgent { get; set; }

    public string? DeviceInfo { get; set; }
}
