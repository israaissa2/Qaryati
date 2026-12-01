using Microsoft.EntityFrameworkCore;
using Qaryati.Application.Interfaces;
using Qaryati.Domain.Common;

namespace Qaryati.Infrastructure.Persistence.Repositories;

public class EfRepository<T> : IRepository<T>
    where T : Entity
{
    protected readonly QaryatiDbContext Context;

    protected DbSet<T> Entities => Context.Set<T>();

    public EfRepository(QaryatiDbContext context)
    {
        Context = context;
    }

    public async Task<T?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await Entities.FirstOrDefaultAsync(
            x => x.Id == id,
            cancellationToken);
    }

    public async Task<IReadOnlyList<T>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await Entities
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public Task<bool> ExistsAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return Entities.AnyAsync(
            x => x.Id == id,
            cancellationToken);
    }

    public void Add(T entity)
    {
        Entities.Add(entity);
    }

    public void Remove(T entity)
    {
        Entities.Remove(entity);
    }
}
