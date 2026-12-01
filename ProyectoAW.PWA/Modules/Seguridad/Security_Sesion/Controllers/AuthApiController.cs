using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using ProyectoAW.PWA.Modules.Seguridad.Security_Sesion.Dtos.Response;
using System.IdentityModel.Tokens.Jwt;

namespace ProyectoAW.PWA.Modules.Seguridad.Security_Sesion.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthApiController : ControllerBase
    {
        private const string RolOperador = "Operador";
        private readonly IHttpClientFactory _httpClientFactory;

        public AuthApiController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            var cliente = _httpClientFactory.CreateClient("Backend"); // busca la referencia de HttpClient configurada en Program.cs

            var response = await cliente.PostAsJsonAsync("api/auth/login", loginRequest);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return new ContentResult
                {
                    StatusCode = (int)response.StatusCode,
                    Content = responseBody,
                    ContentType = "application/json"
                };
            }

            using var doc = JsonDocument.Parse(responseBody);
            var tokenJwt = doc.RootElement.GetProperty("token").GetString();

            if (string.IsNullOrEmpty(tokenJwt))
                return StatusCode(StatusCodes.Status502BadGateway,
                    new { mensaje = "El servidor no devolvio el token" });

            var jwt = new JwtSecurityTokenHandler().ReadJwtToken(tokenJwt);

            var roles = jwt.Claims
                        .Where(c => c.Type == "role" || c.Type == ClaimTypes.Role)
                        .Select(c => c.Value)
                        .ToList();

            if(!roles.Contains(RolOperador, StringComparer.OrdinalIgnoreCase))
                return StatusCode(StatusCodes.Status403Forbidden, new { mensaje = "Este usuario no tiene acceso como operador" });

            var claims = new List<Claim> 
            {
                new Claim(ClaimTypes.Name, loginRequest.Username),
                new Claim("JwtToken", tokenJwt)
            };
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                                          new ClaimsPrincipal(identity),
                                          new AuthenticationProperties
                                          {
                                              IsPersistent = false,
                                              ExpiresUtc = jwt.ValidTo
                                          });

            return new ContentResult
            {
                StatusCode = StatusCodes.Status200OK,
                Content = responseBody,          //JsonSerializer.Serialize(new { mensaje = "Login exitoso" }),
                ContentType = "application/json"
            };

        }


        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Ok(new { mensaje = "Logout exitoso" });
        }
    }
}
