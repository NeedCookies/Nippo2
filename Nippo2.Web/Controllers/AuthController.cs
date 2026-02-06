// using Microsoft.AspNetCore;
// using Microsoft.AspNetCore.Identity;
// using Microsoft.AspNetCore.Mvc;
// using Nippo2.Domain.Models.User;
// using OpenIddict.Abstractions;
// using OpenIddict.Server.AspNetCore;

// [ApiController]
// [Route("api/[controller]")]
// public class AuthController(
//     SignInManager<User> signInManager,
//     UserManager<User> userManager,
//     IOpenIddictApplicationManager appManager,
//     IOpenIddictAuthorizationManager authManager,
//     IOpenIddictScopeManager scopeManager
// ) : ControllerBase
// {
//     [HttpPost("token")]
//     [Produces("application/json")]
//     public async Task<IActionResult> Token()
//     {
//         var request = HttpContext.GetOpenIddictServerRequest();

//         if (request is null)
//         {
//             return BadRequest(new OpenIddictResponse { Error = OpenIddictConstants.Errors.InvalidRequest });
//         }

//         if (request.IsPasswordGrantType())
//         {
//             return await HandlePasswordGrantType(request);
//         }

//         if (request.IsClientCredentialsGrantType())
//         {
//             return await HandleClientCredentialsGrantType(request);
//         }

//         return BadRequest(new OpenIddictResponse { Error = OpenIddictConstants.Errors.UnsupportedGrantType });
//     }
// }
