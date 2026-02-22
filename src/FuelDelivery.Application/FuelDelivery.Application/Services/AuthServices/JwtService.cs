using FuelDelivery.Application.Config;
using FuelDelivery.Application.Interfaces.IServices.IAuthServices;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace FuelDelivery.Application.Services.AuthServices;

public sealed class JwtService : IJwtService
{
    private readonly JwtSettings _options;
    private readonly SymmetricSecurityKey _key;

    public JwtService(IOptions<JwtSettings> options)
    {
        _options = options.Value;

        if (string.IsNullOrWhiteSpace(_options.SecretKey))
            throw new InvalidOperationException("JWT SecretKey is not configured.");

        _key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_options.SecretKey));
    }

    public (string Token, Guid Jti) GenerateAccessToken(
        Guid userId,
        string email,
        IList<string> roles)
    {
        var jti = Guid.NewGuid();

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(JwtRegisteredClaimNames.Email, email),
            new(JwtRegisteredClaimNames.Jti, jti.ToString()),
            new("userId", userId.ToString())
        };

        foreach (var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        var creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_options.AccessTokenExpiryMinutes),
            signingCredentials: creds
        );

        return (new JwtSecurityTokenHandler().WriteToken(token), jti);
    }

    public (string Raw, string Hash, DateTimeOffset Expiry, Guid Jti)
        GenerateRefreshToken()
    {
        var raw = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var jti = Guid.NewGuid();

        var expiry = DateTimeOffset.UtcNow
            .AddDays(_options.RefreshTokenExpiryDays);

        return (raw, HashToken(raw), expiry, jti);
    }

    public string HashToken(string token)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}