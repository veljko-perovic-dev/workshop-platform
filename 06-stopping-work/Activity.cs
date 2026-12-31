namespace Workshop.Core.Activities;

/// <summary>
/// One continuous piece of work of one employee on one task.
/// </summary>
public class Activity
{
    public int ActivityId { get; set; }
    public int TaskId { get; set; }
    public int EmployeeId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    /// <summary>The part of the employee's time that goes to this task, in percent.</summary>
    public decimal WorkShare { get; set; } = 100;

    /// <summary>The piece before the pause, so the whole job can still be followed.</summary>
    public Activity? ContinuedFrom { get; set; }

    /// <summary>
    /// Ends the work and cuts out the pauses that are inside it.
    /// 11:00 to 14:00 with a pause from 12:30 to 13:00 becomes 11:00 to 12:30 and 13:00 to 14:00.
    /// </summary>
    public List<Activity> Stop(DateTime stoppedAt, IEnumerable<TimeRange> pauses)
    {
        EndDate = stoppedAt;

        var pieces = new List<Activity> { this };

        foreach (var pause in pauses.OrderBy(p => p.From))
        {
            var last = pieces[pieces.Count - 1];

            // Only a pause with work on both sides is cut out.
            if (pause.From <= last.StartDate || pause.To >= stoppedAt)
            {
                continue;
            }

            last.EndDate = pause.From;
            pieces.Add(last.ContinueAfter(pause, stoppedAt));
        }

        return pieces;
    }

    private Activity ContinueAfter(TimeRange pause, DateTime stoppedAt)
    {
        return new Activity
        {
            TaskId = TaskId,
            EmployeeId = EmployeeId,
            StartDate = pause.To,
            EndDate = stoppedAt,
            WorkShare = WorkShare,
            ContinuedFrom = this
        };
    }
}
