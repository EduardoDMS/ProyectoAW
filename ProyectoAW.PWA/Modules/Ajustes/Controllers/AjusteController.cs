using Microsoft.AspNetCore.Mvc;

namespace ProyectoAW.PWA.Modules.Ajustes.Controllers
{
    [Route("Ajustes")]
    public class AjusteController : Controller
    {
        [HttpGet("")]
        public IActionResult Index()
        {
            RouteData.Values["viewModule"] = "Ajustes";
            return View();
        }
    }
}
