using Qaryati.Application.Common;
using Qaryati.Application.DTOs;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Interfaces;
using Qaryati.Application.Services;
using Qaryati.Domain.Entities;
using Xunit;

namespace Qaryati.UnitTests.Services;

public sealed class GovernorateServiceTests
{
    private readonly FakeRepository _repository = new();
    private readonly FakeAuditRepository _audit = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _user = new();

    private readonly GovernorateService _service;

    public GovernorateServiceTests()
    {
        _service = new GovernorateService(
            _repository,
            _unitOfWork,
            _user,
            new AuditWriter(_audit));
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_CreatesGovernorate()
    {
        var result = await _service.CreateAsync(
            new CreateGovernorateRequest("Nablus AR", "Nablus"));

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("Nablus", result.NameEn);
        Assert.Single(_repository.Items);
        Assert.Equal(1, _unitOfWork.SaveCount);

        var audit = Assert.Single(_audit.Entries);

        Assert.Equal("Create", audit.Action);
        Assert.Equal(result.Id, audit.EntityId);
    }

    [Fact]
    public async Task CreateAsync_DuplicateName_ThrowsConflict()
    {
        await _service.CreateAsync(
            new CreateGovernorateRequest("Nablus AR", "Nablus"));

        var exception = await Assert.ThrowsAsync<AppException>(
            () => _service.CreateAsync(
                new CreateGovernorateRequest("Another Name", "nablus")));

        Assert.Equal(ErrorType.Conflict, exception.ErrorType);
        Assert.Single(_repository.Items);
        Assert.Single(_audit.Entries);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task CreateAsync_EmptyName_ThrowsValidationError()
    {
        var exception = await Assert.ThrowsAsync<AppException>(
            () => _service.CreateAsync(
                new CreateGovernorateRequest("", "Nablus")));

        Assert.Equal(ErrorType.Validation, exception.ErrorType);
        Assert.Empty(_repository.Items);
        Assert.Empty(_audit.Entries);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task CreateAsync_EditorRole_ThrowsForbidden()
    {
        _user.Role = Roles.Editor;

        var exception = await Assert.ThrowsAsync<AppException>(
            () => _service.CreateAsync(
                new CreateGovernorateRequest("Nablus AR", "Nablus")));

        Assert.Equal(ErrorType.Forbidden, exception.ErrorType);
        Assert.Empty(_repository.Items);
    }

    [Fact]
    public async Task GetByIdAsync_MissingGovernorate_ThrowsNotFound()
    {
        var exception = await Assert.ThrowsAsync<AppException>(
            () => _service.GetByIdAsync(Guid.NewGuid()));

        Assert.Equal(ErrorType.NotFound, exception.ErrorType);
    }

    [Fact]
    public async Task UpdateAsync_ValidVersion_UpdatesGovernorate()
    {
        var created = await _service.CreateAsync(
            new CreateGovernorateRequest("Nablus AR", "Nablus"));

        var updated = await _service.UpdateAsync(
            created.Id,
            new UpdateGovernorateRequest(
                "Updated AR",
                "Updated EN",
                created.Version));

        Assert.Equal("Updated EN", updated.NameEn);
        Assert.NotEqual(created.Version, updated.Version);
        Assert.Equal(2, _unitOfWork.SaveCount);

        var audit = _audit.Entries.Last();

        Assert.Equal("Update", audit.Action);
        Assert.NotNull(audit.BeforeJson);
        Assert.NotNull(audit.AfterJson);
    }

    [Fact]
    public async Task UpdateAsync_OldVersion_ThrowsConflict()
    {
        var created = await _service.CreateAsync(
            new CreateGovernorateRequest("Nablus AR", "Nablus"));

        var exception = await Assert.ThrowsAsync<AppException>(
            () => _service.UpdateAsync(
                created.Id,
                new UpdateGovernorateRequest(
                    "Updated AR",
                    "Updated EN",
                    Guid.NewGuid())));

        Assert.Equal(ErrorType.Conflict, exception.ErrorType);
        Assert.Equal(1, _unitOfWork.SaveCount);
        Assert.Single(_audit.Entries);
    }

    [Fact]
    public async Task DeleteAsync_AdminRole_RemovesGovernorate()
    {
        var created = await _service.CreateAsync(
            new CreateGovernorateRequest("Nablus AR", "Nablus"));

        await _service.DeleteAsync(
            created.Id,
            created.Version);

        Assert.Empty(_repository.Items);
        Assert.Equal("Delete", _audit.Entries.Last().Action);
        Assert.Equal(2, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task DeleteAsync_EditorRole_ThrowsForbidden()
    {
        var created = await _service.CreateAsync(
            new CreateGovernorateRequest("Nablus AR", "Nablus"));

        _user.Role = Roles.Editor;

        var exception = await Assert.ThrowsAsync<AppException>(
            () => _service.DeleteAsync(
                created.Id,
                created.Version));

        Assert.Equal(ErrorType.Forbidden, exception.ErrorType);
        Assert.Single(_repository.Items);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsOrderedGovernorates()
    {
        await _service.CreateAsync(
            new CreateGovernorateRequest("B", "Bethlehem"));

        await _service.CreateAsync(
            new CreateGovernorateRequest("A", "Nablus"));

        var result = await _service.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("A", result[0].NameAr);
        Assert.Equal("B", result[1].NameAr);
    }

    private sealed class FakeRepository
        : IRepository<Governorate>
    {
        public List<Governorate> Items { get; } = new();

        public Task<Governorate?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(
                Items.FirstOrDefault(x => x.Id == id));
        }

        public Task<IReadOnlyList<Governorate>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<Governorate>>(
                Items);
        }

        public Task<bool> ExistsAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(
                Items.Any(x => x.Id == id));
        }

        public void Add(Governorate entity)
        {
            Items.Add(entity);
        }

        public void Remove(Governorate entity)
        {
            Items.Remove(entity);
        }
    }

    private sealed class FakeAuditRepository
        : IAuditRepository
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

    private sealed class FakeUnitOfWork
        : IUnitOfWork
    {
        public int SaveCount { get; private set; }

        public Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            SaveCount++;

            return Task.FromResult(1);
        }
    }

    private sealed class FakeCurrentUser
        : ICurrentUser
    {
        public string? UserId { get; set; } = "test-admin";

        public bool IsAuthenticated { get; set; } = true;

        public string Role { get; set; } = Roles.Admin;

        public bool IsInRole(string role)
        {
            return Role == role;
        }
    }
}
