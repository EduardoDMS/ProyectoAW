using Microsoft.AspNetCore.Mvc;

namespace ProyectoAW.PWA.Modules.Consultas.Controllers
{
    [Route("Consultas")]
    public class ConsultaController : Controller
    {
        [HttpGet("")]
        public IActionResult Index()
        {
            RouteData.Values["viewModule"] = "Consultas";
            return View();
        }
    }
}
