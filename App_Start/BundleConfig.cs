using System.Web;
using System.Web.Optimization;

namespace CareerHub
{
    public class BundleConfig
    {
        public static void RegisterBundles(BundleCollection bundles)
        {
            // Bundles are not used; CDNs are used in _Layout.cshtml.
            // Leaving this empty prevents "Directory does not exist" errors on publish 
            // when empty Scripts/Content folders are not copied to the server.
        }
    }
}
