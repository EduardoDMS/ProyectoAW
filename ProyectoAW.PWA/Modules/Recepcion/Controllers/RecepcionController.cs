using Microsoft.AspNetCore.Mvc;

namespace ProyectoAW.PWA.Modules.Recepcion.Controllers
{
    [Route("Recepcion")]
    public class RecepcionController : Controller
    {
        [HttpGet("")]
        public IActionResult Index()
        {
            RouteData.Values["viewModule"] = "Recepcion";
            return View();
        }

        [HttpGet("Detalle")]
        public IActionResult Detalle(int id)
        {
            RouteData.Values["viewModule"] = "Recepcion";
            return View();
        }

        [HttpGet("Operacion")]
        public IActionResult Operacion(int id)
        {
            RouteData.Values["viewModule"] = "Recepcion";
            return View();
        }
    }
}
