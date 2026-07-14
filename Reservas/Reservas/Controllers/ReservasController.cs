using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Reservas.Data;
using Reservas.Models;

namespace Reservas.Controllers
{
    public class ReservasController : Controller
    {
        private readonly AppDbContext _context;

        public ReservasController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var reservas = _context.Reservas
                .Include(r => r.Usuario)
                .Include(r => r.Servicio)
                .ToList();
            return View(reservas);
        }

        public IActionResult Crear()
        {
            var viewModel = new ViewModels.ReservaViewModel
            {
                Usuarios = _context.Usuarios.ToList(),
                Servicios = _context.Servicios.ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Crear(ViewModels.ReservaViewModel viewModel)
        {
            var reserva = viewModel.Reserva;

            var reservaExiste = _context.Reservas.FirstOrDefault(r =>
                r.ServicioId == reserva.ServicioId &&
                r.Fecha == reserva.Fecha &&
                r.Hora == reserva.Hora &&
                r.Estado == "Confirmada");

            if (reservaExiste != null)
            {
                ModelState.AddModelError("", "Este horario ya se encuentra reservado");

                viewModel.Usuarios = _context.Usuarios.ToList();
                viewModel.Servicios = _context.Servicios.ToList();

                return View(viewModel);
            }

            reserva.Estado = "Confirmada";

            _context.Reservas.Add(reserva);
            _context.SaveChanges();

            return RedirectToAction("Confirmacion", new { id = reserva.Id });
        }

        public IActionResult Confirmacion(int id)
        {
            var reserva = _context.Reservas
                .Include(r => r.Usuario)
                .Include(r => r.Servicio)
                .FirstOrDefault(r => r.Id == id);
            if (reserva == null)
            {
                return NotFound();
            }
            return View(reserva);
        }

        public IActionResult Cancelar(int id)
        {
            var reserva = _context.Reservas.FirstOrDefault(r => r.Id == id);
            if (reserva == null)
            {
                return NotFound();
            }
            reserva.Estado = "Cancelada";
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
