using KmbioMVC.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KmbioMVC.Controllers
{
    public class ConvertibilidadController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ConvertibilidadController(ApplicationDbContext context)
        {
            _context = context;
        }

        //Get Convertibilidades
        public async Task<IActionResult> Index()
        {

            var convertibilidades = await _context.Convertibilidades
                .Select(
                c => new
                    {
                        c.Id,
                        c.MonedaOrigen,
                        c.MonedaDestino,
                        c.Tasa,
                        c.FechaActualizacion
                    }
                ).ToListAsync();


            return View(convertibilidades);
        }
    }
}
