using Microsoft.AspNetCore.Mvc;

namespace ProyectoAW.PWA.Modules.Despacho.Controllers
{
    [Route("Despacho")]
    public class DespachoController : Controller
    {
        [HttpGet("")]
        public IActionResult Index()
        {
            RouteData.Values["viewModule"] = "Despacho";
            return View();
        }

        [HttpGet("Detalle")]
        public IActionResult Detalle(int id)
        {
            RouteData.Values["viewModule"] = "Despacho";
            return View();
        }

        [HttpGet("Operacion")]
        public IActionResult Operacion(int id)
        {
            RouteData.Values["viewModule"] = "Despacho";
            return View();
        }
    }
}
