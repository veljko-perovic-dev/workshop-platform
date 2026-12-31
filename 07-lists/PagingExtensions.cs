using Microsoft.EntityFrameworkCore;

namespace Workshop.Core;

public static class PagingExtensions
{
    /// <summary>
    /// The last step of every list: sorts, counts and reads one page. All of it happens in the database.
    /// </summary>
    public static async Task<PagedResult<T>> ToPageAsync<T>(
        this IQueryable<T> query,
        PageRequest page,
        string defaultSort,
        CancellationToken ct = default) where T : class
    {
        var column = string.IsNullOrEmpty(page.SortColumn) ? defaultSort : page.SortColumn;

        // The name comes from the screen, but EF Core accepts only a property of T. Anything else is an error, not SQL.
        var sorted = page.SortAscending
            ? query.OrderBy(row => EF.Property<object>(row, column))
            : query.OrderByDescending(row => EF.Property<object>(row, column));

        return new PagedResult<T>
        {
            TotalCount = await query.CountAsync(ct),
            Items = await sorted.Skip(page.Skip).Take(page.Take).ToArrayAsync(ct)
        };
    }
}
