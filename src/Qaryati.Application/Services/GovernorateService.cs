using Qaryati.Application.Common;
using Qaryati.Application.DTOs;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Interfaces;
using Qaryati.Domain.Entities;

namespace Qaryati.Application.Services;

public sealed class GovernorateService : IGovernorateService
{
    private readonly IRepository<Governorate> _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly AuditWriter _audit;

    public GovernorateService(
        IRepository<Governorate> repository,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        AuditWriter audit)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _audit = audit;
    }

    public async Task<IReadOnlyList<GovernorateDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var governorates = await _repository.GetAllAsync(
            cancellationToken);

        return governorates
            .OrderBy(x => x.NameAr)
            .Select(Map)
            .ToList();
    }

    public async Task<GovernorateDto> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Map(await FindAsync(id, cancellationToken));
    }

    public async Task<GovernorateDto> CreateAsync(
        CreateGovernorateRequest request,
        CancellationToken cancellationToken = default)
    {
        var actor = ServiceRules.RequireRole(
            _currentUser, Roles.Admin);

        var nameAr = ServiceRules.Required(
            request.NameAr, "Arabic name", 200);

        var nameEn = ServiceRules.Required(
            request.NameEn, "English name", 200);

        await EnsureUniqueAsync(
            nameAr, nameEn, null, cancellationToken);

        var governorate = new Governorate
        {
            NameAr = nameAr,
            NameEn = nameEn
        };

        _repository.Add(governorate);

        _audit.Record(
            actor,
            nameof(Governorate),
            governorate.Id,
            "Create",
            null,
            Map(governorate));

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Map(governorate);
    }

    public async Task<GovernorateDto> UpdateAsync(
        Guid id,
        UpdateGovernorateRequest request,
        CancellationToken cancellationToken = default)
    {
        var actor = ServiceRules.RequireRole(
            _currentUser, Roles.Admin);

        var governorate = await FindAsync(
            id, cancellationToken);

        ServiceRules.CheckVersion(
            governorate.Version, request.Version);

        var nameAr = ServiceRules.Required(
            request.NameAr, "Arabic name", 200);

        var nameEn = ServiceRules.Required(
            request.NameEn, "English name", 200);

        await EnsureUniqueAsync(
            nameAr, nameEn, id, cancellationToken);

        var before = Map(governorate);

        governorate.NameAr = nameAr;
        governorate.NameEn = nameEn;
        governorate.Version = Guid.NewGuid();

        _audit.Record(
            actor,
            nameof(Governorate),
            governorate.Id,
            "Update",
            before,
            Map(governorate));

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Map(governorate);
    }

    public async Task DeleteAsync(
        Guid id,
        Guid version,
        CancellationToken cancellationToken = default)
    {
        var actor = ServiceRules.RequireRole(
            _currentUser, Roles.Admin);

        var governorate = await FindAsync(
            id, cancellationToken);

        ServiceRules.CheckVersion(
            governorate.Version, version);

        var before = Map(governorate);

        _repository.Remove(governorate);

        _audit.Record(
            actor,
            nameof(Governorate),
            governorate.Id,
            "Delete",
            before,
            null);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Governorate> FindAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await _repository.GetByIdAsync(
            id, cancellationToken)
            ?? throw new AppException(
                ErrorType.NotFound,
                "Governorate not found.");
    }

    private async Task EnsureUniqueAsync(
        string nameAr,
        string nameEn,
        Guid? excludedId,
        CancellationToken cancellationToken)
    {
        var governorates = await _repository.GetAllAsync(
            cancellationToken);

        var exists = governorates.Any(x =>
            x.Id != excludedId &&
            (string.Equals(
                x.NameAr, nameAr,
                StringComparison.OrdinalIgnoreCase)
            || string.Equals(
                x.NameEn, nameEn,
                StringComparison.OrdinalIgnoreCase)));

        if (exists)
        {
            throw new AppException(
                ErrorType.Conflict,
                "A governorate with this name already exists.");
        }
    }

    private static GovernorateDto Map(
        Governorate governorate)
    {
        return new GovernorateDto(
            governorate.Id,
            governorate.NameAr,
            governorate.NameEn,
            governorate.Version);
    }
}
