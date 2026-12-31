# 8. One UI

Planners sit at a computer, and mechanics stand next to a car with a tablet. They need the same data.

- **The pages are written once, in Blazor.** [Two small applications](Hosts.cs) start them: WebAssembly in the browser and .NET MAUI on phones and tablets.
- **Why Blazor:** the whole system was already in C#, so the pages use the same models as the API and nothing is written twice.
- **Only the camera is different.** The page knows about [`ICamera`](ICamera.cs), and [one place](WorkshopUi.cs) decides whether that is [the phone](DeviceCamera.cs) or [the browser](BrowserCamera.cs).
