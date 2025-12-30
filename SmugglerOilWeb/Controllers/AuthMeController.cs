using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmugglerOilWeb.Contracts;

namespace SmugglerOilWeb.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public sealed class AuthMeController : ControllerBase
    {
        [Authorize]
        [HttpGet("me")]
        public IActionResult Me()
        {
            var idValue = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (string.IsNullOrWhiteSpace(idValue) || !long.TryParse(idValue, out var id))
            {
                return Unauthorized();
            }

            var email = User.FindFirstValue(JwtRegisteredClaimNames.Email) ?? string.Empty;
            var firstName = User.FindFirstValue("first_name") ?? string.Empty;
            var lastName = User.FindFirstValue("last_name") ?? string.Empty;
            var createdAt = DateTime.UtcNow;

            return Ok(new AuthUserResponse(id, email, firstName, lastName, createdAt));
        }
    }
}
