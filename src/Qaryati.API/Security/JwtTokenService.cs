using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace Qaryati.API.Security;

public sealed record TokenResponse(
    string AccessToken,
    string TokenType,
    DateTime ExpiresAt,
    IReadOnlyList<string> Roles);

public sealed class JwtTokenService
{
    private readonly JwtSettings _settings;
    private readonly UserManager<IdentityUser> _users;

    public JwtTokenService(
        JwtSettings settings,
        UserManager<IdentityUser> users)
    {
        _settings = settings;
        _users = users;
    }

    public async Task<TokenResponse> CreateAsync(
        IdentityUser user)
    {
        var roles = await _users.GetRolesAsync(user);

        var securityStamp =
            await _users.GetSecurityStampAsync(user);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString()),
            new("sst", securityStamp)
        };

        claims.AddRange(
            roles.Select(role => new Claim("role", role)));

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_settings.Key));

        var credentials = new SigningCredentials(
            key, SecurityAlgorithms.HmacSha256);

        var expiresAt = DateTime.UtcNow.AddMinutes(
            _settings.ExpirationMinutes);

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expiresAt,
            signingCredentials: credentials);

        return new TokenResponse(
            new JwtSecurityTokenHandler().WriteToken(token),
            "Bearer",
            expiresAt,
            roles.ToList());
    }
}
