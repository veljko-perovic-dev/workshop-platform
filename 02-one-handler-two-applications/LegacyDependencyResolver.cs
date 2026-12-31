using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace Workshop.Legacy
{
    /// <summary>
    /// Connects MVC 5, which is older than this container, to the container from modern .NET.
    /// </summary>
    public class LegacyDependencyResolver : IDependencyResolver
    {
        private const string ScopeKey = "RequestScope";

        private readonly IServiceProvider _root;

        public LegacyDependencyResolver(IServiceProvider root)
        {
            _root = root;
        }

        // Null is a normal answer here. MVC then uses its own default.
        public object GetService(Type serviceType) => RequestServices.GetService(serviceType);

        public IEnumerable<object> GetServices(Type serviceType) => RequestServices.GetServices(serviceType);

        // ASP.NET Core makes one scope for each request. Here I do it, so a DbContext lives as long as its request.
        private IServiceProvider RequestServices
        {
            get
            {
                var items = HttpContext.Current?.Items;
                if (items == null)
                {
                    return _root;
                }

                if (!(items[ScopeKey] is IServiceScope scope))
                {
                    scope = _root.CreateScope();
                    items[ScopeKey] = scope;
                }

                return scope.ServiceProvider;
            }
        }

        public static void EndRequest()
        {
            (HttpContext.Current.Items[ScopeKey] as IServiceScope)?.Dispose();
        }
    }
}
