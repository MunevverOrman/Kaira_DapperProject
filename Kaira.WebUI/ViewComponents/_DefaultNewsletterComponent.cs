using Microsoft.AspNetCore.Mvc;

namespace Kaira.WebUI.ViewComponents
{
    public class _DefaultNewsletterComponent: ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
   
}
