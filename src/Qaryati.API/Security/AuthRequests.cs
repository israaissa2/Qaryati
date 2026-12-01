using System.ComponentModel.DataAnnotations;

namespace Qaryati.API.Security;

public sealed record RegisterRequest(
    [property: Required, EmailAddress, StringLength(256)]
    string Email,

    [property: Required, StringLength(128, MinimumLength = 12)]
    string Password);

public sealed record LoginRequest(
    [property: Required, EmailAddress, StringLength(256)]
    string Email,

    [property: Required, StringLength(128)]
    string Password);

public sealed record AssignRoleRequest(
    [property: Required, StringLength(50)]
    string Role);
