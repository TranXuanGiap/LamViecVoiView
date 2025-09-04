using Microsoft.AspNetCore.Mvc;
using RiceCookerDemo.Models;

namespace RiceCookerDemo.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Load s?n ph?m m?i nh?t
            var products = Product.GetProducts();
            return View(products);
        }

        // Partial View cho danh m?c
        public IActionResult CategoryMenu()
        {
            return PartialView("_CategoryMenu");
        }
    }
}
