using Microsoft.AspNetCore.Mvc;
using ProyectoAW.Infraestructure.RP;
using ProyectoAW.Modules.Stocks.Dtos.Request;
using ProyectoAW.Modules.Stocks.Services;

using Microsoft.AspNetCore.Authorization;

namespace ProyectoAW.Modules.Stocks.Controllers;

[ApiController]
[Route("api/movimientos-stock")]
public class MovimientoStockApiController : ControllerBase
{
    private readonly IMovimientoStockService _service;

    public MovimientoStockApiController(IMovimientoStockService service)
    {
        _service = service;
    }

    // GET: api/movimientos-stock
    [Authorize(Policy = "Stocks.Ver")]
    [HttpGet]//LISTA OS MOVIMINTOS REALIZADOS POR CADA GUIA XDDDD
    public async Task<IActionResult> Listar([FromQuery] int? idGuia, [FromQuery] int? idAlmacen, [FromQuery] int? idOperacion)
    {
        try
        {
            var movimientos = await _service.ListarAsync(
                idGuia, idAlmacen, idOperacion);

            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Listado de movimientos de stock obtenido correctamente.",
                Datos = movimientos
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
        catch
        {
            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudieron consultar los movimientos de stock."
            });
        }
    }

    [Authorize(Policy = "Stocks.Ver")]
    [HttpGet("guias-operador")]
    public async Task<IActionResult> ListarGuiasOperador([FromQuery] int? idEstadoGuia)
    {
        try
        {
            var guias = await _service.ListarGuiasOperadorAsync(idEstadoGuia);

            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Listado de guías del operador obtenido correctamente.",
                Datos = guias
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
        catch
        {
            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudieron consultar las guías del operador."
            });
        }
    }

    // GET: api/movimientos-stock/guias/15
    [Authorize(Policy = "Stocks.Ver")]
    [HttpGet("guias/{idGuia:int}")]
    public async Task<IActionResult> ObtenerMiGuia(int idGuia)
    {
        try
        {
            var guia = await _service.ObtenerMiGuiaAsync(idGuia);

            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Guía obtenida correctamente.",
                Datos = guia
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
        catch
        {
            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudo obtener la guía solicitada."
            });
        }
    }

    [Authorize(Policy = "Stocks.Ver")]
    [HttpGet("guias/{idGuia:int}/productos/por-codigo")]
    public async Task<IActionResult> BuscarProductoRecepcion(int idGuia, [FromQuery] string codigo)
    {
        try
        {
            var producto = await _service.BuscarProductoGuiaAsync(idGuia, codigo);
            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Producto encontrado para la guía.",
                Datos = producto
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
        catch(Exception)
        {
            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudo consultar el producto de la guía."
            });
        }
    }

    [Authorize(Policy = "Stocks.Crear")]
    [HttpPost("guias/{idGuia:int}/preparaciones-salida")]
    public async Task<IActionResult> PrepararProductoSalida(int idGuia, [FromBody] PrepararProductoSalidaRequest request)
    {
        try 
        { 
            return Ok(new Respuesta 
            { 
                Exito = true,
                Mensaje = "Producto preparado correctamente.",
                Datos = await _service.PrepararProductoSalidaAsync(idGuia, request) 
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
        catch(Exception)
        { 
            return StatusCode(500, new Respuesta 
            { 
                Exito = false,
                Mensaje = "No se pudo preparar el producto de salida." 
            }); 
        }
    }

    [Authorize(Policy = "Stocks.Crear")]
    [HttpPost("guias/{idGuia:int}/despachos-salida")]
    public async Task<IActionResult> AsignarDespachoSalida(int idGuia, [FromBody] AsignarDespachoSalidaRequest request)
    {
        try 
        { 
            return Ok(new Respuesta 
            { 
                Exito = true,
                Mensaje = "Cantidad asignada a despacho.",
                Datos = await _service.AsignarDespachoSalidaAsync(idGuia, request) 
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
        catch(Exception) 
        { 
            return StatusCode(500, new Respuesta 
            { 
                Exito = false, 
                Mensaje = "No se pudo asignar la cantidad a despacho." 
            }); 
        }
    }

    [Authorize(Policy = "Stocks.Eliminar")]
    [HttpDelete("guias/{idGuia:int}/despachos-salida/{idAsignacion:int}")]
    public async Task<IActionResult> EliminarAsignacionDespachoSalida(int idGuia, int idAsignacion)
    {
        try
        {
            var deleted = await _service.EliminarAsignacionDespachoSalidaAsync(idGuia, idAsignacion);
            return deleted ? Ok(new Respuesta 
            { 
                Exito = true,
                Mensaje = "Asignación a despacho eliminada.",
                Datos = true 
            }): NotFound(new Respuesta 
            { 
                Exito = false,
                Mensaje = "No se encontró la asignación." 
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
        catch(Exception) 
        {
            return StatusCode(500, new Respuesta 
            {
                Exito = false,
                Mensaje = "No se pudo eliminar la asignación." 
            });
        }
    }

    [Authorize(Policy = "Stocks.Ver")]
    [HttpGet("guias/{idGuia:int}/resumen-salida")]
    public async Task<IActionResult> ObtenerResumenSalida(int idGuia)
    {
        try 
        { 
            return Ok(new Respuesta 
            { 
                Exito = true, 
                Mensaje = "Resumen de salida obtenido.",
                Datos = await _service.ObtenerResumenSalidaAsync(idGuia) 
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
        catch(Exception) 
        { 
            return StatusCode(500, new Respuesta 
            {
                Exito = false,
                Mensaje = "No se pudo obtener el resumen de salida."
            });
        }
    }

    [Authorize(Policy = "Stocks.Crear")]
    [HttpPost("guias/{idGuia:int}/recepciones")]
    public async Task<IActionResult> RegistrarRecepcionProducto(int idGuia, [FromBody] RegistrarRecepcionProductoRequest request)
    {
        try
        {
            var recepcion = await _service.RegistrarRecepcionProductoAsync(idGuia, request);
            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Producto recibido correctamente.",
                Datos = recepcion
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
        catch(Exception)
        {
            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudo registrar la recepción del producto."
            });
        }
    }

    [Authorize(Policy = "Stocks.Eliminar")]
    [HttpDelete("guias/{idGuia:int}/recepciones/{idProducto:int}")]
    public async Task<IActionResult> EliminarRecepcionProducto(int idGuia, int idProducto)
    {
        try
        {
            var eliminada = await _service.EliminarRecepcionProductoAsync(idGuia, idProducto);
            if (!eliminada)
                return NotFound(new Respuesta { Exito = false, Mensaje = "No se encontró la recepción del producto." });

            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "La recepción y sus ubicaciones fueron eliminadas.",
                Datos = true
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
        catch(Exception)
        {
            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudo eliminar la recepción del producto."
            });
        }
    }

    [Authorize(Policy = "Stocks.Crear")]
    [HttpPost("guias/{idGuia:int}/recepciones/{idProducto:int}/ubicaciones")]
    public async Task<IActionResult> UbicarProductoRecepcion(int idGuia, int idProducto, [FromBody] UbicarProductoRecepcionRequest request)
    {
        try
        {
            var recepcion = await _service.UbicarProductoRecepcionAsync(idGuia, idProducto, request);
            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Cantidad ubicada correctamente.",
                Datos = recepcion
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
        catch
        {
            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudo ubicar el producto recibido."
            });
        }
    }

    [Authorize(Policy = "Stocks.Eliminar")]
    [HttpDelete("guias/{idGuia:int}/recepciones/{idProducto:int}/ubicaciones/{idUbicacion:int}")]
    public async Task<IActionResult> EliminarUbicacionRecepcion(int idGuia, int idProducto, int idUbicacion)
    {
        try
        {
            var recepcion = await _service.EliminarUbicacionRecepcionAsync(idGuia, idProducto, idUbicacion);
            if (recepcion is null)
                return NotFound(new Respuesta
                {
                    Exito = false,
                    Mensaje = "No se encontró esa asignación de ubicación para el producto de la guía."
                });

            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "La asignación fue eliminada; la cantidad vuelve a estar disponible para ubicar.",
                Datos = recepcion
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
        catch(Exception)
        {
            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudo eliminar la asignación de ubicación."
            });
        }
    }

    [Authorize(Policy = "Stocks.Ver")]
    [HttpGet("guias/{idGuia:int}/resumen-recepcion")]
    public async Task<IActionResult> ObtenerResumenRecepcion(int idGuia)
    {
        try
        {
            var resumen = await _service.ObtenerResumenRecepcionAsync(idGuia);
            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Resumen de recepción obtenido correctamente.",
                Datos = resumen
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
        catch
        {
            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudo obtener el resumen de recepción."
            });
        }
    }

    // POST: api/movimientos-stock/guias/15/tomar
    [Authorize(Policy = "Stocks.Actualizar")]
    [HttpPost("guias/{idGuia:int}/tomar")]
    public async Task<IActionResult> TomarGuia(int idGuia)
    {
        try
        {
            await _service.TomarGuiaAsync(idGuia);

            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "La guía fue tomada correctamente.",
                Datos = true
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
        catch(Exception)
        {
            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudo tomar la guía. Inténtelo nuevamente."
            });
        }
    }


    #region modificarlos u eliminaros 
    // POST: api/movimientos-stock/guias/15/lecturas
    [Authorize(Policy = "Stocks.Crear")]
    [HttpPost("guias/{idGuia:int}/lecturas")]
    public async Task<IActionResult> RegistrarLectura(int idGuia, [FromBody] RegistrarLecturaGuiaRequest request)   
    {
        try
        {
            var lectura = await _service.RegistrarLecturaAsync(idGuia, request);

            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Lectura registrada correctamente.",
                Datos = lectura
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
        catch
        {
            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudo registrar la lectura."
            });
        }
    }

    // DELETE: api/movimientos-stock/guias/15/lecturas/100
    [Authorize(Policy = "Stocks.Eliminar")]
    [HttpDelete("guias/{idGuia:int}/lecturas/{idLecturaGuia:long}")]
    public async Task<IActionResult> EliminarLectura(int idGuia, long idLecturaGuia)
    {
        try
        {
            var eliminada = await _service.EliminarLecturaAsync(idGuia, idLecturaGuia);

            if (!eliminada)
            {
                return NotFound(new Respuesta
                {
                    Exito = false,
                    Mensaje = "No se encontró la lectura solicitada."
                });
            }

            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Lectura eliminada correctamente.",
                Datos = eliminada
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
        catch
        {
            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudo eliminar la lectura."
            });
        }
    }
    #endregion

    // POST: api/movimientos-stock/guias/15/finalizar
    [Authorize(Policy = "Stocks.Actualizar")]
    [HttpPost("guias/{idGuia:int}/finalizar")]
    public async Task<IActionResult> FinalizarLectura(int idGuia)
    {
        try
        {
            await _service.FinalizarLecturaAsync(idGuia);

            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "La lectura de la guía finalizó correctamente.",
                Datos = true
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
        catch
        {
            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudo finalizar la lectura de la guía."
            });
        }
    }

}
