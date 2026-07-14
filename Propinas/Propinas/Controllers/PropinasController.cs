using Microsoft.AspNetCore.Mvc;
using Propinas.Models;

namespace Propinas.Controllers
{
    public class PropinasController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(new PropinaViewModel());
        }

        [HttpPost]
        public IActionResult Index(PropinaViewModel model)
        {
            if (ModelState.IsValid)
            {
                model.ValorPropina = model.MontoCuenta * model.PorcentajePropina / 100;
                model.TotalPagar = model.MontoCuenta + model.ValorPropina;
            }

            return View(model);
        }
    }
}
