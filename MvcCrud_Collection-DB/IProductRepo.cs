using MvcCrud_Collection_DB.Models;

namespace MvcCrud_Collection_DB
{
    public interface IProductRepo
    {
        IEnumerable<Product> GetAll();
        Product Get(int id);
        bool Update(Product product);
        bool Delete(int id);
        void AddProduct(Product product);
    }
}
