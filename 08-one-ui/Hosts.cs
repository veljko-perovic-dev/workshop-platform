// The two applications. Each only starts the same pages, so there is almost nothing in them.

// Browser: Blazor WebAssembly
var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.Services.AddWorkshopUi(new Uri(builder.Configuration["ApiUrl"]!));
await builder.Build().RunAsync();

// Phone, tablet and desktop: .NET MAUI, which shows the same pages in a BlazorWebView
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        builder.Services.AddMauiBlazorWebView();
        builder.Services.AddWorkshopUi(new Uri(builder.Configuration["ApiUrl"]!));
        return builder.Build();
    }
}
