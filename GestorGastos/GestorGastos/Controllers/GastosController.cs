using GestorGastos.Data;
using GestorGastos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestorGastos.Controllers
{
    public class GastosController : Controller
    {
        private readonly AppDataContext _context;

        public GastosController(AppDataContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var gastos = await _context.Gastos
                .OrderByDescending(g => g.Fecha)
                .ToListAsync();

            return View(gastos);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(GastosViewModel gasto)
        {
            if (ModelState.IsValid)
            {
                _context.Gastos.Add(gasto);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(gasto);
        }

        public async Task<IActionResult> Resumen()
        {
            var mesActual = DateTime.Now.Month;
            var anioActual = DateTime.Now.Year;

            var gastosDelMes = await _context.Gastos
                .Where(g => g.Fecha.Month == mesActual && g.Fecha.Year == anioActual)
                .ToListAsync();

            var totalMes = gastosDelMes.Sum(g => g.Valor);

            var resumenPorCategoria = gastosDelMes
                .GroupBy(g => g.Categoria)
                .Select(grupo => new
                {
                    Categoria = grupo.Key,
                    Total = grupo.Sum(g => g.Valor)
                })
                .ToList();

            ViewBag.TotalMes = totalMes;
            ViewBag.ResumenPorCategoria = resumenPorCategoria;

            return View("Resumen", gastosDelMes);
        }
    }
}