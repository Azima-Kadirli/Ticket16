using Microsoft.AspNetCore.Mvc;

namespace Ticket16.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
