using System.Web.Mvc;
using System.Web.Routing;

public class RouteConfig
{
    public static void RegisterRoutes(RouteCollection routes)
    {
        routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

        // ---- ROUTE ADMIN ----
        routes.MapRoute(
            name: "Admin",
            url: "admin/{action}/{id}",
            defaults: new { controller = "Admin", action = "Login", id = UrlParameter.Optional }
        );

        // ---- ROUTE NORMAL ----
        routes.MapRoute(
            name: "Default",
            url: "{controller}/{action}/{id}",
            defaults: new { controller = "TrangChu", action = "Index", id = UrlParameter.Optional }
        );
    }
}
