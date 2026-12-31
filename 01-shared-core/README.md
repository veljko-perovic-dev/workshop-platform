# 1. Shared core

The old application runs on .NET Framework 4.8 and the new one on .NET 8. Two copies of the business rules would mean making every change twice, and sooner or later one would be forgotten.

So there is [one core](Core.csproj) in **.NET Standard 2.0**, the newest version that both can use. .NET Framework never got support for 2.1. For the same reason the core stays on EF Core 3.1 until the old application is gone.

The rule was simple: whatever is the same in both applications goes into the core. Entities, handlers, data access and models are inside. Controllers, endpoints and pages are not.

The new screens got new models, one for each view. The old models stay only while an old screen still needs them.
