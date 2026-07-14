using Calendario.Models;
using Calendario.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CalendarioEventos.Controllers
{
    public class EventosController : Controller
    {
        private readonly DataContext _context;

        public EventosController(DataContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var ahora = DateTime.Now;

            ViewBag.Recordatorios = await _context.Eventos
                .Where(e => e.TieneRecordatorio
                         && e.FechaRecordatorio != null
                         && e.FechaRecordatorio <= ahora)
                .OrderBy(e => e.FechaInicio)
                .ToListAsync();

            return View();
        }

        public async Task<IActionResult> ObtenerEventos()
        {
            var eventos = await _context.Eventos
                .Select(e => new
                {
                    id = e.Id,
                    title = e.Titulo,
                    start = e.FechaInicio,
                    end = e.FechaFin,
                    color = e.Color ?? "#0d6efd",
                    description = e.Descripcion
                })
                .ToListAsync();

            return Json(eventos);
        }

        public IActionResult Create(DateTime? fecha)
        {
            var evento = new Evento();

            if (fecha.HasValue)
            {
                evento.FechaInicio = fecha.Value;
                evento.FechaFin = fecha.Value.AddHours(1);
            }
            else
            {
                evento.FechaInicio = DateTime.Now;
                evento.FechaFin = DateTime.Now.AddHours(1);
            }

            return View(evento);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Evento evento)
        {
            if (evento.FechaFin <= evento.FechaInicio)
            {
                ModelState.AddModelError("FechaFin", "La fecha de fin debe ser mayor que la fecha de inicio.");
            }

            if (evento.TieneRecordatorio && evento.FechaRecordatorio == null)
            {
                ModelState.AddModelError("FechaRecordatorio", "Debe ingresar una fecha de recordatorio.");
            }

            if (ModelState.IsValid)
            {
                _context.Eventos.Add(evento);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(evento);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var evento = await _context.Eventos.FindAsync(id);

            if (evento == null)
            {
                return NotFound();
            }

            return View(evento);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Evento evento)
        {
            if (id != evento.Id)
            {
                return NotFound();
            }

            if (evento.FechaFin <= evento.FechaInicio)
            {
                ModelState.AddModelError("FechaFin", "La fecha de fin debe ser mayor que la fecha de inicio.");
            }

            if (ModelState.IsValid)
            {
                _context.Eventos.Update(evento);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(evento);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var evento = await _context.Eventos.FindAsync(id);

            if (evento == null)
            {
                return NotFound();
            }

            return View(evento);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var evento = await _context.Eventos.FindAsync(id);

            if (evento != null)
            {
                _context.Eventos.Remove(evento);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}