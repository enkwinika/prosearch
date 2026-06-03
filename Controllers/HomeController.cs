using System.Web.Mvc;

namespace CareerHub.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }

        [HttpGet]
        public ActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async System.Threading.Tasks.Task<ActionResult> Contact(string name, string email, string subject, string message)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(subject) || string.IsNullOrEmpty(message))
            {
                TempData["Error"] = "All fields are required.";
                return View();
            }

            try
            {
                await Services.EmailService.SendContactFormEmailAsync(name.Trim(), email.Trim(), subject.Trim(), message.Trim());
                TempData["Success"] = "Thank you! Your message has been sent to the admin successfully.";
                return RedirectToAction("Index");
            }
            catch (System.Exception)
            {
                TempData["Error"] = "Could not send your message right now. Please try again later.";
                return View();
            }
        }

        public ActionResult Privacy()
        {
            return View();
        }

        public ActionResult Terms()
        {
            return View();
        }
    }
}
