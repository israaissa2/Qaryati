using Qaryati.Application.Common;
using Qaryati.Application.DTOs;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Interfaces;
using Qaryati.Application.Services;
using Qaryati.Domain.Entities;
using Xunit;

namespace Qaryati.UnitTests.Services;

public sealed class SourceServiceTests
{
    private readonly FakeRepository _repository = new();
    private readonly FakeAuditRepository _audit = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _user = new();

    private readonly SourceService _service;

    public SourceServiceTests()
    {
        _service = new SourceService(
            _repository,
            _unitOfWork,
            _user,
            new AuditWriter(_audit));
    }

    private static CreateSourceRequest ValidRequest()
    {
        return new CreateSourceRequest(
            "Population Statistics",
            "Test Publisher",
            "https://example.org/statistics",
            "Page 12",
            new DateOnly(2020, 1, 1));
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_CreatesSource()
    {
        var result = await _service.CreateAsync(
            ValidRequest());

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("Population Statistics", result.Title);
        Assert.Single(_repository.Items);
        Assert.Equal(1, _unitOfWork.SaveCount);

        var audit = Assert.Single(_audit.Entries);

        Assert.Equal("Create", audit.Action);
        Assert.Equal(result.Id, audit.EntityId);
    }

    [Fact]
    public async Task CreateAsync_EmptyTitle_ThrowsValidation()
    {
        var request = ValidRequest() with
        {
            Title = ""
        };

        var exception = await Assert.ThrowsAsync<AppException>(
            () => _service.CreateAsync(request));

        Assert.Equal(ErrorType.Validation, exception.ErrorType);
        Assert.Empty(_repository.Items);
        Assert.Empty(_audit.Entries);
    }

    [Theory]
    [InlineData("invalid-url")]
    [InlineData("ftp://example.org")]
    [InlineData("javascript:alert(1)")]
    public async Task CreateAsync_InvalidUrl_ThrowsValidation(
        string url)
    {
        var request = ValidRequest() with
        {
            Url = url
        };

        var exception = await Assert.ThrowsAsync<AppException>(
            () => _service.CreateAsync(request));

        Assert.Equal(ErrorType.Validation, exception.ErrorType);
        Assert.Empty(_repository.Items);
    }

    [Fact]
    public async Task CreateAsync_ReaderRole_ThrowsForbidden()
    {
        _user.Role = Roles.Reader;

        var exception = await Assert.ThrowsAsync<AppException>(
            () => _service.CreateAsync(ValidRequest()));

        Assert.Equal(ErrorType.Forbidden, exception.ErrorType);
        Assert.Empty(_repository.Items);
    }

    [Fact]
    public async Task GetByIdAsync_MissingSource_ThrowsNotFound()
    {
        var exception = await Assert.ThrowsAsync<AppException>(
            () => _service.GetByIdAsync(Guid.NewGuid()));

        Assert.Equal(ErrorType.NotFound, exception.ErrorType);
    }

    [Fact]
    public async Task UpdateAsync_ValidVersion_UpdatesSource()
    {
        var created = await _service.CreateAsync(
            ValidRequest());

        var updated = await _service.UpdateAsync(
            created.Id,
            new UpdateSourceRequest(
                "Updated title",
                created.Publisher,
                created.Url,
                created.ReferenceDetails,
                created.PublishedDate,
                created.Version));

        Assert.Equal("Updated title", updated.Title);
        Assert.NotEqual(created.Version, updated.Version);
        Assert.Equal(2, _unitOfWork.SaveCount);
        Assert.Equal("Update", _audit.Entries.Last().Action);
    }

    [Fact]
    public async Task UpdateAsync_OldVersion_ThrowsConflict()
    {
        var created = await _service.CreateAsync(
            ValidRequest());

        var exception = await Assert.ThrowsAsync<AppException>(
            () => _service.UpdateAsync(
                created.Id,
                new UpdateSourceRequest(
                    "Updated title",
                    null,
                    null,
                    null,
                    null,
                    Guid.NewGuid())));

        Assert.Equal(ErrorType.Conflict, exception.ErrorType);
        Assert.Equal(1, _unitOfWork.SaveCount);
        Assert.Single(_audit.Entries);
    }

    [Fact]
    public async Task DeleteAsync_EditorRole_ThrowsForbidden()
    {
        var created = await _service.CreateAsync(
            ValidRequest());

        var exception = await Assert.ThrowsAsync<AppException>(
            () => _service.DeleteAsync(
                created.Id, created.Version));

        Assert.Equal(ErrorType.Forbidden, exception.ErrorType);
        Assert.Single(_repository.Items);
    }

    [Fact]
    public async Task DeleteAsync_AdminRole_RemovesSource()
    {
        var created = await _service.CreateAsync(
            ValidRequest());

        _user.Role = Roles.Admin;

        await _service.DeleteAsync(
            created.Id, created.Version);

        Assert.Empty(_repository.Items);
        Assert.Equal("Delete", _audit.Entries.Last().Action);
        Assert.Equal(2, _unitOfWork.SaveCount);
    }

    private sealed class FakeRepository : IRepository<Source>
    {
        public List<Source> Items { get; } = new();

        public Task<Source?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
            => Task.FromResult(
                Items.FirstOrDefault(x => x.Id == id));

        public Task<IReadOnlyList<Source>> GetAllAsync(
            CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<Source>>(Items);

        public Task<bool> ExistsAsync(
            Guid id,
            CancellationToken cancellationToken = default)
            => Task.FromResult(
                Items.Any(x => x.Id == id));

        public void Add(Source entity) => Items.Add(entity);

        public void Remove(Source entity) => Items.Remove(entity);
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
        public string? UserId { get; set; } = "test-editor";

        public bool IsAuthenticated { get; set; } = true;

        public string Role { get; set; } = Roles.Editor;

        public bool IsInRole(string role) => Role == role;
    }
}
