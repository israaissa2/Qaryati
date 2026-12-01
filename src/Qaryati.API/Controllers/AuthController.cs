using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Qaryati.API.Security;
using Qaryati.Application.Common;
using Qaryati.Application.Interfaces;
using Qaryati.Infrastructure.Identity;

namespace Qaryati.API.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly UserManager<IdentityUser> _users;
    private readonly SignInManager<IdentityUser> _signIn;
    private readonly JwtTokenService _tokens;
    private readonly AuthDbContext _db;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        UserManager<IdentityUser> users,
        SignInManager<IdentityUser> signIn,
        JwtTokenService tokens,
        AuthDbContext db,
        ICurrentUser currentUser,
        ILogger<AuthController> logger)
    {
        _users = users;
        _signIn = signIn;
        _tokens = tokens;
        _db = db;
        _currentUser = currentUser;
        _logger = logger;
    }

    [HttpPost("register")]
    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("AuthAttempts")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(
        RegisterRequest request,
        CancellationToken cancellationToken)
    {
        await using var transaction =
            await _db.Database.BeginTransactionAsync(
                cancellationToken);

        var email = request.Email.Trim();

        var user = new IdentityUser
        {
            UserName = email,
            Email = email
        };

        var result = await _users.CreateAsync(
            user, request.Password);

        if (!result.Succeeded)
        {
            return IdentityFailure(result);
        }

        // Public registration never accepts a privileged role.
        result = await _users.AddToRoleAsync(
            user, Roles.Reader);

        if (!result.Succeeded)
        {
            return IdentityFailure(result);
        }

        await transaction.CommitAsync(
            cancellationToken);

        return StatusCode(201, new
        {
            UserId = user.Id,
            Role = Roles.Reader
        });
    }

    [HttpPost("login")]
    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("AuthAttempts")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(
        LoginRequest request)
    {
        var user = await _users.FindByEmailAsync(
            request.Email.Trim());

        if (user is null)
        {
            return InvalidCredentials();
        }

        var result =
            await _signIn.CheckPasswordSignInAsync(
                user,
                request.Password,
                lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            return InvalidCredentials();
        }

        var token = await _tokens.CreateAsync(user);

        return Ok(token);
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me()
    {
        var userId = _currentUser.UserId;

        if (userId is null)
        {
            return Unauthorized();
        }

        var user = await _users.FindByIdAsync(userId);

        if (user is null)
        {
            return Unauthorized();
        }

        return Ok(new
        {
            UserId = user.Id,
            user.Email,
            Roles = await _users.GetRolesAsync(user)
        });
    }

    [HttpPut("users/{userId}/role")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> AssignRole(
        string userId,
        AssignRoleRequest request,
        CancellationToken cancellationToken)
    {
        var allowedRoles = new[]
        {
            Roles.Reader,
            Roles.Editor,
            Roles.Verifier
        };

        if (!allowedRoles.Contains(request.Role))
        {
            return Problem(
                statusCode: 400,
                title: "Invalid role assignment.");
        }

        await using var transaction =
            await _db.Database.BeginTransactionAsync(
                cancellationToken);

        var user = await _users.FindByIdAsync(userId);

        if (user is null)
        {
            return Problem(
                statusCode: 404,
                title: "User not found.");
        }

        if (await _users.IsInRoleAsync(
                user, Roles.Admin))
        {
            return Problem(
                statusCode: 403,
                title: "Bootstrap administrator role cannot be modified.");
        }

        var currentRoles =
            await _users.GetRolesAsync(user);

        if (currentRoles.Count == 1 &&
            currentRoles.Contains(request.Role))
        {
            return NoContent();
        }

        var rolesToRemove = currentRoles
            .Where(role => role != request.Role)
            .ToList();

        if (rolesToRemove.Count > 0)
        {
            var removeResult =
                await _users.RemoveFromRolesAsync(
                    user, rolesToRemove);

            if (!removeResult.Succeeded)
            {
                return IdentityFailure(removeResult);
            }
        }

        if (!currentRoles.Contains(request.Role))
        {
            var addResult =
                await _users.AddToRoleAsync(
                    user, request.Role);

            if (!addResult.Succeeded)
            {
                return IdentityFailure(addResult);
            }
        }

        // Invalidate previously issued tokens.
        var stampResult =
            await _users.UpdateSecurityStampAsync(user);

        if (!stampResult.Succeeded)
        {
            return IdentityFailure(stampResult);
        }

        await transaction.CommitAsync(
            cancellationToken);

        _logger.LogInformation(
            "Role changed by {ActorId} for {TargetUserId} to {Role}",
            _currentUser.UserId,
            userId,
            request.Role);

        return NoContent();
    }

    private IActionResult InvalidCredentials()
    {
        return Problem(
            statusCode: 401,
            title: "Invalid credentials or account unavailable.");
    }

    private IActionResult IdentityFailure(
        IdentityResult result)
    {
        var errors = result.Errors
            .GroupBy(x => x.Code)
            .ToDictionary(
                group => group.Key,
                group => group
                    .Select(x => x.Description)
                    .ToArray());

        return ValidationProblem(
            new ValidationProblemDetails(errors));
    }
}

