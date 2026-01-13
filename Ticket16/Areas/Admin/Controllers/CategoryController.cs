using Microsoft.AspNetCore.Mvc;

namespace Ticket16.Areas.Admin.Controllers
{
    public class CategoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
