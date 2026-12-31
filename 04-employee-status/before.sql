-- Before, shortened: every step fills a temporary table, and the next step reads from it.

CREATE PROCEDURE Workshop.SP_GetEmployees (@SiteID int, @DayOfWeek nvarchar(20))
AS
BEGIN
    DECLARE @TaskTimes TABLE (EmployeeID int, TaskID int, PlannedHours decimal(18, 2), SpentHours decimal(18, 2));
    INSERT INTO @TaskTimes  SELECT /* hours for each open task */ ...;

    DECLARE @Statuses TABLE (EmployeeID int, Name nvarchar(200), Status int);
    INSERT INTO @Statuses   SELECT /* idle, on time or late */ ... FROM Employee LEFT JOIN @TaskTimes ...;

    SELECT /* absent wins over everything else */ ... FROM @Statuses LEFT JOIN Shift ... LEFT JOIN Absence ...;
END
