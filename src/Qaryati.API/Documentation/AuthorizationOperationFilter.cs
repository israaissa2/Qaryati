using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Qaryati.API.Documentation;

public sealed class AuthorizationOperationFilter : IOperationFilter
{
    public void Apply(
        OpenApiOperation operation,
        OperationFilterContext context)
    {
        var methodAttributes =
            context.MethodInfo.GetCustomAttributes(true);

        var controllerAttributes =
            context.MethodInfo.DeclaringType?
                .GetCustomAttributes(true)
            ?? Array.Empty<object>();

        if (methodAttributes.OfType<IAllowAnonymous>().Any() ||
            controllerAttributes.OfType<IAllowAnonymous>().Any())
        {
            return;
        }

        var requiresAuthorization =
            methodAttributes.OfType<IAuthorizeData>().Any() ||
            controllerAttributes.OfType<IAuthorizeData>().Any();

        if (!requiresAuthorization)
        {
            return;
        }

        operation.Security ??=
            new List<OpenApiSecurityRequirement>();

        operation.Security.Add(
            new OpenApiSecurityRequirement
            {
                [
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    }
                ] = Array.Empty<string>()
            });

        operation.Responses.TryAdd(
            "401",
            new OpenApiResponse
            {
                Description = "Authentication required"
            });

        operation.Responses.TryAdd(
            "403",
            new OpenApiResponse
            {
                Description = "Insufficient permissions"
            });
    }
}
