namespace Workshop.Core.Planning;

public interface IGetWorkshopPlanningHandler
{
    Task<PlanningRow[]> HandleAsync(int siteId, CancellationToken ct = default);
}

/// <summary>
/// The planning board of one site. It does not know about MVC, HTTP or the logged-in user,
/// and that is why both applications can call it.
/// </summary>
public class GetWorkshopPlanningHandler : IGetWorkshopPlanningHandler
{
    private readonly IWorkshopPlanningRepository _planning;

    public GetWorkshopPlanningHandler(IWorkshopPlanningRepository planning)
    {
        _planning = planning;
    }

    public async Task<PlanningRow[]> HandleAsync(int siteId, CancellationToken ct = default)
    {
        return await _planning.GetBySiteAsync(siteId, ct);
    }
}
