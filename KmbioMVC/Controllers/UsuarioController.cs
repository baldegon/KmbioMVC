using Microsoft.AspNetCore.Mvc;
using KmbioMVC.Data;
using KmbioMVC.Models;


namespace KmbioMVC.Controllers
{
    public class UsuarioController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
