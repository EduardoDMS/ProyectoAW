using Microsoft.AspNetCore.Mvc;

namespace ProyectoAW.Modules.Stocks.Controllers
{
    [Route("Stocks")]
    public class StockController : Controller
    {
        [HttpGet("Existencias")]
        public IActionResult Existencias()
        {
            RouteData.Values["viewModule"] = "Stocks";
            return View();
        }

        [HttpGet("Movimientos")]
        public IActionResult Movimientos()
        {
            RouteData.Values["viewModule"] = "Stocks";
            return View();
        }
    }
}
