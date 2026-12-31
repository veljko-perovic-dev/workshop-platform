-- 1.0.96
-- View for the status of loan cars.

IF NOT EXISTS (SELECT 1 FROM sys.views WHERE name = 'View_LoanCarStatus')
BEGIN
    -- CREATE VIEW has to be alone in its batch. EXEC gives it one, so it can stay inside the check.
    EXEC ('
        CREATE VIEW dbo.View_LoanCarStatus
        AS
        SELECT r.ReservationID,
               s.SiteName,
               car.LicencePlate,
               -- Some customers reserve a class of car and get the exact one later.
               COALESCE(carClass.Name, reservedClass.Name) AS CarClass,
               COALESCE(carClass.VehicleType, reservedClass.VehicleType) AS VehicleType,
               r.PlannedPickup,
               r.PlannedReturn,
               r.PickedUpAt,
               r.ReturnedAt
        FROM LoanCarReservation r
            INNER JOIN Site         s             ON s.SiteID = r.SiteID
            LEFT JOIN  LoanCar      car           ON car.LoanCarID = r.LoanCarID
            LEFT JOIN  LoanCarClass carClass      ON carClass.ClassID = car.ClassID
            LEFT JOIN  LoanCarClass reservedClass ON reservedClass.ClassID = r.ClassID
    ');
END

-- The next script is chosen by this number.
UPDATE DbVersion SET Version = '1.0.96';
