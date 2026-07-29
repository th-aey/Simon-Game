using Microsoft.AspNetCore.Mvc;

namespace Simon_Game.Controllers
{
    public class LandingController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
