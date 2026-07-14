using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Reservas.Data;
using Reservas.Models;

namespace Reservas.Controllers
{
    public class ServiciosController : Controller
    {
        private readonly AppDbContext _context;

        public ServiciosController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var servicios = _context.Servicios.ToList();
            return View(servicios);
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Crear(Servicio servicios)
        {
            if (!ModelState.IsValid)
            {
                return View(servicios);
            }

            _context.Servicios.Add(servicios);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

    }
}
