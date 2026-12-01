using Qaryati.Application.Common;
using Qaryati.Application.DTOs;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Interfaces;
using Qaryati.Domain.Entities;

namespace Qaryati.Application.Services;

public sealed class VillageNameService
    : VillageRecordService<
        VillageName,
        VillageNameDto,
        CreateVillageNameRequest,
        UpdateVillageNameRequest>
{
    public VillageNameService(
        IVillageRecordRepository<VillageName> repository,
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
    }

    protected override void Apply(
        VillageName entity,
        CreateVillageNameRequest request)
    {
        if (!Enum.IsDefined(request.Kind))
        {
            throw new AppException(
                ErrorType.Validation,
                "Invalid village name type.");
        }

        entity.Name = ServiceRules.Required(
            request.Name, "Village name", 200);

        entity.Kind = request.Kind;

        entity.Language = ServiceRules.Optional(
            request.Language, "Language", 50);

        entity.SourceId = request.SourceId;
    }

    protected override VillageNameDto Map(
        VillageName entity)
    {
        return new VillageNameDto(
            entity.Id,
            entity.VillageId,
            entity.Name,
            entity.Kind,
            entity.Language,
            entity.SourceId,
            entity.Status,
            entity.Version);
    }

    protected override CreateVillageNameRequest ToCreateRequest(
        UpdateVillageNameRequest request)
    {
        return new CreateVillageNameRequest(
            request.Name,
            request.Kind,
            request.Language,
            request.SourceId);
    }

    protected override Guid GetVersion(
        UpdateVillageNameRequest request)
    {
        return request.Version;
    }
}
