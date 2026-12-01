using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Qaryati.Application.Common;
using Qaryati.Application.Interfaces;

namespace Qaryati.API.Security;

public static class AuthenticationRegistration
{
    public static IServiceCollection AddQaryatiAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var settings = configuration
            .GetSection("Jwt")
            .Get<JwtSettings>()
            ?? new JwtSettings();

        if (Encoding.UTF8.GetByteCount(settings.Key) < 32)
        {
            throw new InvalidOperationException(
                "A JWT signing key of at least 32 bytes is required.");
        }

        if (string.IsNullOrWhiteSpace(settings.Issuer) ||
            string.IsNullOrWhiteSpace(settings.Audience) ||
            settings.ExpirationMinutes is < 1 or > 60)
        {
            throw new InvalidOperationException(
                "Invalid JWT configuration.");
        }

        services.AddSingleton(settings);

        services.AddHttpContextAccessor();

        services.AddScoped<ICurrentUser, CurrentUser>();

        services.AddScoped<JwtTokenService>();

        services.AddAuthentication(
            JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;

                options.IncludeErrorDetails = false;

                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = settings.Issuer,

                        ValidateAudience = true,
                        ValidAudience = settings.Audience,

                        ValidateLifetime = true,
                        RequireExpirationTime = true,

                        ValidateIssuerSigningKey = true,

                        IssuerSigningKey =
                            new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(settings.Key)),

                        ValidAlgorithms = new[]
                        {
                            SecurityAlgorithms.HmacSha256
                        },

                        NameClaimType =
                            JwtRegisteredClaimNames.Sub,

                        RoleClaimType = "role",

                        ClockSkew = TimeSpan.FromSeconds(30)
                    };

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        var userId = context.Principal?
                            .FindFirst(JwtRegisteredClaimNames.Sub)?
                            .Value;

                        var tokenStamp = context.Principal?
                            .FindFirst("sst")?.Value;

                        if (string.IsNullOrWhiteSpace(userId) ||
                            string.IsNullOrWhiteSpace(tokenStamp))
                        {
                            context.Fail("Invalid token.");
                            return;
                        }

                        var users = context.HttpContext
                            .RequestServices
                            .GetRequiredService<
                                UserManager<IdentityUser>>();

                        var user = await users.FindByIdAsync(userId);

                        if (user is null ||
                            await users.GetSecurityStampAsync(user)
                                != tokenStamp)
                        {
                            context.Fail("Token is no longer valid.");
                        }
                    }
                };
            });

        services.AddAuthorization(options =>
        {
            options.AddPolicy("CanEdit", policy =>
                policy.RequireRole(
                    Roles.Editor, Roles.Admin));

            options.AddPolicy("CanVerify", policy =>
                policy.RequireRole(
                    Roles.Verifier, Roles.Admin));

            options.AddPolicy("AdminOnly", policy =>
                policy.RequireRole(Roles.Admin));
        });

        return services;
    }
}
