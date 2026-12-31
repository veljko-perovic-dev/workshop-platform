using Microsoft.AspNetCore.Components.QuickGrid;
using Workshop.Core.LoanCars;

namespace Workshop.UI.Services;

// All that a new screen with lists has to write.
public class LoanCarApiClient : BaseApiClient, ILoanCarApiClient
{
    public LoanCarApiClient(HttpClient http, ITokenProvider tokens) : base(http, tokens)
    {
    }

    public Task<GridItemsProviderResult<LoanCarStatusRow>> GetGoingOutAsync(
        GridItemsProviderRequest<LoanCarStatusRow> grid, Dictionary<string, string?> filters)
        => GetPageAsync("/loan-cars/going-out", grid, filters);

    public Task<GridItemsProviderResult<LoanCarStatusRow>> GetComingBackAsync(
        GridItemsProviderRequest<LoanCarStatusRow> grid, Dictionary<string, string?> filters)
        => GetPageAsync("/loan-cars/coming-back", grid, filters);
}
