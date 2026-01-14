namespace Nippo2.Domain.Models.User;

public class User
{
    public Guid Id { get; private set; }

    public string FirstName { get; private set; } = null!;

    public string LastName { get; private set; } = null!;

    public string Nickname { get; private set; } = null!;

    public Roles Role { get; set; }
}
