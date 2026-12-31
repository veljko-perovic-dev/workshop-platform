using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Workshop.Core;

namespace Workshop.Legacy
{
    public class MvcApplication : HttpApplication
    {
        protected void Application_Start()
        {
            var services = new ServiceCollection();

            services.AddDbContext<WorkshopDbContext>(options =>
                options.UseSqlServer(ConfigurationManager.ConnectionStrings["Workshop"].ConnectionString));

            // The new API calls the same two methods, so a new handler is available in both applications.
            services.AddHandlers();
            services.AddRepositories();

            // MVC 5 creates controllers by itself. They have to be registered to get handlers in the constructor.
            var controllers = typeof(MvcApplication).Assembly.GetTypes()
                .Where(type => typeof(Controller).IsAssignableFrom(type) && !type.IsAbstract);

            foreach (var controller in controllers)
            {
                services.AddTransient(controller);
            }

            DependencyResolver.SetResolver(new LegacyDependencyResolver(services.BuildServiceProvider()));
        }

        protected void Application_EndRequest()
        {
            LegacyDependencyResolver.EndRequest();
        }
    }
}
