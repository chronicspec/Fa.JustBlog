using System.Web.Mvc;
using System.Web.Routing;

namespace IdentitySample
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            // routes.MapRoute(
            //     name: "Posts",
            //     url: "{controller}/{action}/{id}",
            //     defaults: new { controller = "Posts", action = "Index", id = UrlParameter.Optional },
            //     null,
            //     new[] { "FA.JustBlog.Controllers" }
            //);

            routes.MapRoute(
                name: "PostsByCategoryName",
                url: "Categories/{name}",
                defaults: new { controller = "Posts", action = "ByCategoryName" },
                null,
                new[] { "FA.JustBlog.Controllers" }
            );

            routes.MapRoute(
                name: "Posts",
                url: "Posts/{year}/{month}/{title}",
                defaults: new { controller = "Posts", action = "Details" },
                constraints: new { year = @"\d{4}", month = @"\d{2}" },
                new[] { "FA.JustBlog.Controllers" }
            );

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                null,
                new[] { "FA.JustBlog.Controllers" }
            );
        }
    }
}