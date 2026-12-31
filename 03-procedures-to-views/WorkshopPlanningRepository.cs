using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Workshop.Core.Planning;

public class WorkshopPlanningRepository : IWorkshopPlanningRepository
{
    private readonly WorkshopDbContext _context;

    public WorkshopPlanningRepository(WorkshopDbContext context)
    {
        _context = context;
    }

    public async Task<PlanningRow[]> GetBySiteAsync(int siteId, CancellationToken ct = default)
    {
        // Becomes one query: SELECT ... FROM View_WorkshopPlanning WHERE SiteID = @siteId ORDER BY ...
        return await _context.WorkshopPlanning
            .Where(row => row.SiteId == siteId)
            .OrderBy(row => row.LicencePlate)
            .ThenBy(row => row.RepairOrderNumber)
            .ThenBy(row => row.TaskSequence)
            .ToArrayAsync(ct);
    }
}

public class PlanningRowConfiguration : IEntityTypeConfiguration<PlanningRow>
{
    public void Configure(EntityTypeBuilder<PlanningRow> row)
    {
        // Without a key EF Core never tracks or saves these rows. A view is only for reading.
        row.HasNoKey();
        row.ToView("View_WorkshopPlanning");
    }
}
