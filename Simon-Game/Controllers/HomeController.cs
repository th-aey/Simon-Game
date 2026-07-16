using Microsoft.AspNetCore.Mvc;

namespace Simon_Game.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
