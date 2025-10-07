using MvcCrud_Collection_DB.Models;

namespace MvcCrud_Collection_DB
{
    public class CollectionRepo:IProductRepo
    {
        public static List<Product> products = new List<Product>{
            new Product{Pid=1,PName="Banana",Price=20 },
            new Product{Pid=2,PName="Apple",Price=30} };
        public IEnumerable<Product> GetAll()
        {
        return products;
        }
        public Product Get(int id)
        {
            Product product = products.FirstOrDefault(p=>p.Pid==id);
            return product;
        }
        public bool Update(Product product)
        {
            Product product1 = Get(product.Pid);
            if (product1 != null)
            {
                product1.PName = product.PName;
                product1.Price = product.Price;
                return true;
            }
            return false;
        }

        public bool Delete(int id)
        {
            Product product=Get(id);
            if (product != null)
            {
                products.Remove(product);
                return true;
            }
            return false;
        }
        public void AddProduct(Product product)
        {
            products.Add(product);
        }
    }
}
