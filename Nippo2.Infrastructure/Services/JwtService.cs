using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using Nippo2.Domain.Models.User;
using Nippo2.Infrastructure.Abstractions;
using Nippo2.Infrastructure.Helpers;

namespace Nippo2.Infrastructure.Services;

public class JwtService(JwtOptions jwtOptions) : IJwtService
{
    public string GenerateJwtToken(AppUser user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email!),
            new Claim("role", user.Role.ToString()),
        };

        var creds = new SigningCredentials(jwtOptions.IssuerSigningKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtOptions.ValidIssuer,
            audience: jwtOptions.ValidAudience,
            claims: claims,
            expires: DateTime.Now.AddDays(1),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
