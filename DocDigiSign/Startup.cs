using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(DocDigiSign.Startup))]
namespace DocDigiSign
{
    public partial class Startup {
        public void Configuration(IAppBuilder app) {
            ConfigureAuth(app);
        }
    }
}
