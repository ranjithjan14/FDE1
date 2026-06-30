using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace FDE1
{
    public static class WebApiConfig
    {
           public static void Register(HttpConfiguration config)
            {
                // Web API routes
                config.MapHttpAttributeRoutes();

                config.Routes.MapHttpRoute(
                    name: "DefaultApi",
                    routeTemplate: "api/{controller}/{id}",
                    defaults: new { id = RouteParameter.Optional }
                );

                // JSON formatter settings (camelCase)
                var json = config.Formatters.JsonFormatter;
                json.SerializerSettings.ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver();
                json.SerializerSettings.DateTimeZoneHandling = Newtonsoft.Json.DateTimeZoneHandling.Utc;
            }
        }
    }

    

