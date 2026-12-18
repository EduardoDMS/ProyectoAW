using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Cors;
using ProyectoAW.Modules.Maestros.Ubicaciones.DTOs.Requests;
using ProyectoAW.Modules.Maestros.Ubicaciones.Services;
using ProyectoAW.Infraestructure.RP;

using Microsoft.AspNetCore.Authorization;

namespace ProyectoAW.Modules.Maestros.Ubicaciones.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    // [EnableCors("PwaRead")]
    public class UbicacionApiController : ControllerBase
    {
        private readonly IUbicacionService _service;

        public UbicacionApiController(IUbicacionService service)
        {
            _service = service;
        }

        //[Authorize(Policy = "Stocks.Ver")]
        [AllowAnonymous]
        [HttpGet("{codigo}/stock")]
        public async Task<IActionResult> ObtenerStockPorCodigoUbicacion(string codigo)
        {
            try
            {
                var ubicacion = await _service.ObtenerDisponibilidadPorCodigoAsync(codigo);

                if (ubicacion is null)
                    return NotFound(new Respuesta
                    {
                        Exito = false,
                        Mensaje = $"No se encontró una ubicación con código {codigo}."
                    });

                return Ok(new Respuesta
                {
                    Exito = true,
                    Mensaje = "Stock de la ubicación obtenido correctamente.",
                    Datos = ubicacion
                });
            }
            catch (NegocioException ex)
            {
                return BadRequest(new Respuesta { Exito = false, Mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return StatusCode(StatusCodes.Status500InternalServerError, new Respuesta
                {
                    Exito = false,
                    Mensaje = "Ocurrió un error inesperado."
                });
            }
        }
       
        
        [Authorize(Policy = "Ubicaciones.Ver")]
        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            try
            {
                var ubicaciones = await _service.ObtenerUbicacionesAsync();
                return Ok(new Respuesta
                {
                    Mensaje = "Ubicaciones obtenidas exitosamente.",
                    Exito = true,
                    Datos = ubicaciones
                });
            }
            catch (NegocioException ex)
            {
                return BadRequest(new Respuesta
                {
                    Mensaje = ex.Message,
                    Exito = false
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());

                return StatusCode(StatusCodes.Status500InternalServerError, new Respuesta
                {
                    Mensaje = "Ocurrió un error inesperado.",
                    Exito = false
                });
            }
        }


        [Authorize(Policy = "Ubicaciones.Ver")]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            try
            {
                var ubicacion = await _service.ObtenerUbicacionPorIdAsync(id);
                return Ok(new Respuesta
                {
                    Mensaje = "Ubicación obtenida exitosamente.",
                    Exito = true,
                    Datos = ubicacion
                });
            }
            catch (NegocioException ex)
            {
                return BadRequest(new Respuesta
                {
                    Mensaje = ex.Message,
                    Exito = false
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());

                return StatusCode(500, new Respuesta
                {
                    Mensaje = "Ocurrió un error inesperado.",
                    Exito = false
                });
            }
        }


        [AllowAnonymous]
        [HttpGet("comprobar-ubicacion/{codUbicacion}/almacen/{idAlmacen}")]
        public async Task<IActionResult> ComprobarUbicacionPerteneceAlmacen(string codUbicacion, int idAlmacen)
        {
            try
            {
                var ubicacion = await _service.ComprobarUbicacionPerteneceAlmacenAsync(codUbicacion, idAlmacen);
                
                if(ubicacion == null)
                {
                    return Ok(new Respuesta
                    {
                        Exito = false,
                        Mensaje = $"La ubicación con código {codUbicacion} no pertenece al almacén con ID {idAlmacen}"
                    });
                }

                return Ok(new Respuesta
                {
                    Mensaje = "Ubicación verificada exitosamente.",
                    Exito = true,
                    Datos = ubicacion
                });
            }
            catch (NegocioException ex)
            {
                return BadRequest(new Respuesta
                {
                    Mensaje = ex.Message,
                    Exito = false
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());

                return StatusCode(500, new Respuesta
                {
                    Mensaje = "Ocurrió un error inesperado.",
                    Exito = false
                });
            }
        }


        [Authorize(Policy = "Ubicaciones.Crear")]
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearUbicacionDto request)
        {
            try
            {
                var ubicacion = await _service.CrearUbicacionAsync(request);
                return CreatedAtAction(
                                    nameof(ObtenerPorId),
                                    new { id = ubicacion.IdUbicacion },
                                    new Respuesta
                                    {
                                        Mensaje = "Ubicación creada exitosamente.",
                                        Exito = true,
                                        Datos = ubicacion
                                    });
            }
            catch (NegocioException ex)
            {
                return BadRequest(new Respuesta
                {
                    Mensaje = ex.Message,
                    Exito = false
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());

                return StatusCode(500, new Respuesta
                {
                    Mensaje = "Ocurrió un error inesperado.",
                    Exito = false
                });
            }
        }


        [Authorize(Policy = "Ubicaciones.Actualizar")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarUbicacionDto request)
        {
            try
            {
                var resultado = await _service.ActualizarAsync(id, request);
                if (!resultado)
                    throw new NegocioException($"No se pudo actualizar la ubicación con ID {id}");

                return Ok(new Respuesta
                {
                    Mensaje = "Ubicación actualizada exitosamente.",
                    Exito = true
                });
            }
            catch (NegocioException ex)
            {
                return BadRequest(new Respuesta
                {
                    Mensaje = ex.Message,
                    Exito = false
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());

                return StatusCode(StatusCodes.Status500InternalServerError, new Respuesta
                {
                    Mensaje = "Ocurrió un error inesperado.",
                    Exito = false
                });
            }
        }


        [Authorize(Policy = "Ubicaciones.Actualizar")]
        [HttpPatch("{id:int}/estado")]
        public async Task<IActionResult> CambiarEstado(int id, [FromQuery] bool activo)
        {
            try
            {
                var resultado = await _service.CambiarEstadoAsync(id, activo);
                if (!resultado)
                    throw new NegocioException($"No se pudo cambiar el estado de la ubicación con ID {id}");

                return Ok(new Respuesta
                {
                    Mensaje = "Estado de la ubicación cambiado exitosamente.",
                    Exito = true
                });
            }
            catch (NegocioException ex)
            {
                return BadRequest(new Respuesta
                {
                    Mensaje = ex.Message,
                    Exito = false
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());

                return StatusCode(StatusCodes.Status500InternalServerError, new Respuesta
                {
                    Mensaje = "Ocurrió un error inesperado.",
                    Exito = false
                });
            }

        }


        [Authorize(Policy = "Ubicaciones.Eliminar")]
        [HttpDelete]
        public async Task<IActionResult> Eliminar(int idUbicaciones)
        {
            try
            {
                await _service.EliminarAsync(idUbicaciones);
                return Ok(new Respuesta
                {
                    Exito = true,
                    Mensaje = "Se elimino la ubicacion correctamente "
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
                    Mensaje = "Error no encontrado, contactese con dms"
                });
            }
        }


    }
}
