using Microsoft.AspNetCore.Mvc;

namespace lab7_1.Components
{
    public class CartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}