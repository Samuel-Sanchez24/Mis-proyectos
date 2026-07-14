using GestorNotas.Data;
using GestorNotas.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestorNotas.Controllers
{
    public class NotasController : Controller
    {
        private readonly DataContext _context;

        public NotasController(DataContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string buscar, int? categoriaId)
        {
            var notas = _context.Notas
                .Include(n => n.Categoria)
                .AsQueryable();

            if (!string.IsNullOrEmpty(buscar))
            {
                notas = notas.Where(n =>
                    n.Titulo.Contains(buscar) ||
                    n.Contenido.Contains(buscar));
            }

            if (categoriaId.HasValue)
            {
                notas = notas.Where(n => n.CategoriaId == categoriaId.Value);
            }

            ViewBag.Categorias = new SelectList(_context.Categorias, "Id", "Nombre");
            ViewBag.Buscar = buscar;

            return View(await notas.ToListAsync());
        }

        public IActionResult Create()
        {
            ViewBag.Categorias = new SelectList(new[]
            {
                new { Id = 1, Nombre = "Personal" },
                new { Id = 2, Nombre = "Estudio" },
                new { Id = 3, Nombre = "Trabajo" },
                new { Id = 4, Nombre = "Ideas" },
                new { Id = 5, Nombre = "Pendientes" }
            }, "Id", "Nombre");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Nota nota)
        {
            if (ModelState.IsValid)
            {
                nota.FechaCreacion = DateTime.Now;
                _context.Notas.Add(nota);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categorias = new SelectList(_context.Categorias, "Id", "Nombre", nota.CategoriaId);
            return View(nota);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var nota = await _context.Notas.FindAsync(id);

            if (nota == null)
            {
                return NotFound();
            }

            ViewBag.Categorias = new SelectList(_context.Categorias, "Id", "Nombre", nota.CategoriaId);
            return View(nota);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Nota nota)
        {
            if (ModelState.IsValid)
            {
                _context.Notas.Update(nota);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categorias = new SelectList(_context.Categorias, "Id", "Nombre", nota.CategoriaId);
            return View(nota);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var nota = await _context.Notas
                .Include(n => n.Categoria)
                .FirstOrDefaultAsync(n => n.Id == id);

            if (nota == null)
            {
                return NotFound();
            }

            return View(nota);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var nota = await _context.Notas.FindAsync(id);

            if (nota != null)
            {
                _context.Notas.Remove(nota);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}