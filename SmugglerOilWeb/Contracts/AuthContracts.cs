namespace SmugglerOilWeb.Contracts
{
    public sealed record RegisterRequest(string Email, string Password, string FirstName, string LastName);

    public sealed record LoginRequest(string Email, string Password);

    public sealed record AuthUserResponse(long Id, string Email, string FirstName, string LastName, DateTime CreatedAt);

    public sealed record AuthResponse(string Token, AuthUserResponse User);
}
