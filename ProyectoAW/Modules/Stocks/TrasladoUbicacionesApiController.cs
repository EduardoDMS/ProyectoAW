using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoAW.Infraestructure.RP;
using ProyectoAW.Modules.Stocks.Dtos.Request;
using ProyectoAW.Modules.Stocks.Services;

namespace ProyectoAW.Modules.Stocks.Controllers;

[ApiController]
[Route("api/movimientos-stock/ubicaciones")]
public class TrasladoUbicacionesApiController : ControllerBase
{
    private readonly TrasladoProductoUbicacionService _service;

    public TrasladoUbicacionesApiController(TrasladoProductoUbicacionService service)
    {
        _service = service;
    }

    [Authorize(Policy = "Stocks.Crear")]
    [HttpPost("preparar")]
    public async Task<IActionResult> Preparar([FromBody] PrepararTrasladoUbicacionRequest request)
    {
        try
        {
            return Ok(new Respuesta 
            { 
                Exito = true,
                Mensaje = "Origen preparado correctamente.",
                Datos = await _service.PrepararAsync(request)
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
                Mensaje = "No se pudo preparar el origen." 
            });
        }
    }

    [Authorize(Policy = "Stocks.Crear")]
    [HttpPost("{idSolicitud:guid}/ubicar")]
    public async Task<IActionResult> Ubicar(Guid idSolicitud, [FromBody] UbicarTrasladoRequest request)
    {
        try
        {
            return Ok(new Respuesta 
            { 
                Exito = true,
                Mensaje = "Destino asignado correctamente.",
                Datos = await _service.UbicarAsync(idSolicitud, request)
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
                Mensaje = "No se pudo asignar el destino."
            });
        }
    }

    [Authorize(Policy = "Stocks.Ver")]
    [HttpGet("{idSolicitud:guid}/resumen")]
    public async Task<IActionResult> ObtenerResumen(Guid idSolicitud)
    {
        try
        {
            return Ok(new Respuesta 
            { 
                Exito = true,
                Mensaje = "Resumen obtenido correctamente.",
                Datos = await _service.ObtenerResumenAsync(idSolicitud) 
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
                Mensaje = "No se pudo obtener el resumen." 
            });
        }
    }

    [Authorize(Policy = "Stocks.Actualizar")]
    [HttpPost("{idSolicitud:guid}/finalizar")]
    public async Task<IActionResult> Finalizar(Guid idSolicitud)
    {
        try
        {
            return Ok(new Respuesta 
            { 
                Exito = true,
                Mensaje = "Traslado finalizado correctamente.",
                Datos = await _service.FinalizarAsync(idSolicitud) 
            });
        }
        catch (NegocioException ex)
        { 
            return BadRequest(new Respuesta 
            { 
                Exito = false,
                Mensaje = ex.Message
            })
                ; }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
            return StatusCode(500, new Respuesta 
            { 
                Exito = false,
                Mensaje = "No se pudo finalizar el traslado." 
            });
        }
    }
}
