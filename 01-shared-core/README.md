# 1. Shared core

The old application runs on .NET Framework 4.8 and the new one on .NET 8. While both are in use, they have to follow the same business rules.

- **[One core for both](Core.csproj), in .NET Standard 2.0.** It is the newest version that both can use, because .NET Framework never got support for 2.1.
- **Everything they share is inside:** entities, handlers and data access. Controllers, endpoints and pages stay outside.
- **New screens get new models.** The old ones are deleted together with the last screen that uses them.

The core stays on EF Core 3.1, the last version that runs on .NET Framework, until the old application is turned off.
