using Qaryati.Application.Common;
using Qaryati.Application.DTOs;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Interfaces;
using Qaryati.Application.Validators;
using Qaryati.Domain.Entities;

namespace Qaryati.Application.Services;

public sealed class VillageService : IVillageService
{
    private readonly IVillageRepository _villages;
    private readonly IRepository<Governorate> _governorates;
    private readonly IRepository<Source> _sources;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly AuditWriter _audit;

    public VillageService(
        IVillageRepository villages,
        IRepository<Governorate> governorates,
        IRepository<Source> sources,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        AuditWriter audit)
    {
        _villages = villages;
        _governorates = governorates;
        _sources = sources;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _audit = audit;
    }

    public async Task<PagedResult<VillageDto>> SearchAsync(
        VillageQuery query,
        CancellationToken cancellationToken = default)
    {
        query = VillageValidator.ValidateQuery(query);

        var result = await _villages.SearchAsync(
            query, cancellationToken);

        return new PagedResult<VillageDto>(
            result.Items.Select(Map).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);
    }

    public async Task<VillageDto> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Map(await FindAsync(id, cancellationToken));
    }

    public async Task<VillageDto> CreateAsync(
        CreateVillageRequest request,
        CancellationToken cancellationToken = default)
    {
        var actor = ServiceRules.RequireRole(
            _currentUser, Roles.Editor, Roles.Admin);

        VillageValidator.Validate(request);

        await ValidateReferencesAsync(
            request.GovernorateId,
            request.NameOriginSourceId,
            cancellationToken);

        var village = new Village();

        Apply(village, request);

        _villages.Add(village);

        _audit.Record(
            actor,
            nameof(Village),
            village.Id,
            "Create",
            null,
            Map(village));

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Map(village);
    }

    public async Task<VillageDto> UpdateAsync(
        Guid id,
        UpdateVillageRequest request,
        CancellationToken cancellationToken = default)
    {
        var actor = ServiceRules.RequireRole(
            _currentUser, Roles.Editor, Roles.Admin);

        var village = await FindAsync(id, cancellationToken);

        ServiceRules.CheckVersion(
            village.Version, request.Version);

        var data = new CreateVillageRequest(
            request.NameAr,
            request.NameEn,
            request.NameOrigin,
            request.NameOriginSourceId,
            request.GovernorateId,
            request.Municipality,
            request.Latitude,
            request.Longitude,
            request.LocationDescription,
            request.ElevationMeters,
            request.LandAreaKm2);

        VillageValidator.Validate(data);

        await ValidateReferencesAsync(
            data.GovernorateId,
            data.NameOriginSourceId,
            cancellationToken);

        var before = Map(village);

        Apply(village, data);

        village.Version = Guid.NewGuid();

        _audit.Record(
            actor,
            nameof(Village),
            village.Id,
            "Update",
            before,
            Map(village));

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Map(village);
    }

    public async Task DeleteAsync(
        Guid id,
        Guid version,
        CancellationToken cancellationToken = default)
    {
        var actor = ServiceRules.RequireRole(
            _currentUser, Roles.Admin);

        var village = await FindAsync(id, cancellationToken);

        ServiceRules.CheckVersion(village.Version, version);

        var before = Map(village);

        _villages.Remove(village);

        _audit.Record(
            actor,
            nameof(Village),
            village.Id,
            "Delete",
            before,
            null);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Village> FindAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await _villages.GetByIdAsync(id, cancellationToken)
            ?? throw new AppException(
                ErrorType.NotFound,
                "Village not found.");
    }

    private async Task ValidateReferencesAsync(
        Guid governorateId,
        Guid? sourceId,
        CancellationToken cancellationToken)
    {
        if (!await _governorates.ExistsAsync(
                governorateId, cancellationToken))
        {
            throw new AppException(
                ErrorType.Validation,
                "Governorate does not exist.");
        }

        if (sourceId.HasValue &&
            !await _sources.ExistsAsync(
                sourceId.Value, cancellationToken))
        {
            throw new AppException(
                ErrorType.Validation,
                "Source does not exist.");
        }
    }

    private static void Apply(
        Village village,
        CreateVillageRequest request)
    {
        village.NameAr = request.NameAr.Trim();

        village.NameEn = ServiceRules.Optional(
            request.NameEn, "English name", 200);

        village.NameOrigin = ServiceRules.Optional(
            request.NameOrigin, "Name origin", 4000);

        village.NameOriginSourceId = request.NameOriginSourceId;
        village.GovernorateId = request.GovernorateId;

        village.Municipality = ServiceRules.Optional(
            request.Municipality, "Municipality", 200);

        village.Latitude = request.Latitude;
        village.Longitude = request.Longitude;
        village.LocationDescription = request.LocationDescription.Trim();
        village.ElevationMeters = request.ElevationMeters;
        village.LandAreaKm2 = request.LandAreaKm2;
    }

    private static VillageDto Map(Village village)
    {
        return new VillageDto(
            village.Id,
            village.NameAr,
            village.NameEn,
            village.NameOrigin,
            village.NameOriginSourceId,
            village.GovernorateId,
            village.Municipality,
            village.Latitude,
            village.Longitude,
            village.LocationDescription,
            village.ElevationMeters,
            village.LandAreaKm2,
            village.CreatedAt,
            village.Version);
    }
}
