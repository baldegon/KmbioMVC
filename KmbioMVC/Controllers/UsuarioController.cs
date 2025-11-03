using Microsoft.AspNetCore.Mvc;
using KmbioMVC.Data;
using KmbioMVC.Models;


namespace KmbioMVC.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly ApplicationDbContext _context;
        public UsuarioController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
