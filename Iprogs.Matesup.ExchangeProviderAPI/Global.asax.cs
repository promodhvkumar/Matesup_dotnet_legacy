using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace Iprogs.Matesup.ExchangeProviderAPI
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            AutoMapperConfiguration.Configure();
            JsonValueProviderConfig.Config(ValueProviderFactories.Factories);
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            try
            {
                //var error = Server.GetLastError();

                //LogService.WriteErrorLog("Global", error);

                ////Response.Redirect("/Error.html");

                //Response.ClearContent();
                //Response.ContentType = "text/html";
                //Response.Write(@"Application Error Occurred. <a href=""https://matesup.com/home/index"">Click here</a> to continue.");
                //Response.End();
            }
            catch (Exception ex)
            {
                
            }
        }
    }
}