namespace Workshop.Core.Activities;

/// <summary>
/// Nobody enters pauses. They are the gaps between the shifts in the employee's working plan.
/// </summary>
public class GetEmployeePausesHandler : IGetEmployeePausesHandler
{
    private readonly IWorkingPlanRepository _plans;

    public GetEmployeePausesHandler(IWorkingPlanRepository plans)
    {
        _plans = plans;
    }

    public async Task<List<TimeRange>> HandleAsync(int employeeId, DateTime day, CancellationToken ct = default)
    {
        var shifts = await _plans.GetShiftsAsync(employeeId, day.DayOfWeek, ct);
        var ordered = shifts.OrderBy(s => s.From).ToList();
        var pauses = new List<TimeRange>();

        for (var i = 0; i < ordered.Count; i++)
        {
            var isLast = i == ordered.Count - 1;

            // After the last shift comes the night. If someone forgets to stop, the night is not counted as work.
            var next = isLast ? ordered[0].From + TimeSpan.FromDays(1) : ordered[i + 1].From;

            pauses.Add(new TimeRange(day.Date + ordered[i].To, day.Date + next));
        }

        return pauses;
    }
}
