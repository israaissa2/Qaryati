using System.IdentityModel.Tokens.Jwt;
using Qaryati.Application.Interfaces;

namespace Qaryati.API.Security;

public sealed class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _accessor;

    public CurrentUser(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    public string? UserId =>
        _accessor.HttpContext?.User
            .FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

    public bool IsAuthenticated =>
        _accessor.HttpContext?.User
            .Identity?.IsAuthenticated == true;

    public bool IsInRole(string role)
    {
        return _accessor.HttpContext?.User
            .IsInRole(role) == true;
    }
}
