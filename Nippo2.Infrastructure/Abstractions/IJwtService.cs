using Nippo2.Domain.Models.User;

namespace Nippo2.Infrastructure.Abstractions;

public interface IJwtService
{
    string GenerateJwtToken(AppUser user);
}
