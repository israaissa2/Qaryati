using Qaryati.Application.Common;
using Qaryati.Application.DTOs;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Interfaces;
using Qaryati.Domain.Entities;
using Qaryati.Domain.Enums;

namespace Qaryati.Application.Services;

public abstract class VillageRecordService<TEntity, TDto, TCreate, TUpdate>
    : IVillageRecordService<TDto, TCreate, TUpdate>
    where TEntity : VillageRecord, new()
{
    protected readonly IVillageRecordRepository<TEntity> Repository;

    private readonly IVillageRepository _villages;
    private readonly IRepository<Source> _sources;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly AuditWriter _audit;

    protected VillageRecordService(
        IVillageRecordRepository<TEntity> repository,
        IVillageRepository villages,
        IRepository<Source> sources,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        AuditWriter audit)
    {
        Repository = repository;
        _villages = villages;
        _sources = sources;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _audit = audit;
    }

    protected abstract TDto Map(TEntity entity);

    protected abstract void Apply(TEntity entity, TCreate request);

    protected abstract TCreate ToCreateRequest(TUpdate request);

    protected abstract Guid GetVersion(TUpdate request);

    protected virtual Task ValidateRecordAsync(
        TEntity entity,
        Guid? excludedRecordId,
        CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    public async Task<IReadOnlyList<TDto>> GetAllAsync(
        Guid villageId,
        CancellationToken cancellationToken = default)
    {
        await EnsureVillageExistsAsync(
            villageId, cancellationToken);

        var includeUnverified = CanViewUnverified();

        var records = await Repository.GetByVillageIdAsync(
            villageId,
            includeUnverified,
            cancellationToken);

        return records
            .Where(x => includeUnverified ||
                        x.Status == ReviewStatus.Verified)
            .Select(Map)
            .ToList();
    }

    public async Task<TDto> GetByIdAsync(
        Guid villageId,
        Guid recordId,
        CancellationToken cancellationToken = default)
    {
        var entity = await FindAsync(
            villageId, recordId, cancellationToken);

        if (entity.Status != ReviewStatus.Verified &&
            !CanViewUnverified())
        {
            throw new AppException(
                ErrorType.NotFound,
                "Record not found.");
        }

        return Map(entity);
    }

    public async Task<TDto> CreateAsync(
        Guid villageId,
        TCreate request,
        CancellationToken cancellationToken = default)
    {
        var actor = ServiceRules.RequireRole(
            _currentUser, Roles.Editor, Roles.Admin);

        await EnsureVillageExistsAsync(
            villageId, cancellationToken);

        var entity = new TEntity
        {
            VillageId = villageId
        };

        Apply(entity, request);

        await ValidateSourceAsync(
            entity.SourceId, cancellationToken);

        await ValidateRecordAsync(
            entity, null, cancellationToken);

        entity.ResetReview();

        Repository.Add(entity);

        _audit.Record(
            actor,
            typeof(TEntity).Name,
            entity.Id,
            "Create",
            null,
            Snapshot(entity));

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Map(entity);
    }

    public async Task<TDto> UpdateAsync(
        Guid villageId,
        Guid recordId,
        TUpdate request,
        CancellationToken cancellationToken = default)
    {
        var actor = ServiceRules.RequireRole(
            _currentUser, Roles.Editor, Roles.Admin);

        var entity = await FindAsync(
            villageId, recordId, cancellationToken);

        ServiceRules.CheckVersion(
            entity.Version, GetVersion(request));

        var data = ToCreateRequest(request);

        // Validate a candidate before modifying the tracked entity.
        var candidate = new TEntity
        {
            Id = entity.Id,
            VillageId = entity.VillageId,
            Version = entity.Version
        };

        Apply(candidate, data);

        await ValidateSourceAsync(
            candidate.SourceId, cancellationToken);

        await ValidateRecordAsync(
            candidate, recordId, cancellationToken);

        var before = Snapshot(entity);

        Apply(entity, data);

        entity.ResetReview();
        entity.Version = Guid.NewGuid();

        _audit.Record(
            actor,
            typeof(TEntity).Name,
            entity.Id,
            "Update",
            before,
            Snapshot(entity));

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Map(entity);
    }

    public async Task<TDto> ReviewAsync(
        Guid villageId,
        Guid recordId,
        ReviewRecordRequest request,
        CancellationToken cancellationToken = default)
    {
        var actor = ServiceRules.RequireRole(
            _currentUser, Roles.Verifier, Roles.Admin);

        var entity = await FindAsync(
            villageId, recordId, cancellationToken);

        ServiceRules.CheckVersion(
            entity.Version, request.Version);

        var note = ServiceRules.Optional(
            request.Note, "Review note", 2000);

        var before = Snapshot(entity);

        entity.Review(request.Status, actor, note);

        entity.Version = Guid.NewGuid();

        _audit.Record(
            actor,
            typeof(TEntity).Name,
            entity.Id,
            "Review",
            before,
            Snapshot(entity));

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Map(entity);
    }

    public async Task DeleteAsync(
        Guid villageId,
        Guid recordId,
        Guid version,
        CancellationToken cancellationToken = default)
    {
        var actor = ServiceRules.RequireRole(
            _currentUser, Roles.Admin);

        var entity = await FindAsync(
            villageId, recordId, cancellationToken);

        ServiceRules.CheckVersion(
            entity.Version, version);

        var before = Snapshot(entity);

        Repository.Remove(entity);

        _audit.Record(
            actor,
            typeof(TEntity).Name,
            entity.Id,
            "Delete",
            before,
            null);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<TEntity> FindAsync(
        Guid villageId,
        Guid recordId,
        CancellationToken cancellationToken)
    {
        return await Repository.GetByVillageAndIdAsync(
            villageId, recordId, cancellationToken)
            ?? throw new AppException(
                ErrorType.NotFound,
                "Village record not found.");
    }

    private async Task EnsureVillageExistsAsync(
        Guid villageId,
        CancellationToken cancellationToken)
    {
        if (!await _villages.ExistsAsync(
                villageId, cancellationToken))
        {
            throw new AppException(
                ErrorType.NotFound,
                "Village not found.");
        }
    }

    private async Task ValidateSourceAsync(
        Guid? sourceId,
        CancellationToken cancellationToken)
    {
        if (sourceId.HasValue &&
            (sourceId.Value == Guid.Empty ||
             !await _sources.ExistsAsync(
                 sourceId.Value, cancellationToken)))
        {
            throw new AppException(
                ErrorType.Validation,
                "Source does not exist.");
        }
    }

    private bool CanViewUnverified()
    {
        return _currentUser.IsAuthenticated &&
            (_currentUser.IsInRole(Roles.Editor) ||
             _currentUser.IsInRole(Roles.Verifier) ||
             _currentUser.IsInRole(Roles.Admin));
    }

    private object Snapshot(TEntity entity)
    {
        return new
        {
            Record = Map(entity),
            entity.ReviewedBy,
            entity.ReviewedAt,
            entity.ReviewNote
        };
    }
}
