using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProyectoAW.Infraestructure.RP;
using ProyectoAW.Modules.Dashboard.Services;

namespace ProyectoAW.Modules.Dashboard.Controllers
{
    [Route("api/dashboard")]
    [ApiController]
    public class DashboardApiController : ControllerBase
    {
        private readonly IDashboardService _service;

        public DashboardApiController(IDashboardService service)
        {
            _service = service;
        }


        [Authorize]
        [HttpGet("almacenes")]
        public async Task<IActionResult> AlmacenesActivos()
        {
            try
            {
                var datos = await _service.ListarAlmacenesActivosAsync();
                return Ok(new Respuesta
                {
                    Exito = true,
                    Mensaje = "Almacenes obtenidos",
                    Datos = datos
                });
            }
            catch(NegocioException ex)
            {
                return BadRequest(new Respuesta
                {
                    Exito = false,
                    Mensaje = ex.Message,
                });
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.ToString());

                return StatusCode(500, new Respuesta
                {
                    Exito = false,
                    Mensaje = "Error interno en el servidor revisar consola"
                });
            }
        }


        [Authorize]
        [HttpGet("almacenes/{idAlmacen:int}/detalle")]
        public async Task<IActionResult> DetalleAlmacen(int idAlmacen)
        {
            try
            {
                var datos = await _service.ObtenerDetalleAlmacenAsync(idAlmacen);
                return Ok(new Respuesta
                {
                    Exito = true,
                    Mensaje = "Obteniste el detalle del almacen",
                    Datos = datos
                });
            }
            catch (NegocioException ex)
            {
                return BadRequest(new Respuesta
                {
                    Exito = false,
                    Mensaje = ex.Message
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());

                return StatusCode(500, new Respuesta
                {
                    Exito = false,
                    Mensaje = "error interno del servidor"
                });
            }
        }


        [Authorize]
        [HttpGet("guias-estancadas")]
        public async Task<IActionResult> GuiasEstancadas([FromQuery] int horas = 4)
        {
            try
            {
                horas = Math.Clamp(horas, 1, 72);
                var datos = await _service.ObtenerGuiasEstancadasAsync(horas);
                return Ok(new Respuesta
                {
                    Exito = true,
                    Mensaje = "Todo salio bien",
                    Datos = datos
                });
            }
            catch(NegocioException ex)
            {
                return BadRequest(new Respuesta
                {
                    Exito = false,
                    Mensaje = ex.Message
                });
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.ToString());

                return StatusCode(500, new Respuesta
                {
                    Exito = false,
                    Mensaje = "Error inesperado"
                });
            }
        }


        [Authorize]
        [HttpGet("movimientos-por-dia")]
        public async Task<IActionResult> MovimientosPordia([FromQuery] int dias = 7, [FromQuery] int? idAlmacen = null)
        {
            try
            {
                dias = Math.Clamp(dias, 1, 90);
                var datos = await _service.ObtenerMovimientosPorDiaAsync(dias, idAlmacen);
                return Ok(new Respuesta
                {
                    Exito = true,
                    Mensaje = "Movimientos por dia obtenidos correctamente",
                    Datos = datos
                });
            }
            catch(NegocioException ex)
            {
                return BadRequest(new Respuesta
                {
                    Exito = false,
                    Mensaje = ex.Message
                });
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return StatusCode(500, new Respuesta
                {
                    Exito = false,
                    Mensaje = "ERROR INTERNO DEL SERVIDOR , contactese con dms"
                });
            }
        }


        [Authorize]
        [HttpGet("almacenes/{idAlmacen:int}/guias")]
        public async Task<IActionResult> GuiasPorAlmacen(int idAlmacen, [FromQuery] int top = 10)
        {
            try
            {
                top = Math.Clamp(top, 1, 50);
                var datos = await _service.ObtenerGuiasAlmacenAsync(idAlmacen, top);
                return Ok(new Respuesta
                {
                    Exito = true,
                    Mensaje = "Guías del almacén obtenidas",
                    Datos = datos
                });
            }
            catch (NegocioException ex)
            {
                return BadRequest(new Respuesta { Exito = false, Mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return StatusCode(500, new Respuesta
                {
                    Exito = false,
                    Mensaje = "Error interno del servidor"
                });
            }
        }

        [Authorize]
        [HttpGet("guias-vencidas")]
        public async Task<IActionResult> ListarGuiasPasadas()
        {
            try
            {
                var datos = await _service.ListarUltimas10GuiasExcedidas();
                return Ok(new Respuesta
                {
                    Exito = true,
                    Mensaje = "Se listaron las guias vencidas",
                    Datos = datos
                });
            }
            catch (NegocioException ex)
            {
                return BadRequest(new Respuesta
                {
                    Exito = false,
                    Mensaje = ex.Message
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return StatusCode(500, new Respuesta
                {
                    Exito = false,
                    Mensaje = "Error interno del servidor"
                });
            }
        }
    }
}
