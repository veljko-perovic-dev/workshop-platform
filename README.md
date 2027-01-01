# Workshop platform: moving a live system to .NET 8

A system for car body shops. It follows a damaged car from the first call to the invoice: repair orders, planning, working hours, parts, loan cars and insurance.

It was built over many years by many developers. Part of the logic was in C#, part in stored procedures, part in SQL inside strings. My job was to move it to .NET 8 **while people were working in it**.

The full product is private, so these are only selected parts, with names changed and queries shortened. They are here to be read and don't build on their own.

| | Old | New |
|---|---|---|
| Runtime | .NET Framework 4.8 | .NET 8 |
| API | MVC 5 controllers | Minimal API |
| Pages | Razor and jQuery | Blazor, and .NET MAUI for phones and tablets |
| Data | Dapper, stored procedures, SQL in strings | EF Core over views |
| **Used by both** | | **Core in .NET Standard 2.0** |

## No big switch

People use this system all day, so it couldn't be turned off and rewritten.

- **The new core went under the old application.** Both versions use it, together with the same database.
- **Screens move one by one.** Each one gets a view instead of its procedure, a handler and a new Blazor page.
- **The old code is deleted screen by screen,** as soon as nothing uses it anymore.

```mermaid
flowchart TB
    Old[Old application<br/>MVC 5, .NET Framework 4.8] --> Core
    New[Blazor<br/>browser, phone, tablet] --> Api[New API<br/>.NET 8]
    Api --> Core[Shared core<br/>.NET Standard 2.0]
    Core --> Db[(One SQL Server database)]
    Old -.->|less with every screen| Db
```

For each screen:

1. Find which procedure its request ends in
2. Turn that procedure into a view
3. Write a handler that reads it
4. If the old page stays for a while, give it the new handler too
5. Open the same handler in the new API and build the Blazor page
6. Delete the procedure, the old page and its models

## Parts

| | |
|---|---|
| [1. Shared core](01-shared-core) | Code that runs on .NET Framework 4.8 and .NET 8 |
| [2. One handler, two applications](02-one-handler-two-applications) | New code inside the old application |
| [3. Procedures to views](03-procedures-to-views) | Queries that the code can filter and reuse |
| [4. Employee status](04-employee-status) | Temporary tables turned into one query |
| [5. Breaking up a screen](05-breaking-up-a-screen) | One file with 742 lines that did everything |
| [6. Stopping work](06-stopping-work) | Correct hours, with pauses and parallel tasks |
| [7. Lists](07-lists) | One way to page, sort and filter |
| [8. One UI](08-one-ui) | The same pages in the browser and on the phone |
| [9. Database versions](09-database-versions) | The same changes on every database |

This is code from the middle of the migration: some screens were already new, and others still ran in the old application.
