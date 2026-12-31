using Workshop.Core.Planning;

namespace Workshop.Api.Endpoints;

/// <summary>
/// The new application, .NET 8. The same handler as in PlanningController.
/// </summary>
public static class PlanningEndpoints
{
    public static void MapPlanningEndpoints(this WebApplication app)
    {
        app.MapGet("/sites/{siteId:int}/planning",
            async (int siteId, IGetWorkshopPlanningHandler handler, CancellationToken ct) =>
                await handler.HandleAsync(siteId, ct));
    }
}
