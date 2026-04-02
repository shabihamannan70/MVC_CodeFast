using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(work_01_MD.Startup))]
namespace work_01_MD
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
