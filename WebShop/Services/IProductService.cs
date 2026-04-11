using WebShop.Models;

namespace WebShop.Services
{
    public interface IProductService
    {
        IEnumerable<Product> GetAll();
        Product GetById(int id);
        void Add(Product product);
        void Delete(int id);
        void Update(Product product);
    }
}