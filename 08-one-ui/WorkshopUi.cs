using Microsoft.Extensions.DependencyInjection;

namespace Workshop.UI;

public static class WorkshopUi
{
    /// <summary>
    /// Everything the pages need. Both applications call this, and it is the only place that knows where they run.
    /// </summary>
    public static IServiceCollection AddWorkshopUi(this IServiceCollection services, Uri apiUrl)
    {
        services.AddScoped<ITokenProvider, TokenProvider>();

        services.AddHttpClient<ILoanCarApiClient, LoanCarApiClient>(http => http.BaseAddress = apiUrl);
        services.AddHttpClient<IPlanningApiClient, PlanningApiClient>(http => http.BaseAddress = apiUrl);

        if (OperatingSystem.IsBrowser())
        {
            services.AddScoped<ICamera, BrowserCamera>();
        }
        else
        {
            services.AddScoped<ICamera, DeviceCamera>();
        }

        return services;
    }
}
