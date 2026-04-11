using Microsoft.AspNetCore.Mvc;
using WebShop.Models;
using WebShop.Services;

namespace WebShop.Controllers
{
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly IProductService _service;

        public AdminController(IProductService service)
        {
            _service = service;
        }

        [HttpPost("add")]
        public IActionResult Add(Product product)
        {
            _service.Add(product);
            return Ok();
        }

        [HttpPut("update/{id}")]
        public IActionResult Update(int id, Product product)
        {
            var existing = _service.GetById(id);
            if (existing == null) return NotFound();

            existing.Name = product.Name;
            existing.Description = product.Description;
            existing.Price = product.Price;

            _service.Update(existing);
            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _service.Delete(id);
            return Ok();
        }
    }
}
