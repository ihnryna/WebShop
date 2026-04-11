using Microsoft.AspNetCore.Mvc;
using WebShop.Models;
using WebShop.Services;

namespace WebShop.Controllers
{
    public class OrderController : Controller
    {
        private readonly IProductService _service;

        public OrderController(IProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Buy(int id)
        {
            var product = _service.GetById(id);
            return View(product);
        }

        [HttpPost]
        public IActionResult Buy(int productId, string name, string address, string phoneNumber)
        {
            var product = _service.GetById(productId);

            var order = new Order
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Price = product.Price,
                CustomerName = name,
                Address = address,
                PhoneNumber = phoneNumber
            };

            return View("Success", order);
        }
    }
}