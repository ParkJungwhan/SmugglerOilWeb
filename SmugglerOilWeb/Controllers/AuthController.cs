using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using SmugglerOilWeb.Contracts;
using SmugglerOilWeb.Data;
using SmugglerOilWeb.Models;
using SmugglerOilWeb.Services;

namespace SmugglerOilWeb.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public sealed class AuthController : ControllerBase
    {
        private readonly IUserRepository _repository;
        private readonly IPasswordHasher<UserAccount> _hasher;
        private readonly ITokenService _tokenService;

        public AuthController(IUserRepository repository, IPasswordHasher<UserAccount> hasher, ITokenService tokenService)
        {
            _repository = repository;
            _hasher = hasher;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
        {
            var email = request.Email?.Trim().ToLowerInvariant();
            var firstName = request.FirstName?.Trim();
            var lastName = request.LastName?.Trim();

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                return BadRequest(new { message = "Email, first name, last name are required." });
            }

            if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
            {
                return BadRequest(new { message = "Password must be at least 8 characters." });
            }

            var existing = await _repository.GetByEmailAsync(email, cancellationToken);
            if (existing is not null)
            {
                return Conflict(new { message = "Email already exists." });
            }

            var user = new UserAccount
            {
                Email = email,
                FirstName = firstName,
                LastName = lastName
            };

            user.PasswordHash = _hasher.HashPassword(user, request.Password);

            var created = await _repository.CreateAsync(user, cancellationToken);
            var token = _tokenService.CreateToken(created);
            return Created($"/api/users/{created.Id}", new AuthResponse(token, CreateResponse(created)));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
        {
            var email = request.Email?.Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { message = "Email and password are required." });
            }

            var user = await _repository.GetByEmailAsync(email, cancellationToken);
            if (user is null)
            {
                return Unauthorized();
            }

            var verified = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
            if (verified == PasswordVerificationResult.Failed)
            {
                return Unauthorized();
            }

            var token = _tokenService.CreateToken(user);
            return Ok(new AuthResponse(token, CreateResponse(user)));
        }

        private static AuthUserResponse CreateResponse(UserAccount user)
        {
            return new AuthUserResponse(user.Id, user.Email, user.FirstName, user.LastName, user.CreatedAt);
        }
    }
}
