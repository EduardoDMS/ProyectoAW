using Microsoft.AspNetCore.Mvc;

namespace ProyectoAW.PWA.Modules.Despacho.Controllers
{
    [Route("Despacho")]
    public class DespachoController : Controller
    {
        [HttpGet("")]
        public IActionResult Index()
        {
            RouteData.Values["viewModule"] = "Recepcion";
            return View();
        }
    }
}
