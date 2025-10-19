using System.Web.Mvc;
using System.Web.Routing;

namespace HRMS
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
             routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
             routes.IgnoreRoute("{resource}.aspx/{*pathInfo}");
            
            routes.MapRoute("Default", "{controller}/{action}/{id}", 
                new { controller = "Login", action = "Index", id = UrlParameter.Optional }, 
                new string[] { "HRMS.Controllers" }
            );
        }
    }
}
