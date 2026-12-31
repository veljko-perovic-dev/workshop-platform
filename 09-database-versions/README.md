# 9. Database versions

Every change of the database is a numbered SQL script, like [this one](v1.0.96.sql). It checks whether the change is already there, so running it twice does no harm, and writes its number at the end.

The system already worked this way, and both applications use the same database. During the migration I didn't want a second way of changing it, so there are no EF Core migrations.

The compiler can't know if a view and its class have the same columns. That's what the integration tests are for: they read the views from a real database.
