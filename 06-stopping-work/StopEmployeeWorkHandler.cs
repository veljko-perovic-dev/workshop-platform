namespace Workshop.Core.Activities;

/// <summary>
/// The employee pressed Stop. Ends everything that he is working on at the moment.
/// </summary>
public class StopEmployeeWorkHandler : IStopEmployeeWorkHandler
{
    private readonly IActivityRepository _activities;
    private readonly IGetEmployeePausesHandler _getPauses;

    public StopEmployeeWorkHandler(IActivityRepository activities, IGetEmployeePausesHandler getPauses)
    {
        _activities = activities;
        _getPauses = getPauses;
    }

    public async Task HandleAsync(int employeeId, DateTime stoppedAt, CancellationToken ct = default)
    {
        var open = await _activities.GetOpenAsync(employeeId, ct);
        var pieces = new List<Activity>();

        foreach (var activity in open)
        {
            // Two tasks at once are half of the time each. Otherwise one hour would be counted twice.
            activity.WorkShare = 100m / open.Count;

            var pauses = await _getPauses.HandleAsync(employeeId, activity.StartDate, ct);
            pieces.AddRange(activity.Stop(stoppedAt, pauses));
        }

        // Saved together, so there is never a half of a job in the database.
        await _activities.SaveAsync(pieces, ct);
    }
}
