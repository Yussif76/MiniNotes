
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MiniNotes.Application.Interfaces.Auth;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MiniNotes.Infrastructure.Services
{
    public class AuthTokenGenerator : IAuthTokenGenerate
    {
        private readonly IConfiguration _configuration;

        public AuthTokenGenerator(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken(string userId, string userName)
        {
            var jwtSettings = _configuration.GetSection("JWT");
            var secretKey = jwtSettings["Key"];
            var audience = jwtSettings["Audience"];
            var issuer = jwtSettings["Issuer"];
            var expirationMinutes = int.Parse(jwtSettings["DurationInMinutes"] ?? "60");

            if (string.IsNullOrWhiteSpace(secretKey))
            {
                throw new InvalidOperationException("JWT is not configured");
            }
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Name, userName)
            };

            var token = new JwtSecurityToken
                (
                issuer: issuer,
                audience: audience,
                signingCredentials: credentials,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expirationMinutes)
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
