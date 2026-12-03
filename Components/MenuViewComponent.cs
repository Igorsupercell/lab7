using lab7_1.Models;
using Microsoft.AspNetCore.Mvc;

namespace lab7_1.Components
{
    public class MenuViewComponent : ViewComponent
    {
        // Исходные данные главного меню
        private List<MenuItem> _menuItems = new List<MenuItem>
        {
            new MenuItem { Controller = "Home", Action = "Index", Text = "Lab 2" },
            new MenuItem { Controller = "Product", Action = "Index", Text = "Каталог" },
            new MenuItem { IsPage = true, Area = "Admin", Page = "/Index", Text = "Администрирование" }
        };

        public IViewComponentResult Invoke()
        {
            // Текущие значения сегментов маршрута
            var controller = ViewContext.RouteData.Values["controller"];
            var page = ViewContext.RouteData.Values["page"];
            var area = ViewContext.RouteData.Values["area"];

            foreach (var item in _menuItems)
            {
                // Совпадает ли имя контроллера?
                var matchController = controller?.Equals(item.Controller) ?? false;
                // Совпадает ли имя области?
                var matchArea = area?.Equals(item.Area) ?? false;

                // Если есть совпадение, пункт становится активным
                if (matchController || matchArea)
                {
                    item.Active = "active";
                }
            }
            return View(_menuItems);
        }
    }
}