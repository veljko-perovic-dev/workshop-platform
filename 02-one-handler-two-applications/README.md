# 2. One handler, two applications

The old application created everything with `new`, so there was no place where new code could come in.

I added the dependency injection from modern .NET to it. Now [an MVC 5 controller](PlanningController.cs) and [a .NET 8 endpoint](PlanningEndpoints.cs) ask for [the same handler](GetWorkshopPlanningHandler.cs), and they can't show different numbers for the same car.

- [`LegacyStartup`](LegacyStartup.cs) registers the handlers with the same methods that the new API uses.
- [`LegacyDependencyResolver`](LegacyDependencyResolver.cs) makes one scope per request. MVC 5 doesn't know about scopes, and without that a `DbContext` would live as long as the application.

One handler does one thing, so I could move, check and release them one at a time.
