using System.Web;
using System.Web.Optimization;

namespace Iprogs.Matesup.ExchangeProviderAPI
{
    public class BundleConfig
    {
        // For more information on bundling, visit https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at https://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js",
                      "~/Scripts/bootbox.js"));

            bundles.Add(new ScriptBundle("~/bundles/angularjs").Include(
                        "~/Scripts/angular.js",
                        "~/Scripts/angular-route.js"));

            bundles.Add(new ScriptBundle("~/bundles/appScripts").Include(
                        "~/Scripts/angular.js",
                        "~/Scripts/angular-route.js",
                        "~/Scripts/ngprogress.js",
                        "~/Scripts/angular-sanitize.js",
                        "~/Scripts/ng-infinite-scroll.min.js",
                        "~/Scripts/AppScripts/ArenaController.js",
                        "~/Scripts/AppScripts/MyChatsController.js",
                        "~/Scripts/AppScripts/ChatRoomController.js",
                        "~/Scripts/AppScripts/LockerController.js",
                        "~/Scripts/AppScripts/MyRoomsController.js",
                        "~/Scripts/AppScripts/SearchController.js",
                        "~/Scripts/AppScripts/app.js"));

            bundles.Add(new ScriptBundle("~/bundles/material-kit").Include(
                      "~/Scripts/material-kit/core/popper.min.js",
                      "~/Scripts/material-kit/core/bootstrap-material-design.min.js",
                      "~/Scripts/material-kit/plugins/moment.min.js",
                      "~/Scripts/material-kit/plugins/bootstrap-datetimepicker.js",
                      "~/Scripts/material-kit/plugins/nouislider.min.js",
                      "~/Scripts/material-kit/plugins/jquery.sharrre.js",
                      "~/Scripts/material-kit/material-kit.js"));

            //bundles.Add(new StyleBundle("~/Content/material-kit").Include(
            //            "~/Content/material-kit/material-kit.min.css"));

            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/bootstrap.css",
                      "~/Content/material-kit/material-kit.css",
                      "~/Content/ngProgress.css",
                      "~/Content/flag-icon.css",
                      "~/Content/site.css"));

            BundleTable.EnableOptimizations = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EnableOptimizations"].ToString());
        }
    }
}
