using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Qaryati.Application.Exceptions;
using Qaryati.Application.Interfaces;

namespace Qaryati.Infrastructure.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly QaryatiDbContext _context;

    public UnitOfWork(QaryatiDbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.SaveChangesAsync(
                cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new AppException(
                ErrorType.Conflict,
                "The record was changed or removed by another request.");
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is SqlException sql &&
                  (sql.Number is 2601 or 2627))
        {
            throw new AppException(
                ErrorType.Conflict,
                "A record with the same unique values already exists.");
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is SqlException sql &&
                  sql.Number == 547)
        {
            throw new AppException(
                ErrorType.Conflict,
                "The operation violates a database relationship or constraint.");
        }
    }
}
