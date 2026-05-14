namespace LibrarySystem.Api.Services
{
    public interface IJwtTokenService
    {
        JwtTokenResult GenerateToken(string username, string role);
    }

    public sealed record JwtTokenResult(string Token, DateTime ExpiresAt);
}
