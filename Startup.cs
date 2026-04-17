using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(WebMarket.Startup))]
namespace WebMarket
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
