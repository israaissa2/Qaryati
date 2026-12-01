using Qaryati.Application.Common;
using Qaryati.Application.DTOs;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Interfaces;
using Qaryati.Application.Validators;
using Qaryati.Domain.Entities;

namespace Qaryati.Application.Services;

public sealed class SourceService : ISourceService
{
    private readonly IRepository<Source> _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly AuditWriter _audit;

    public SourceService(
        IRepository<Source> repository,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        AuditWriter audit)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _audit = audit;
    }

    public async Task<IReadOnlyList<SourceDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var sources = await _repository.GetAllAsync(
            cancellationToken);

        return sources
            .OrderBy(x => x.Title)
            .Select(Map)
            .ToList();
    }

    public async Task<SourceDto> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Map(await FindAsync(id, cancellationToken));
    }

    public async Task<SourceDto> CreateAsync(
        CreateSourceRequest request,
        CancellationToken cancellationToken = default)
    {
        var actor = ServiceRules.RequireRole(
            _currentUser, Roles.Editor, Roles.Admin);

        var data = SourceValidator.Validate(request);

        var source = new Source();

        Apply(source, data);

        _repository.Add(source);

        _audit.Record(
            actor,
            nameof(Source),
            source.Id,
            "Create",
            null,
            Map(source));

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Map(source);
    }

    public async Task<SourceDto> UpdateAsync(
        Guid id,
        UpdateSourceRequest request,
        CancellationToken cancellationToken = default)
    {
        var actor = ServiceRules.RequireRole(
            _currentUser, Roles.Editor, Roles.Admin);

        var source = await FindAsync(id, cancellationToken);

        ServiceRules.CheckVersion(
            source.Version, request.Version);

        var data = SourceValidator.Validate(
            new CreateSourceRequest(
                request.Title,
                request.Publisher,
                request.Url,
                request.ReferenceDetails,
                request.PublishedDate));

        var before = Map(source);

        Apply(source, data);

        source.Version = Guid.NewGuid();

        _audit.Record(
            actor,
            nameof(Source),
            source.Id,
            "Update",
            before,
            Map(source));

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Map(source);
    }

    public async Task DeleteAsync(
        Guid id,
        Guid version,
        CancellationToken cancellationToken = default)
    {
        var actor = ServiceRules.RequireRole(
            _currentUser, Roles.Admin);

        var source = await FindAsync(id, cancellationToken);

        ServiceRules.CheckVersion(source.Version, version);

        var before = Map(source);

        _repository.Remove(source);

        _audit.Record(
            actor,
            nameof(Source),
            source.Id,
            "Delete",
            before,
            null);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Source> FindAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await _repository.GetByIdAsync(
            id, cancellationToken)
            ?? throw new AppException(
                ErrorType.NotFound,
                "Source not found.");
    }

    private static void Apply(
        Source source,
        CreateSourceRequest request)
    {
        source.Title = request.Title;
        source.Publisher = request.Publisher;
        source.Url = request.Url;
        source.ReferenceDetails = request.ReferenceDetails;
        source.PublishedDate = request.PublishedDate;
    }

    private static SourceDto Map(Source source)
    {
        return new SourceDto(
            source.Id,
            source.Title,
            source.Publisher,
            source.Url,
            source.ReferenceDetails,
            source.PublishedDate,
            source.Version);
    }
}
