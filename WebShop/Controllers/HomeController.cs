using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebShop.Models;
using WebShop.Services;

namespace WebShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductService _service;


        public HomeController(IProductService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var products = _service.GetAll();
            return View(products);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
