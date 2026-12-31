-- After: the same steps, with names, in one query.

CREATE VIEW dbo.View_EmployeeStatus
AS
WITH OpenTasks AS
(
    -- Tasks that somebody is working on now, with all the hours each employee spent on them.
    SELECT a.EmployeeID, t.TaskID, t.PlannedHours, SUM(COALESCE(a.HoursSpent, 0)) AS SpentHours
    FROM Task t
        INNER JOIN Activity a ON a.TaskID = t.TaskID
    WHERE t.PlannedHours > 0
      AND EXISTS (SELECT 1 FROM Activity o WHERE o.TaskID = t.TaskID AND o.EndDate IS NULL)
    GROUP BY a.EmployeeID, t.TaskID, t.PlannedHours
),
Workload AS
(
    SELECT EmployeeID,
           SUM(CASE WHEN SpentHours > PlannedHours THEN 1 ELSE 0 END) AS LateTasks
    FROM OpenTasks
    GROUP BY EmployeeID
),
WorkDays AS
(
    -- The old parameter @DayOfWeek. As a column, the code can filter by it.
    SELECT DayOfWeek
    FROM (VALUES ('Monday'), ('Tuesday'), ('Wednesday'), ('Thursday'), ('Friday'), ('Saturday'), ('Sunday')) AS d (DayOfWeek)
)
SELECT e.SiteID, e.EmployeeID, e.Name, d.DayOfWeek,
       CASE
           WHEN NOT EXISTS (SELECT 1 FROM Shift s WHERE s.EmployeeID = e.EmployeeID AND s.DayOfWeek = d.DayOfWeek)
             OR EXISTS (SELECT 1 FROM Absence x WHERE x.EmployeeID = e.EmployeeID
                                                  AND SYSDATETIME() BETWEEN x.DateFrom AND x.DateTo) THEN 'Absent'
           WHEN w.EmployeeID IS NULL THEN 'Idle'
           WHEN w.LateTasks > 0      THEN 'Late'
           ELSE 'OnTime'
       END AS Status
FROM Employee e
    CROSS JOIN WorkDays d
    LEFT JOIN  Workload w ON w.EmployeeID = e.EmployeeID;
