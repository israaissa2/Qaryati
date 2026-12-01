using Qaryati.Domain.Common;

namespace Qaryati.Application.Interfaces;

public interface IRepository<T> where T : Entity
{
    Task<T?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<T>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    void Add(T entity);

    void Remove(T entity);
}
