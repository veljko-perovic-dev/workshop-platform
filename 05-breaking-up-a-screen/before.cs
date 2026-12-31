// The old code, shortened: one class builds the SQL, runs it, filters, sorts, and prepares the page.

public override LoanCarStatusPage Execute()
{
    var sql = @"SELECT ... FROM LoanCarReservation r INNER JOIN ... WHERE r.SiteID IN ({0})";

    sql = string.Format(sql, string.Join(",", _search.SiteIds));

    if (!string.IsNullOrEmpty(_search.VehicleType))
    {
        sql += string.Format(" AND c.VehicleType = '{0}'", _search.VehicleType);
    }

    // Every reservation is loaded, and split into two lists in memory.
    var all = _connection.Query<LoanCarStatusRow>(sql).ToList();

    page.GoingOut = all.Where(r => r.PickedUpAt == null).ToList();
    page.ComingBack = all.Where(r => r.PickedUpAt != null && r.ReturnedAt == null).ToList();

    // ... then the drop-down lists, the car classes, the free cars and the sorting
}
