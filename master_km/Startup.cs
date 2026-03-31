using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(master_km.Startup))]
namespace master_km
{
    public partial class Startup {
        public void Configuration(IAppBuilder app) {
            ConfigureAuth(app);
        }
    }
}
