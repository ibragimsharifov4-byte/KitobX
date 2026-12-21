using Application.DTOs;
using Application.Responses;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public static class Pagination
{
    public static async Task<PagedResponse<T>> PageAsync<T>(this IQueryable<T> query, PaginationFilter filter, CancellationToken ct)
    {
        var count = await query.CountAsync(ct);
        var items = await query.Skip((filter.PageNumber - 1) * filter.PageSize).Take(filter.PageSize).ToListAsync(ct);
        return new(items, filter.PageNumber, filter.PageSize, count);
    }
}
