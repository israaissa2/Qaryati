using Microsoft.OpenApi.Models;

namespace Qaryati.API.Documentation;

public static class SwaggerRegistration
{
    public static IServiceCollection AddQaryatiSwagger(
        this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc(
                "v1",
                new OpenApiInfo
                {
                    Title = "Qaryati API",
                    Version = "v1",
                    Description =
                        "Palestinian villages knowledge platform. " +
                        "Supports village identity, population history, " +
                        "heritage, geography and data verification."
                });

            options.AddSecurityDefinition(
                "Bearer",
                new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description =
                        "Obtain a JWT from POST /api/v1/auth/login."
                });

            options.OperationFilter<
                AuthorizationOperationFilter>();

            options.OperationFilter<EndpointDocumentationFilter>();
        });

        return services;
    }
}

