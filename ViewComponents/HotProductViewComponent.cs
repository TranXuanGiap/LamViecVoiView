using Microsoft.AspNetCore.Mvc;
using RiceCookerDemo.Models;

namespace RiceCookerDemo.ViewComponents
{
    public class HotProductViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var hot = Product.GetProducts().Take(2);
            return View(hot);
        }
    }
}
