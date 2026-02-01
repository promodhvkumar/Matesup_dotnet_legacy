using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace Iprogs.Matesup.ExchangeProviderAPI
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            
            // BotDetect requests must not be routed
            routes.IgnoreRoute("{*botdetect}",
                new { BotDetect = @"(.*)BotDetectCaptcha\.ashx" });

            routes.MapRoute(
                name: "ChatRoom",
                url: "ChatRoom/{name}",
                defaults: new { controller = "ChatRoom", action = "Index", name = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "CR",
                url: "cr/{name}",
                defaults: new { controller = "ChatRoom", action = "Index", name = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
