-- Before: the parameters, the joins and the sorting are all in the database.
-- A page that needs the same data with one more filter needs one more procedure.

CREATE PROCEDURE Planning.SP_GetPlanning (@SiteID int, @Language nvarchar(25))
AS
BEGIN
    DECLARE @Now datetime = GETDATE();

    SELECT v.LicencePlate,
           ro.RepairOrderNumber,
           ro.PlannedEndDate,
           tt.Name AS TaskType,
           t.PlannedHours,
           SUM(COALESCE(a.HoursSpent, 0)) AS SpentHours
    FROM RepairOrder ro
        INNER JOIN Vehicle  v  ON v.VehicleID = ro.VehicleID
        INNER JOIN Damage   d  ON d.RepairOrderID = ro.RepairOrderID
        INNER JOIN Task     t  ON t.DamageID = d.DamageID
        INNER JOIN TaskType tt ON tt.TaskTypeID = t.TaskTypeID
        LEFT JOIN  Activity a  ON a.TaskID = t.TaskID
    WHERE ro.SiteID = @SiteID
      AND ro.PlannedStartDate < @Now
      AND ro.Status = 'InRepair'
    GROUP BY v.LicencePlate, ro.RepairOrderNumber, ro.PlannedEndDate, tt.Name, tt.Sequence, t.TaskID, t.PlannedHours
    ORDER BY v.LicencePlate, ro.RepairOrderNumber, tt.Sequence;
END
