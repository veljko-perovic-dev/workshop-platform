namespace Workshop.Core;

/// <summary>
/// What every list in the system asks for. The filters are different on each screen, so they travel by name.
/// </summary>
public class PageRequest
{
    public int Skip { get; set; }
    public int Take { get; set; } = 25;
    public string? SortColumn { get; set; }
    public bool SortAscending { get; set; } = true;
    public Dictionary<string, string?> Filters { get; set; } = new();

    public bool TryGetFilter(string name, out string value)
    {
        Filters.TryGetValue(name, out var found);
        value = found ?? string.Empty;

        // An empty field on the screen means "all", not "search for nothing".
        return value.Length > 0;
    }
}

public class PagedResult<T>
{
    public int TotalCount { get; set; }
    public T[] Items { get; set; } = Array.Empty<T>();
}
