using Microsoft.AspNetCore.Mvc;

namespace Kaira.WebUI.Controllers
{
    public class CollectionController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
