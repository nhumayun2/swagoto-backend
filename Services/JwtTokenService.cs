using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using SwagotoPortfolio.Api.Models;

namespace SwagotoPortfolio.Api.Services;

public sealed class JwtTokenService(IConfiguration config)
{
    public (string Token, DateTime ExpiresAtUtc) GenerateToken(AdminUser user)
    {
        string key = Environment.GetEnvironmentVariable("JWT_SECRET_KEY")
                     ?? config["Jwt:Key"]
                     ?? throw new InvalidOperationException("Jwt:Key is not configured.");
        string issuer = config["Jwt:Issuer"] ?? "SwagotoPortfolio.Api";
        string audience = config["Jwt:Audience"] ?? "SwagotoPortfolio.Client";
        int expiryHours = int.TryParse(config["Jwt:ExpiryHours"], out int h) ? h : 24;

        DateTime expires = DateTime.UtcNow.AddHours(expiryHours);
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        Claim[] claims =
        [
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Email, user.Email),
            new("displayName", user.DisplayName)
        ];

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expires,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expires);
    }
}
