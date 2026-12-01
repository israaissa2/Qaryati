using Microsoft.AspNetCore.Identity;
using Qaryati.Application.Common;
using Qaryati.Infrastructure.Identity;

namespace Qaryati.API.Security;

public static class AuthSeeder
{
    public static async Task SeedAsync(
        IServiceProvider services,
        IConfiguration configuration)
    {
        using var scope = services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<AuthDbContext>();

        var roles = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        var users = scope.ServiceProvider
            .GetRequiredService<UserManager<IdentityUser>>();

        await using var transaction =
            await db.Database.BeginTransactionAsync();

        foreach (var role in new[]
        {
            Roles.Reader,
            Roles.Editor,
            Roles.Verifier,
            Roles.Admin
        })
        {
            if (!await roles.RoleExistsAsync(role))
            {
                EnsureSuccess(
                    await roles.CreateAsync(
                        new IdentityRole(role)));
            }
        }

        var email = configuration["BootstrapAdmin:Email"];
        var password = configuration["BootstrapAdmin:Password"];

        if (!string.IsNullOrWhiteSpace(email) ||
            !string.IsNullOrWhiteSpace(password))
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "Both bootstrap admin credentials are required.");
            }

            var admin = await users.FindByEmailAsync(email);

            if (admin is null)
            {
                admin = new IdentityUser
                {
                    UserName = email,
                    Email = email
                };

                EnsureSuccess(
                    await users.CreateAsync(admin, password));

                EnsureSuccess(
                    await users.AddToRoleAsync(
                        admin, Roles.Admin));
            }
            else if (!await users.IsInRoleAsync(
                         admin, Roles.Admin))
            {
                throw new InvalidOperationException(
                    "The bootstrap email belongs to an existing non-admin account.");
            }
        }

        await transaction.CommitAsync();
    }

    private static void EnsureSuccess(
        IdentityResult result)
    {
        if (!result.Succeeded)
        {
            var codes = string.Join(
                ", ",
                result.Errors.Select(x => x.Code));

            throw new InvalidOperationException(
                $"Identity initialization failed: {codes}");
        }
    }
}
