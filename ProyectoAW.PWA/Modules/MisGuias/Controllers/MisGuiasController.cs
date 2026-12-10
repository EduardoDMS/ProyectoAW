using Microsoft.AspNetCore.Mvc;

namespace ProyectoAW.PWA.Modules.MisGuias.Controllers
{
    [Route("MisGuias")]

    public class MisGuiasController : Controller
    {
        [HttpGet("")]
        public IActionResult Index()
        {
            RouteData.Values["viewModule"] = "MisGuias";
            return View();
        }
    }
}
