using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FDE1.App_Start
{
    using System.Reflection;
    using System.Web.Http;
    using Autofac;
    using Autofac.Integration.WebApi;
  
    namespace FDE1
    {
        public static class AutofacConfig
        {
            public static void Initialize(System.Web.Http.HttpConfiguration config)
            {
                var builder = new ContainerBuilder();

                // Register API controllers
                builder.RegisterApiControllers(Assembly.GetExecutingAssembly());

                // Register services and repositories
                builder.RegisterType<PerformanceService>().As<IPerformanceService>().InstancePerRequest();
                builder.RegisterType<PerformanceRepository>().As<IPerformanceRepository>().SingleInstance();

                var container = builder.Build();

                config.DependencyResolver = new AutofacWebApiDependencyResolver(container);
            }
        }
    }
}