using Qaryati.Application.Common;
using Qaryati.Application.DTOs;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Interfaces;
using Qaryati.Application.Services;
using Qaryati.Domain.Common;
using Qaryati.Domain.Entities;
using Qaryati.Domain.Enums;
using Qaryati.Domain.Exceptions;
using Xunit;

namespace Qaryati.UnitTests.Services;

public sealed class VillageRecordServiceTests
{
    private readonly FakeVillageRepository _villages = new();
    private readonly FakeRepository<Source> _sources = new();
    private readonly FakePopulationRepository _population = new();
    private readonly FakeAuditRepository _audit = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _user = new();

    private readonly Village _village = new()
    {
        NameAr = "Test Village"
    };

    private readonly Source _source = new()
    {
        Title = "Test Population Source"
    };

    private readonly PopulationService _populationService;
    private readonly VillageNameService _nameService;
    private readonly KnowledgeEntryService _knowledgeService;
    private readonly NearbyPlaceService _nearbyService;

    public VillageRecordServiceTests()
    {
        _villages.Add(_village);
        _sources.Add(_source);

        var auditWriter = new AuditWriter(_audit);

        _populationService = new PopulationService(
            _population, _villages, _sources,
            _unitOfWork, _user, auditWriter);

        _nameService = new VillageNameService(
            new FakeRecordRepository<VillageName>(),
            _villages, _sources,
            _unitOfWork, _user, auditWriter);

        _knowledgeService = new KnowledgeEntryService(
            new FakeRecordRepository<KnowledgeEntry>(),
            _villages, _sources,
            _unitOfWork, _user, auditWriter);

        _nearbyService = new NearbyPlaceService(
            new FakeRecordRepository<NearbyPlace>(),
            _villages, _sources,
            _unitOfWork, _user, auditWriter);
    }

    private CreatePopulationRecordRequest ValidPopulation()
    {
        return new CreatePopulationRecordRequest(
            2020,
            3500,
            _source.Id,
            null);
    }

