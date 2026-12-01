namespace Qaryati.Application.Common;

public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    long TotalCount)
{
    public long TotalPages =>
        PageSize > 0
            ? (long)Math.Ceiling((double)TotalCount / PageSize)
            : 0;
}
