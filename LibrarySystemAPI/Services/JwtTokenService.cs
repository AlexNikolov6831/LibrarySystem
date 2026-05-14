using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace LibrarySystem.Api.Services
{
    public class JwtTokenService : IJwtTokenService
    {
        private readonly IConfiguration _config;
        private static readonly TimeSpan TokenLifetime = TimeSpan.FromHours(1);

        public JwtTokenService(IConfiguration config)
        {
            _config = config;
        }

        public JwtTokenResult GenerateToken(string username, string role)
        {
            var jwtKey = _config["Jwt:Key"]
                ?? throw new InvalidOperationException("Jwt:Key configuration value is missing.");
            var jwtIssuer = _config["Jwt:Issuer"]
                ?? throw new InvalidOperationException("Jwt:Issuer configuration value is missing.");
            var jwtAudience = _config["Jwt:Audience"]
                ?? throw new InvalidOperationException("Jwt:Audience configuration value is missing.");

            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role)
            };

            var expiresAt = DateTime.UtcNow.Add(TokenLifetime);

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials);

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return new JwtTokenResult(tokenString, expiresAt);
        }
    }
}
