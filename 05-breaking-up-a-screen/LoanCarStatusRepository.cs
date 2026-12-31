using Microsoft.EntityFrameworkCore;

namespace Workshop.Core.LoanCars;

/// <summary>
/// Loan cars that customers should pick up or bring back. Each list is its own query,
/// so the database returns only the rows of the page that the user is looking at.
/// </summary>
public class LoanCarStatusRepository : ILoanCarStatusRepository
{
    private readonly WorkshopDbContext _context;

    public LoanCarStatusRepository(WorkshopDbContext context)
    {
        _context = context;
    }

    public Task<PagedResult<LoanCarStatusRow>> GetGoingOutAsync(PageRequest page, CancellationToken ct = default)
    {
        var query = _context.LoanCarStatus.Where(r => r.PickedUpAt == null);

        return Filter(query, page).ToPageAsync(page, defaultSort: nameof(LoanCarStatusRow.PlannedPickup), ct);
    }

    public Task<PagedResult<LoanCarStatusRow>> GetComingBackAsync(PageRequest page, CancellationToken ct = default)
    {
        var query = _context.LoanCarStatus.Where(r => r.PickedUpAt != null && r.ReturnedAt == null);

        return Filter(query, page).ToPageAsync(page, defaultSort: nameof(LoanCarStatusRow.PlannedReturn), ct);
    }

    // Nothing runs here. Each Where only adds to the query, and the values travel as parameters.
    private static IQueryable<LoanCarStatusRow> Filter(IQueryable<LoanCarStatusRow> query, PageRequest page)
    {
        if (page.TryGetFilter("VehicleType", out var vehicleType))
        {
            query = query.Where(r => r.VehicleType == vehicleType);
        }

        if (page.TryGetFilter("CarClass", out var carClass))
        {
            query = query.Where(r => r.CarClass == carClass);
        }

        if (page.TryGetFilter("Sites", out var sites))
        {
            var names = sites.Split(',');
            query = query.Where(r => names.Contains(r.SiteName));
        }

        return query;
    }
}
