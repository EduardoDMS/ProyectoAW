using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace ProyectoAW.PWA.Modules.Seguridad.Security_Sesion.Controllers
{
    public class AuthController : Controller
    {
        [AllowAnonymous]
        [HttpGet("/Auth/Login")]
        public IActionResult Login()
        {
            if(User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View();
        }

        [AllowAnonymous]
        [HttpGet("/Auth/AccessDenied")]
        public IActionResult AccessDenied() => Content("Acceso denegado.");
    }
}
