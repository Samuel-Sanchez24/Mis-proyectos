using Microsoft.AspNetCore.Mvc;

namespace Cronometro.Controllers
{
    public class CronometroController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}
