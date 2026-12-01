using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.OpenApi.Models;
using Qaryati.API.Security;
using Qaryati.Application.Common;
using Qaryati.Application.DTOs;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Qaryati.API.Documentation;

public sealed record RegisterResponse(
    string UserId,
    string Role);

public sealed record CurrentUserResponse(
    string UserId,
    string? Email,
    IReadOnlyList<string> Roles);

public sealed class EndpointDocumentationFilter
    : IOperationFilter
{
    public void Apply(
        OpenApiOperation operation,
        OperationFilterContext context)
    {
        if (context.ApiDescription.ActionDescriptor
            is not ControllerActionDescriptor action)
        {
            return;
        }

        var controller = action.ControllerName;
        var method = action.MethodInfo.Name;

        var nested = controller is
            "Population" or "Knowledge" or
            "NearbyPlaces" or "VillageNames";

        var resource = controller switch
        {
            "Villages" => "village",
            "Governorates" => "governorate",
            "Sources" => "source",
            "Population" => "population record",
            "Knowledge" => "knowledge entry",
            "NearbyPlaces" => "nearby place",
            "VillageNames" => "village name",
            _ => controller
        };

        Type? dto = controller switch
        {
            "Villages" => typeof(VillageDto),
            "Governorates" => typeof(GovernorateDto),
            "Sources" => typeof(SourceDto),
            "Population" => typeof(PopulationRecordDto),
            "Knowledge" => typeof(KnowledgeEntryDto),
            "NearbyPlaces" => typeof(NearbyPlaceDto),
            "VillageNames" => typeof(VillageNameDto),
            _ => null
        };

        void Response(
            int status,
            string description,
            Type? schemaType = null,
            string mediaType = "application/json")
        {
            var response = new OpenApiResponse
            {
                Description = description
            };

            if (schemaType is not null)
            {
                response.Content[mediaType] =
                    new OpenApiMediaType
                    {
                        Schema = context.SchemaGenerator
                            .GenerateSchema(
                                schemaType,
                                context.SchemaRepository)
                    };
            }

            operation.Responses[status.ToString()] = response;
        }

        void Error(int status, string description)
        {
            Response(
                status,
                description,
                typeof(ProblemDetails),
                "application/problem+json");
        }

        void ValidationError()
        {
            operation.Responses["400"] = new OpenApiResponse
            {
                Description =
                    "Invalid request or business rule violation.",

                Content =
                {
                    ["application/problem+json"] =
                        new OpenApiMediaType
                        {
                            Schema = new OpenApiSchema
                            {
                                AnyOf = new List<OpenApiSchema>
                                {
                                    context.SchemaGenerator
                                        .GenerateSchema(
                                            typeof(ProblemDetails),
                                            context.SchemaRepository),

                                    context.SchemaGenerator
                                        .GenerateSchema(
                                            typeof(ValidationProblemDetails),
                                            context.SchemaRepository)
                                }
                            }
                        }
                }
            };
        }

        void Protected(string policy)
        {
            Error(401,
                "Missing, expired or invalid access token.");

            if (policy != "Authenticated")
            {
                Error(403,
                    $"Insufficient permissions. Requires {policy}.");
            }
        }

        operation.Responses.Clear();

        if (controller == "Auth")
        {
            switch (method)
            {
                case "Register":
                    operation.Summary = "Register a reader account";
                    operation.Description =
                        "Creates a user with the Reader role. " +
                        "Privileged roles cannot be assigned during registration.";

                    Response(201,
                        "Reader account created.",
                        typeof(RegisterResponse));

                    ValidationError();

                    Error(429, "Authentication rate limit exceeded.");
                    break;

                case "Login":
                    operation.Summary = "Authenticate user";
                    operation.Description =
                        "Validates credentials and returns a signed JWT, " +
                        "expiration time and assigned roles.";

                    Response(200,
                        "Authentication succeeded.",
                        typeof(TokenResponse));

                    ValidationError();

                    Error(401,
                        "Invalid credentials or unavailable account.");

                    Error(429, "Authentication rate limit exceeded.");
                    break;

                case "Me":
                    operation.Summary = "Get current user";
                    operation.Description =
                        "Returns the authenticated user's ID, email and roles.";

                    Response(200,
                        "Current user information.",
                        typeof(CurrentUserResponse));

                    Protected("Authenticated");
                    break;

                case "AssignRole":
                    operation.Summary = "Assign user role";
                    operation.Description =
                        "Replaces a user's role with Reader, Editor or Verifier. " +
                        "Only administrators can perform this operation. " +
                        "Previous tokens are invalidated after role changes.";

                    Response(204, "Role assignment completed.");

                    ValidationError();
                    Protected("Admin");
                    Error(404, "User not found.");
                    break;
            }
        }
        else if (controller == "Audit")
        {
            operation.Summary = "Retrieve entity audit history";
            operation.Description =
                "Returns recorded changes, actor identifiers, timestamps " +
                "and before/after snapshots. Administrator access required.";

            Response(200,
                "Audit history.",
                typeof(IReadOnlyList<AuditEntryDto>));

            ValidationError();
            Protected("Admin");
        }
        else if (controller == "Geocoding")
        {
            operation.Summary = "Search external geographic locations";
            operation.Description =
                "Returns geographic suggestions from Open-Meteo or Redis. " +
                "Results are not automatically persisted as verified facts.";

            Response(200,
                "Matching geographic locations.",
                typeof(IReadOnlyList<GeocodingResultDto>));

            ValidationError();
            Protected("Editor or Admin");

            Error(503,
                "External geocoding provider unavailable.");
        }
        else if (dto is not null)
        {
            switch (method)
            {
                case "Search":
                    operation.Summary = "Search villages";
                    operation.Description =
                        "Searches villages using name, governorate, sorting " +
                        "and pagination parameters.";

                    Response(200,
                        "Paginated village search results.",
                        typeof(PagedResult<VillageDto>));

                    ValidationError();
                    break;

                case "GetAll":
                    operation.Summary = $"List {resource} resources";

                    operation.Description = nested
                        ? "Lists village records. Public users only " +
                          "receive verified records."
                        : $"Returns available {resource} resources.";

                    Response(200,
                        "Resource collection.",
                        typeof(IReadOnlyList<>).MakeGenericType(dto));

                    if (nested)
                    {
                        Error(404, "Village not found.");
                    }

                    break;

                case "GetById":
                    operation.Summary = $"Get {resource} by ID";
                    operation.Description =
                        $"Returns the requested {resource}.";

                    Response(200, "Resource found.", dto);

                    Error(404,
                        "Resource not found or not publicly visible.");
                    break;

                case "Create":
                    operation.Summary = $"Create {resource}";

                    operation.Description = nested
                        ? $"Creates a draft {resource} associated with a village."
                        : $"Creates a new {resource}.";

                    Response(201,
                        "Resource created.",
                        dto);

                    ValidationError();

                    Protected(controller == "Governorates"
                        ? "Admin"
                        : "Editor or Admin");

                    if (nested)
                    {
                        Error(404, "Village not found.");
                    }

                    Error(409,
                        "Duplicate resource or database constraint conflict.");
                    break;

                case "Update":
                    operation.Summary = $"Update {resource}";

                    operation.Description =
                        "Updates the resource using its current version token." +
                        (nested
                            ? " Modification resets verification to Draft."
                            : "");

                    Response(200,
                        "Updated resource.",
                        dto);

                    ValidationError();

                    Protected(controller == "Governorates"
                        ? "Admin"
                        : "Editor or Admin");

                    Error(404, "Resource not found.");
                    Error(409, "Stale version or constraint conflict.");
                    break;

                case "Review":
                    operation.Summary = $"Review {resource}";

                    operation.Description =
                        "Verifies or rejects a record using its current version. " +
                        "Rejection requires a review note.";

                    Response(200,
                        "Reviewed resource.",
                        dto);

                    ValidationError();
                    Protected("Verifier or Admin");

                    Error(404, "Resource not found.");
                    Error(409, "Stale version or concurrency conflict.");
                    break;

                case "Delete":
                    operation.Summary = $"Delete {resource}";

                    operation.Description =
                        "Deletes the resource using its current version token. " +
                        "Administrator access is required.";

                    Response(204, "Resource deleted.");

                    ValidationError();
                    Protected("Admin");

                    Error(404, "Resource not found.");

                    Error(409,
                        "Stale version or referenced resource conflict.");
                    break;
            }
        }

        if (context.ApiDescription.HttpMethod is "POST" or "PUT")
        {
            Error(415, "Unsupported request media type.");
        }

        Error(500, "Unexpected server error.");
    }
}
