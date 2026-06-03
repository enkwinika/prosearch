using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Optimization;

namespace CareerHub
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        protected void Session_Start()
        {
            // Send email notification on new visitor session
            System.Threading.Tasks.Task.Run(() => CareerHub.Services.EmailService.SendVisitorNotificationAsync());
        }
    }
}
