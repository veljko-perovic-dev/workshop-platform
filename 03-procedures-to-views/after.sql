-- After: only the joins and what "in the workshop" means.
-- @SiteID became the column SiteID, and the sorting moved to the code.

CREATE VIEW dbo.View_WorkshopPlanning
AS
SELECT ro.SiteID,
       v.LicencePlate,
       ro.RepairOrderNumber,
       ro.PlannedEndDate,
       tt.Name AS TaskType,
       tt.Sequence AS TaskSequence,
       t.TaskID,
       t.PlannedHours,
       SUM(COALESCE(a.HoursSpent, 0)) AS SpentHours
FROM RepairOrder ro
    INNER JOIN Vehicle  v  ON v.VehicleID = ro.VehicleID
    INNER JOIN Damage   d  ON d.RepairOrderID = ro.RepairOrderID
    INNER JOIN Task     t  ON t.DamageID = d.DamageID
    INNER JOIN TaskType tt ON tt.TaskTypeID = t.TaskTypeID
    LEFT JOIN  Activity a  ON a.TaskID = t.TaskID
WHERE ro.PlannedStartDate < SYSDATETIME()
  AND ro.Status = 'InRepair'
GROUP BY ro.SiteID, v.LicencePlate, ro.RepairOrderNumber, ro.PlannedEndDate, tt.Name, tt.Sequence, t.TaskID, t.PlannedHours;
