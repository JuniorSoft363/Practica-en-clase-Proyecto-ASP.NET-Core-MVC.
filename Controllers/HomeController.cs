using Microsoft.AspNetCore.Mvc;

namespace MiPrimerMVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Redirige directamente al listado de productos
            return RedirectToAction("Index", "Producto");
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
