using Microsoft.EntityFrameworkCore;
using WebShop.Models;
namespace WebShop.Repositories
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetAll();
        Product GetById(int id);
        void Add(Product product);
        void Delete(int id);
        void Update(Product product);

    }
}
