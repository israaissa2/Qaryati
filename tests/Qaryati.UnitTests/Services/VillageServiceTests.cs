using Qaryati.Application.Common;
using Qaryati.Application.DTOs;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Interfaces;
using Qaryati.Application.Services;
using Qaryati.Domain.Common;
using Qaryati.Domain.Entities;
using Xunit;

namespace Qaryati.UnitTests.Services;

public sealed class VillageServiceTests
{
    private readonly VillageRepository _villages = new();
    private readonly FakeRepository<Governorate> _governorates = new();
    private readonly FakeRepository<Source> _sources = new();
    private readonly FakeAuditRepository _audit = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _user = new();

    private readonly VillageService _service;
    private readonly Governorate _governorate;

    public VillageServiceTests()
    {
        _governorate = new Governorate
        {
            NameAr = "Test Governorate",
            NameEn = "Test Governorate"
        };

        _governorates.Add(_governorate);

        _service = new VillageService(
            _villages,
            _governorates,
            _sources,
            _unitOfWork,
            _user,
            new AuditWriter(_audit));
    }

    private CreateVillageRequest ValidRequest()
    {
        return new CreateVillageRequest(
            "Test Village",
            "Test Village",
            null,
            null,
            _governorate.Id,
            null,
            32.1m,
            35.0m,
            "Test location",
            null,
            null);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_CreatesVillageAndAudit()
    {
        var result = await _service.CreateAsync(ValidRequest());

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("Test Village", result.NameEn);
        Assert.Single(_villages.Items);
        Assert.Equal(1, _unitOfWork.SaveCount);

        var audit = Assert.Single(_audit.Entries);

        Assert.Equal("Create", audit.Action);
        Assert.Equal(result.Id, audit.EntityId);
        Assert.Equal(_user.UserId, audit.ActorId);
        Assert.NotNull(audit.AfterJson);
    }

    [Fact]
    public async Task CreateAsync_InvalidLatitude_ThrowsValidationError()
    {
        var request = ValidRequest() with
        {
            Latitude = 100m
        };

        var exception = await Assert.ThrowsAsync<AppException>(
            () => _service.CreateAsync(request));

        Assert.Equal(ErrorType.Validation, exception.ErrorType);
        Assert.Empty(_villages.Items);
        Assert.Empty(_audit.Entries);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task CreateAsync_ReaderRole_ThrowsForbidden()
    {
        _user.Role = Roles.Reader;

        var exception = await Assert.ThrowsAsync<AppException>(
            () => _service.CreateAsync(ValidRequest()));

        Assert.Equal(ErrorType.Forbidden, exception.ErrorType);
        Assert.Empty(_villages.Items);
    }

    [Fact]
    public async Task CreateAsync_MissingGovernorate_ThrowsValidationError()
    {
        var request = ValidRequest() with
        {
            GovernorateId = Guid.NewGuid()
        };

        var exception = await Assert.ThrowsAsync<AppException>(
            () => _service.CreateAsync(request));

        Assert.Equal(ErrorType.Validation, exception.ErrorType);
        Assert.Empty(_villages.Items);
    }

    [Fact]
    public async Task GetByIdAsync_MissingVillage_ThrowsNotFound()
    {
        var exception = await Assert.ThrowsAsync<AppException>(
            () => _service.GetByIdAsync(Guid.NewGuid()));

        Assert.Equal(ErrorType.NotFound, exception.ErrorType);
    }

    [Fact]
    public async Task UpdateAsync_OutdatedVersion_ThrowsConflict()
    {
        var created = await _service.CreateAsync(ValidRequest());

        var request = new UpdateVillageRequest(
            created.NameAr,
            "Updated Village",
            created.NameOrigin,
            created.NameOriginSourceId,
            created.GovernorateId,
            created.Municipality,
            created.Latitude,
            created.Longitude,
            created.LocationDescription,
            created.ElevationMeters,
            created.LandAreaKm2,
            Guid.NewGuid());

        var exception = await Assert.ThrowsAsync<AppException>(
            () => _service.UpdateAsync(created.Id, request));

        Assert.Equal(ErrorType.Conflict, exception.ErrorType);
        Assert.Single(_audit.Entries);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task UpdateAsync_ValidVersion_UpdatesVillageAndAudit()
    {
        var created = await _service.CreateAsync(ValidRequest());

        var request = new UpdateVillageRequest(
            created.NameAr,
            "Updated Village",
            created.NameOrigin,
            created.NameOriginSourceId,
            created.GovernorateId,
            created.Municipality,
            created.Latitude,
            created.Longitude,
            created.LocationDescription,
            created.ElevationMeters,
            created.LandAreaKm2,
            created.Version);

        var updated = await _service.UpdateAsync(created.Id, request);

        Assert.Equal("Updated Village", updated.NameEn);
        Assert.NotEqual(created.Version, updated.Version);
        Assert.Equal(2, _unitOfWork.SaveCount);

        var audit = _audit.Entries.Last();

        Assert.Equal("Update", audit.Action);
        Assert.NotNull(audit.BeforeJson);
        Assert.NotNull(audit.AfterJson);
    }

    [Fact]
    public async Task DeleteAsync_EditorRole_ThrowsForbidden()
    {
        var created = await _service.CreateAsync(ValidRequest());

        var exception = await Assert.ThrowsAsync<AppException>(
            () => _service.DeleteAsync(created.Id, created.Version));

        Assert.Equal(ErrorType.Forbidden, exception.ErrorType);
        Assert.Single(_villages.Items);
    }

    [Fact]
    public async Task DeleteAsync_AdminRole_DeletesVillage()
    {
        var created = await _service.CreateAsync(ValidRequest());

        _user.Role = Roles.Admin;

        await _service.DeleteAsync(created.Id, created.Version);

        Assert.Empty(_villages.Items);
        Assert.Equal("Delete", _audit.Entries.Last().Action);
        Assert.Equal(2, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task SearchAsync_InvalidPageSize_ThrowsValidationError()
    {
        var query = new VillageQuery
        {
            PageSize = 500
        };

        var exception = await Assert.ThrowsAsync<AppException>(
            () => _service.SearchAsync(query));

        Assert.Equal(ErrorType.Validation, exception.ErrorType);
    }

    private class FakeRepository<T> : IRepository<T>
        where T : Entity
    {
        public List<T> Items { get; } = new();

        public Task<T?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(
                Items.FirstOrDefault(x => x.Id == id));
        }

        public Task<IReadOnlyList<T>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<T>>(Items);
        }

        public Task<bool> ExistsAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(
                Items.Any(x => x.Id == id));
        }

        public void Add(T entity)
        {
            Items.Add(entity);
        }

        public void Remove(T entity)
        {
            Items.Remove(entity);
        }
    }

    private sealed class VillageRepository
        : FakeRepository<Village>, IVillageRepository
    {
        public Task<PagedResult<Village>> SearchAsync(
            VillageQuery query,
            CancellationToken cancellationToken = default)
        {
            var items = Items
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToList();

            return Task.FromResult(
                new PagedResult<Village>(
                    items,
                    query.Page,
                    query.PageSize,
                    Items.Count));
        }
    }

    private sealed class FakeAuditRepository : IAuditRepository
    {
        public List<AuditEntry> Entries { get; } = new();

        public void Add(AuditEntry entry)
        {
            Entries.Add(entry);
        }

        public Task<IReadOnlyList<AuditEntry>> GetHistoryAsync(
            string entityType,
            Guid entityId,
            CancellationToken cancellationToken = default)
        {
            IReadOnlyList<AuditEntry> result = Entries
                .Where(x => x.EntityType == entityType &&
                            x.EntityId == entityId)
                .ToList();

            return Task.FromResult(result);
        }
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

        public bool IsInRole(string role)
        {
            return Role == role;
        }
    }
}
