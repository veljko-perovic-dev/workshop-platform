# 3. Procedures to views

The old application read almost everything through [stored procedures](before.sql). They were slow, and every new filter meant another parameter or another procedure.

- **The joins became [a view](after.sql).** They had been correct for years, so there was no reason to write them again in C#.
- **The parameters moved [to the code](WorkshopPlanningRepository.cs).** EF Core adds the filter, the sorting and the page to the query, so the database returns only the rows that the screen shows.
- **One view serves several screens.** Each one adds its own filter.

Procedures that write data [went completely to C#](../06-stopping-work), because those are business rules.
