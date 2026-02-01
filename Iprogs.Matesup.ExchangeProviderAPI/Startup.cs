using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Iprogs.Matesup.ExchangeProviderAPI.Startup))]
namespace Iprogs.Matesup.ExchangeProviderAPI
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
