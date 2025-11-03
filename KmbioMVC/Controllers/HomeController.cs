using System.Diagnostics;
using KmbioMVC.Models;
using KmbioMVC.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using KmbioMVC.Models.ViewModels;

namespace KmbioMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var usuarios = await _context.Usuarios
                .Include(u => u.MetodosDePago)
                .Include(u => u.Gastos)
                .Include(u => u.Capitales)
                .Include(u => u.Recomendaciones)
                .ToListAsync();

            var gastos = await _context.Gastos
                .Include(g => g.Categoria)
                .Include(g => g.MetodoDePago)
                .OrderByDescending(g => g.Fecha)
                .Take(5)
                .ToListAsync();

            var capitales = await _context.Capitales
                .OrderByDescending(c => c.LastUpdate)
                .ToListAsync();

            var recomendaciones = await _context.Recomendaciones
                .Include(r => r.Presupuesto)
                .ToListAsync();

            var auditorias = await _context.Auditorias
                .OrderByDescending(a => a.Fecha)
                .Take(5)
                .ToListAsync();

            var viewmodel = new HomeViewModel
            {
                Usuarios = usuarios,
                GastosRecurrentes = gastos,
                Capital = capitales,
                Recomendaciones = recomendaciones,
                Auditorias = auditorias
            };

            return View(viewmodel);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
