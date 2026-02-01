using System.Web;
using System.Web.Mvc;

namespace Iprogs.Matesup.ExchangeProviderAPI
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
