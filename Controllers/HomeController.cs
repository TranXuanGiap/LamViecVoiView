using Microsoft.AspNetCore.Mvc;
using RiceCookerDemo.Models;

namespace RiceCookerDemo.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
           
            var products = Product.GetProducts();
            return View(products);
        }

       
        public IActionResult CategoryMenu()
        {
            return PartialView("_CategoryMenu");
        }
    }
}
