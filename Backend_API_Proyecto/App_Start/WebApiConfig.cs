
using Backend_API_Proyecto.Filters;
using Backend_API_Proyecto.Handlers;
using Backend_API_Proyecto.Security;
using System.Web.Http;
using System.Web.Http.ExceptionHandling;

namespace Backend_API_Proyecto
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            config.Filters.Add(new ValidateModelStateFilter());
            config.MessageHandlers.Add(new ResponseWrappingHandler());

            // Configuración y servicios de API web
            //var cors = new EnableCorsAttribute(ConfigurationManager.AppSettings["enable.cors.origins"], ConfigurationManager.AppSettings["enable.cors.headers"], ConfigurationManager.AppSettings["enable.cors.methods"]);
            //config.EnableCors(cors);

            config.EnableCors();

            // Rutas de API web
            config.MapHttpAttributeRoutes();
            config.MessageHandlers.Add(new TokenValidationHandler());
            config.Services.Add(typeof(IExceptionLogger), new TraceExceptionLogger());
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }
    }
}

