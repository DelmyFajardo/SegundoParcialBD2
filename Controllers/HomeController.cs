using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TallerMecanico.Models;


namespace TallerMecanico.Web.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Redirigir a la página de reportes por defecto
            return RedirectToAction("Index", "Reportes");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}