    [Fact]
    public async Task CreatePopulation_StartsAsDraft()
    {
        var result = await _populationService.CreateAsync(
            _village.Id, ValidPopulation());

        Assert.Equal(3500L, result.Population);
        Assert.Equal(ReviewStatus.Draft, result.Status);
        Assert.Single(_population.Items);
        Assert.Single(_audit.Entries);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task CreatePopulation_NegativeValue_IsRejected()
    {
        var request = ValidPopulation() with
        {
            Population = -100
        };

        await Assert.ThrowsAsync<DomainRuleException>(
            () => _populationService.CreateAsync(
                _village.Id, request));

        Assert.Empty(_population.Items);
        Assert.Empty(_audit.Entries);
    }

    [Fact]
    public async Task CreatePopulation_DuplicateSourceAndYear_IsRejected()
    {
        await _populationService.CreateAsync(
            _village.Id, ValidPopulation());

        var exception = await Assert.ThrowsAsync<AppException>(
            () => _populationService.CreateAsync(
                _village.Id, ValidPopulation()));

        Assert.Equal(ErrorType.Conflict, exception.ErrorType);
        Assert.Single(_population.Items);
    }

    [Fact]
    public async Task CreatePopulation_DifferentSources_ArePreserved()
    {
        var otherSource = new Source
        {
            Title = "Another source"
        };

        _sources.Add(otherSource);

        await _populationService.CreateAsync(
            _village.Id, ValidPopulation());

        await _populationService.CreateAsync(
            _village.Id,
            new CreatePopulationRecordRequest(
                2020, 3700, otherSource.Id, null));

        Assert.Equal(2, _population.Items.Count);
        Assert.Contains(
            _population.Items, x => x.Population == 3500);

        Assert.Contains(
            _population.Items, x => x.Population == 3700);
    }

    [Fact]
    public async Task Reader_CannotAccessDraftRecords()
    {
        var created = await _populationService.CreateAsync(
            _village.Id, ValidPopulation());

        _user.Role = Roles.Reader;

        var records = await _populationService.GetAllAsync(
            _village.Id);

        Assert.Empty(records);

        var exception = await Assert.ThrowsAsync<AppException>(
            () => _populationService.GetByIdAsync(
                _village.Id, created.Id));

        Assert.Equal(ErrorType.NotFound, exception.ErrorType);
    }

    [Fact]
    public async Task Verifier_CanVerifyRecord()
    {
        var created = await _populationService.CreateAsync(
            _village.Id, ValidPopulation());

        _user.Role = Roles.Verifier;

        var verified = await _populationService.ReviewAsync(
            _village.Id,
            created.Id,
            new ReviewRecordRequest(
                ReviewStatus.Verified,
                "Source checked",
                created.Version));

        Assert.Equal(ReviewStatus.Verified, verified.Status);
        Assert.NotEqual(created.Version, verified.Version);
        Assert.Equal("Review", _audit.Entries.Last().Action);

        _user.Role = Roles.Reader;

        Assert.Single(await _populationService.GetAllAsync(
            _village.Id));
    }

    [Fact]
    public async Task Editor_CannotVerifyRecord()
    {
        var created = await _populationService.CreateAsync(
            _village.Id, ValidPopulation());

        var exception = await Assert.ThrowsAsync<AppException>(
            () => _populationService.ReviewAsync(
                _village.Id,
                created.Id,
                new ReviewRecordRequest(
                    ReviewStatus.Verified,
                    null,
                    created.Version)));

        Assert.Equal(ErrorType.Forbidden, exception.ErrorType);
    }

    [Fact]
    public async Task UpdateVerifiedRecord_ReturnsItToDraft()
    {
        var created = await _populationService.CreateAsync(
            _village.Id, ValidPopulation());

        _user.Role = Roles.Verifier;

        var verified = await _populationService.ReviewAsync(
            _village.Id,
            created.Id,
            new ReviewRecordRequest(
                ReviewStatus.Verified,
                null,
                created.Version));

        _user.Role = Roles.Editor;

        var updated = await _populationService.UpdateAsync(
            _village.Id,
            created.Id,
            new UpdatePopulationRecordRequest(
                2020,
                3600,
                _source.Id,
                "Corrected value",
                verified.Version));

        Assert.Equal(ReviewStatus.Draft, updated.Status);
        Assert.Equal(3600L, updated.Population);

        var entity = Assert.Single(_population.Items);

        Assert.Null(entity.ReviewedBy);
        Assert.Null(entity.ReviewedAt);

        var audit = _audit.Entries.Last();

        Assert.Equal("Update", audit.Action);
        Assert.NotNull(audit.BeforeJson);
        Assert.NotNull(audit.AfterJson);
    }

    [Fact]
    public async Task HistoricalEntry_WithoutSource_IsRejected()
    {
        var request = new CreateKnowledgeEntryRequest(
            KnowledgeKind.HistoricalEvent,
            "Historical event",
            "Event description",
            null,
            1900,
            null,
            null,
            null);

        await Assert.ThrowsAsync<DomainRuleException>(
            () => _knowledgeService.CreateAsync(
                _village.Id, request));
    }

    [Fact]
    public async Task CreateHistoricalName_ValidRequest_Succeeds()
    {
        var result = await _nameService.CreateAsync(
            _village.Id,
            new CreateVillageNameRequest(
                "Former Name",
                NameKind.Historical,
                "ar",
                _source.Id));

        Assert.Equal(NameKind.Historical, result.Kind);
        Assert.Equal(ReviewStatus.Draft, result.Status);
        Assert.Equal(_source.Id, result.SourceId);
    }

    [Fact]
    public async Task NearbyPlace_CannotReferenceSameVillage()
    {
        var request = new CreateNearbyPlaceRequest(
            NearbyKind.Village,
            _village.Id,
            null,
            "Nearby",
            2m,
            null);

        await Assert.ThrowsAsync<DomainRuleException>(
            () => _nearbyService.CreateAsync(
                _village.Id, request));
    }

    [Fact]
    public async Task NearbyPlace_MissingRelatedVillage_IsRejected()
    {
        var request = new CreateNearbyPlaceRequest(
            NearbyKind.Village,
            Guid.NewGuid(),
            null,
            "Nearby",
            2m,
            null);

        var exception = await Assert.ThrowsAsync<AppException>(
            () => _nearbyService.CreateAsync(
                _village.Id, request));

        Assert.Equal(ErrorType.Validation, exception.ErrorType);
    }

    [Fact]
    public async Task Record_CannotBeAccessedThroughAnotherVillage()
    {
        var created = await _populationService.CreateAsync(
            _village.Id, ValidPopulation());

        var otherVillage = new Village
        {
            NameAr = "Other village"
        };

        _villages.Add(otherVillage);

        var exception = await Assert.ThrowsAsync<AppException>(
            () => _populationService.GetByIdAsync(
                otherVillage.Id, created.Id));

        Assert.Equal(ErrorType.NotFound, exception.ErrorType);
    }

    private class FakeRepository<T> : IRepository<T>
        where T : Entity
    {
        public List<T> Items { get; } = new();

        public Task<T?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
            => Task.FromResult(
                Items.FirstOrDefault(x => x.Id == id));

        public Task<IReadOnlyList<T>> GetAllAsync(
            CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<T>>(Items);

        public Task<bool> ExistsAsync(
            Guid id,
            CancellationToken cancellationToken = default)
            => Task.FromResult(Items.Any(x => x.Id == id));

        public void Add(T entity) => Items.Add(entity);

        public void Remove(T entity) => Items.Remove(entity);
    }

    private sealed class FakeVillageRepository
        : FakeRepository<Village>, IVillageRepository
    {
        public Task<PagedResult<Village>> SearchAsync(
            VillageQuery query,
            CancellationToken cancellationToken = default)
        {
            var result = new PagedResult<Village>(
                Items.Skip((query.Page - 1) * query.PageSize)
                     .Take(query.PageSize)
                     .ToList(),
                query.Page,
                query.PageSize,
                Items.Count);

            return Task.FromResult(result);
        }
    }

    private class FakeRecordRepository<T>
        : FakeRepository<T>, IVillageRecordRepository<T>
        where T : VillageRecord
    {
        public Task<IReadOnlyList<T>> GetByVillageIdAsync(
            Guid villageId,
            bool includeUnverified,
            CancellationToken cancellationToken = default)
        {
            IReadOnlyList<T> records = Items.Where(x =>
                x.VillageId == villageId &&
                (includeUnverified ||
                 x.Status == ReviewStatus.Verified)).ToList();

            return Task.FromResult(records);
        }

        public Task<T?> GetByVillageAndIdAsync(
            Guid villageId,
            Guid recordId,
            CancellationToken cancellationToken = default)
            => Task.FromResult(Items.FirstOrDefault(x =>
                x.VillageId == villageId &&
                x.Id == recordId));
    }

    private sealed class FakePopulationRepository
        : FakeRecordRepository<PopulationRecord>,
          IPopulationRepository
    {
        public Task<bool> RecordExistsAsync(
            Guid villageId,
            int year,
            Guid sourceId,
            Guid? excludedRecordId = null,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(Items.Any(x =>
                x.VillageId == villageId &&
                x.Year == year &&
                x.SourceId == sourceId &&
                x.Id != excludedRecordId));
        }
    }

    private sealed class FakeAuditRepository : IAuditRepository
    {
        public List<AuditEntry> Entries { get; } = new();

        public void Add(AuditEntry entry)
            => Entries.Add(entry);

        public Task<IReadOnlyList<AuditEntry>> GetHistoryAsync(
            string entityType,
            Guid entityId,
            CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<AuditEntry>>(
                Entries.Where(x =>
                    x.EntityType == entityType &&
                    x.EntityId == entityId).ToList());
    }

    private sealed class FakeUnitOfWork : IUnitOfWork
    {
        public int SaveCount { get; private set; }

        public Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            SaveCount++;
            return Task.FromResult(1);
        }
    }

    private sealed class FakeCurrentUser : ICurrentUser
    {
        public string? UserId { get; set; } = "test-user";

        public bool IsAuthenticated { get; set; } = true;

        public string Role { get; set; } = Roles.Editor;

        public bool IsInRole(string role) => Role == role;
    }
}
