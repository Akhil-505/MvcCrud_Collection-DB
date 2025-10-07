using Microsoft.AspNetCore.Mvc;
using MvcCrud_Collection_DB.Models;

namespace MvcCrud_Collection_DB.Controllers
{
    public class ProductController : Controller
    {
        IProductRepo _MyRep;
        public ProductController(IProductRepo MyRep)
        {
            _MyRep = MyRep;
        }

        public IActionResult ShowAll()
        {
            IEnumerable<Product> products = _MyRep.GetAll();
            return View(products);
        }
        [HttpGet]
        public IActionResult Get() {
            return View();
                }
        [HttpPost]
        public IActionResult Get(int id)
        {
            Product product = _MyRep.Get(id);
            if (product == null)
            {
                return Content("Product Not Found");
            }
            return View(product);
        }
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(Product product)
        {
            _MyRep.AddProduct(product);
            return View(product);
        }
        [HttpGet]
        public IActionResult Delete()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            bool found = _MyRep.Delete(id);
            if (!found)
            {
                return Content("Product Not Found");
            }
            return View(found);
        }
        [HttpGet]
        public IActionResult Update()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Update(Product product)
        {
            bool found = _MyRep.Update(product);
            if (!found)
            {
                return Content("Product Not Found");
            }
            return View(found);
        }

        }
}
