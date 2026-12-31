using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Components.QuickGrid;
using Workshop.Core;

namespace Workshop.UI.Services;

/// <summary>
/// The base of all API clients in Blazor. It knows the token and how the grid asks for a page,
/// so a client for one screen has only its own addresses.
/// </summary>
public abstract class BaseApiClient
{
    private readonly HttpClient _http;
    private readonly ITokenProvider _tokens;

    protected BaseApiClient(HttpClient http, ITokenProvider tokens)
    {
        _http = http;
        _tokens = tokens;
    }

    /// <summary>Translates between the grid and the API. Nothing else in the UI knows about paging.</summary>
    protected async Task<GridItemsProviderResult<T>> GetPageAsync<T>(
        string url,
        GridItemsProviderRequest<T> grid,
        Dictionary<string, string?> filters)
    {
        var sort = grid.GetSortByProperties().FirstOrDefault();

        var page = await SendAsync<PagedResult<T>>(HttpMethod.Post, url, new PageRequest
        {
            Skip = grid.StartIndex,
            Take = grid.Count ?? 25,
            SortColumn = sort.PropertyName,
            SortAscending = sort.Direction != SortDirection.Descending,
            Filters = filters
        }, grid.CancellationToken);

        return GridItemsProviderResult.From(page.Items, page.TotalCount);
    }

    protected async Task<T> SendAsync<T>(HttpMethod method, string url, object? body, CancellationToken ct = default)
    {
        using var request = new HttpRequestMessage(method, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", await _tokens.GetTokenAsync());
        request.Content = body is null ? null : JsonContent.Create(body);

        using var response = await _http.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<T>(ct))!;
    }
}
