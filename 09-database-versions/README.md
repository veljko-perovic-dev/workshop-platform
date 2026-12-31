# 9. Database versions

The old and the new application use the same database, so a change that is forgotten on one server breaks both.

- **Every change is a numbered SQL script,** like [this one](v1.0.96.sql). It can run twice without harm, and it writes its number at the end, so you can see which version a database has.
- **No EF Core migrations.** The system already used scripts, and a second way of changing the same database would only add confusion.
- **Tests read the views from a real database.** The compiler can't see that a view and its class have different columns, but the tests can.
