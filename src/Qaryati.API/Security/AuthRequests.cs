using System.ComponentModel.DataAnnotations;

namespace Qaryati.API.Security;

public sealed record RegisterRequest(
    [Required, EmailAddress, StringLength(256)]
    string Email,

    [Required, StringLength(128, MinimumLength = 12)]
    string Password);

public sealed record LoginRequest(
    [Required, EmailAddress, StringLength(256)]
    string Email,

    [Required, StringLength(128)]
    string Password);

public sealed record AssignRoleRequest(
    [Required, StringLength(50)]
    string Role);

