using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Nippo2.Domain.Models.User;
using Nippo2.Infrastructure.Abstractions;
using Nippo2.Web.DTOs.Auth;

namespace Nippo2.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager,
    IJwtService jwtService
) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var user = AppUser.Create(request.Email, request.FirstName, request.LastName, request.Nickname, Roles.Student);

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        await userManager.AddToRoleAsync(user, Roles.Student.ToString());

        return Ok(
            new
            {
                user.Id,
                user.Email,
                user.Role,
            }
        );
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user == null)
            return Unauthorized("Invalid credentials");

        var result = await signInManager.CheckPasswordSignInAsync(user, request.Password, false);
        if (!result.Succeeded)
            return Unauthorized("Invalid credentials");

        var token = jwtService.GenerateJwtToken(user);

        return Ok(
            new
            {
                token,
                user.Id,
                user.Email,
                user.Role,
            }
        );
    }
}
