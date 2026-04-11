using Microsoft.AspNetCore.Mvc;

namespace WebShop.Controllers
{
    public class AdminPageController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}