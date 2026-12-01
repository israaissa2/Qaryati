using Qaryati.Application.Common;
using Qaryati.Application.DTOs;
using Qaryati.Application.Exceptions;

namespace Qaryati.Application.Validators;

public static class VillageValidator
{
    public static void Validate(CreateVillageRequest request)
    {
        ServiceRules.Required(request.NameAr, "Arabic name", 200);
        ServiceRules.Optional(request.NameEn, "English name", 200);
        ServiceRules.Optional(request.Municipality, "Municipality", 200);
        ServiceRules.Optional(request.NameOrigin, "Name origin", 4000);

        ServiceRules.Required(
            request.LocationDescription,
            "Location description",
            4000);

        if (request.GovernorateId == Guid.Empty)
        {
            throw new AppException(
                ErrorType.Validation,
                "Governorate is required.");
        }

        if (request.NameOriginSourceId == Guid.Empty)
        {
            throw new AppException(
                ErrorType.Validation,
                "Invalid source identifier.");
        }

        if (request.Latitude is < -90 or > 90 ||
            request.Longitude is < -180 or > 180)
        {
            throw new AppException(
                ErrorType.Validation,
                "Invalid geographic coordinates.");
        }

        if (request.LandAreaKm2 < 0)
        {
            throw new AppException(
                ErrorType.Validation,
                "Land area cannot be negative.");
        }
    }

    public static VillageQuery ValidateQuery(VillageQuery query)
    {
        if (query.Page < 1 || query.PageSize is < 1 or > 100)
        {
            throw new AppException(
                ErrorType.Validation,
                "Invalid pagination parameters.");
        }

        if (((long)query.Page - 1) * query.PageSize > int.MaxValue)
        {
            throw new AppException(
                ErrorType.Validation,
                "Page offset is too large.");
        }

        var sortBy = query.SortBy?.Trim().ToLowerInvariant() ?? "name";

        if (sortBy is not ("name" or "nameen" or "createdat"))
        {
            throw new AppException(
                ErrorType.Validation,
                "Unsupported sorting field.");
        }

        return new VillageQuery
        {
            Search = ServiceRules.Optional(query.Search, "Search", 200),
            GovernorateId = query.GovernorateId,
            SortBy = sortBy,
            Descending = query.Descending,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }
}
