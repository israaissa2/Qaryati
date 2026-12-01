using Qaryati.Application.Common;
using Qaryati.Application.DTOs;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Interfaces;
using Qaryati.Domain.Entities;

namespace Qaryati.Application.Services;

public sealed class PopulationService
    : VillageRecordService<
        PopulationRecord,
        PopulationRecordDto,
        CreatePopulationRecordRequest,
        UpdatePopulationRecordRequest>
{
    private readonly IPopulationRepository _populationRepository;

    public PopulationService(
        IPopulationRepository repository,
        IVillageRepository villages,
        IRepository<Source> sources,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        AuditWriter audit)
        : base(
            repository,
            villages,
            sources,
            unitOfWork,
            currentUser,
            audit)
    {
        _populationRepository = repository;
    }

    protected override void Apply(
        PopulationRecord entity,
        CreatePopulationRecordRequest request)
    {
        PopulationRecord.Validate(
            request.Year,
            request.Population,
            request.SourceId,
            DateTime.UtcNow.Year);

        entity.Year = request.Year;
        entity.Population = request.Population;
        entity.SourceId = request.SourceId;

        entity.Notes = ServiceRules.Optional(
            request.Notes,
            "Population notes",
            2000);
    }

    protected override async Task ValidateRecordAsync(
        PopulationRecord entity,
        Guid? excludedRecordId,
        CancellationToken cancellationToken)
    {
        var sourceId = entity.SourceId
            ?? throw new AppException(
                ErrorType.Validation,
                "Population records require a source.");

        var exists = await _populationRepository.RecordExistsAsync(
            entity.VillageId,
            entity.Year,
            sourceId,
            excludedRecordId,
            cancellationToken);

        if (exists)
        {
            throw new AppException(
                ErrorType.Conflict,
                "A population record already exists for this village, year and source.");
        }
    }

    protected override PopulationRecordDto Map(
        PopulationRecord entity)
    {
        return new PopulationRecordDto(
            entity.Id,
            entity.VillageId,
            entity.Year,
            entity.Population,
            entity.SourceId,
            entity.Notes,
            entity.Status,
            entity.Version);
    }

    protected override CreatePopulationRecordRequest ToCreateRequest(
        UpdatePopulationRecordRequest request)
    {
        return new CreatePopulationRecordRequest(
            request.Year,
            request.Population,
            request.SourceId,
            request.Notes);
    }

    protected override Guid GetVersion(
        UpdatePopulationRecordRequest request)
    {
        return request.Version;
    }
}
