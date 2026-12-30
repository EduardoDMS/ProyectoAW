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
    private readonly IStockService _stockService;


    public MovimientoStockApiController(IMovimientoStockService service,IStockService stockservice)
    {
        _service = service;
        _stockService = stockservice;
    }

    [Authorize(Policy = "Stocks.Ver")]
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int? idGuia, [FromQuery] int? idAlmacen, [FromQuery] int? idOperacion)
    {
        try
        {
            var movimientos = await _service.ListarAsync(idGuia, idAlmacen, idOperacion);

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
        catch(Exception ex)
        {
            Console.WriteLine(ex.ToString());

            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudieron consultar los movimientos de stock."
            });
        }
    }


    [Authorize(Policy = "Stocks.Ver")] 
    [HttpGet("operador/guias/{idGuia:int}")]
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
        catch(Exception ex)
        {
            Console.WriteLine(ex.ToString());

            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudo obtener la guía solicitada."
            });
        }
    }

    //Existencias Service 
    [Authorize(Policy = "Stocks.Ver")]
    [HttpGet("existencias/{idAlmacen:int}")]
    public async Task<IActionResult> Listar(int idAlmacen)
    {
        if (idAlmacen <= 0)
            return BadRequest(new Respuesta
            {
                Exito = false,
                Mensaje = "Selecciona un almacén."
            });

        try
        {
            var existencias = await _stockService.ListarAsync(idAlmacen);
            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Existencias obtenidas correctamente.",
                Datos = existencias
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudieron consultar las existencias."
            });
        }
    }


    //oBTENERrESUMENSALIDA / colocar el campo de Ubicados agregar
    [Authorize(Policy = "Stocks.Ver")]
    [HttpGet("guias/{idGuia:int}/salida/resumen")]
    public async Task<IActionResult> ObtenerResumenSalida(int idGuia)
    {//ubicado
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
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());

            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudo obtener el resumen de salida."
            });
        }
    }


    [Authorize(Policy = "Stocks.Ver")]
    [HttpGet("guias/{idGuia:int}/entrada/resumen")]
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
        catch(Exception ex)
        {
            Console.WriteLine(ex.ToString());

            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudo obtener el resumen de recepción."
            });
        }
    }


    [Authorize(Policy = "Stocks.Ver")]
    [HttpGet("operador/guias")]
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
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudieron consultar las guías del operador."
            });
        }
    }


    [Authorize(Policy = "Stocks.Crear")]
    [HttpPost("guias/{idGuia:int}/salida/preparaciones")]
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
        catch(Exception ex)
        {
            Console.WriteLine(ex.ToString());

            return StatusCode(500, new Respuesta 
            { 
                Exito = false,
                Mensaje = "No se pudo preparar el producto de salida." 
            }); 
        }
    }


    [AllowAnonymous]
    [HttpGet("guias/{idGuia:int}/salida/despachos/validar/{codigo}")]
    public async Task<IActionResult> ValidarUbicacionDespachoSalida(int idGuia, string codigo)
    {
        try
        {
            var idUbicacion = await _service.ValidarUbicacionDespachoSalidaAsync(idGuia, codigo);
            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Ubicación de despacho válida.",
                Datos = new 
                { 
                    IdUbicacion = idUbicacion,
                    Codigo = codigo.Trim() 
                }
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
                Mensaje = "No se pudo validar la ubicación de despacho, ERROR contactese con dms"
            });
        }
    }


    [Authorize(Policy = "Stocks.Crear")]
    [HttpPost("guias/{idGuia:int}/salida/despachos")]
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
        catch(Exception ex) 
        {
            Console.WriteLine(ex.ToString());

            return StatusCode(500, new Respuesta 
            { 
                Exito = false, 
                Mensaje = "No se pudo asignar la cantidad a despacho." 
            }); 
        }
    }


    [Authorize(Policy = "Stocks.Crear")]
    [HttpPost("guias/{idGuia:int}/entrada/recepciones")]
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
        catch(Exception ex)
        {
            Console.WriteLine(ex.ToString());

            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudo registrar la recepción del producto."
            });
        }
    }


    [Authorize(Policy = "Stocks.Crear")]
    [HttpPost("guias/{idGuia:int}/entrada/recepciones/{codProducto}/ubicaciones")]
    public async Task<IActionResult> UbicarProductoRecepcion(int idGuia, string codProducto, [FromBody] UbicarProductoRecepcionRequest request)
    {
        try
        {
            var recepcion = await _service.UbicarProductoRecepcionAsync(idGuia, codProducto, request);

            if (recepcion is null)
                return NotFound(new Respuesta
                {
                    Exito = false,
                    Mensaje = $"No se encontro un producto activo con ese codigo {codProducto}"
                });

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
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());

            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudo ubicar el producto recibido."
            });
        }
    }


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
        catch(Exception ex)
        {
            Console.WriteLine(ex.ToString());

            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudo finalizar la lectura de la guía."
            });
        }
    }


    [Authorize(Policy = "Stocks.Eliminar")]
    [HttpDelete("guias/{idGuia:int}/entrada/recepciones/{codProducto}")]
    public async Task<IActionResult> EliminarRecepcionProducto(int idGuia, string codProducto)
    {
        try
        {
            var eliminada = await _service.EliminarRecepcionProductoAsync(idGuia, codProducto);
            if (!eliminada)
                return NotFound(new Respuesta 
                { 
                    Exito = false,
                    Mensaje = "No se encontró la recepción del producto." 
                });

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
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());

            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudo eliminar la recepción del producto."
            });
        }
    }


    [Authorize(Policy = "Stocks.Eliminar")]
    [HttpDelete("guias/{idGuia:int}/entrada/recepciones/{codProducto}/ubicaciones/{codUbicacion}")]
    public async Task<IActionResult> EliminarUbicacionRecepcion(int idGuia, string codProducto, string codUbicacion)
    {
        try
        {
            var recepcion = await _service.EliminarUbicacionRecepcionAsync(idGuia, codProducto, codUbicacion);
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
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());

            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudo eliminar la asignación de ubicación."
            });
        }
    }


    [Authorize(Policy = "Stocks.Eliminar")]
    [HttpDelete("guias/{idGuia:int}/salida/preparaciones/{idLecturaGuia:long}")]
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
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());

            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudo eliminar la lectura."
            });
        }
    }


    [Authorize(Policy = "Stocks.Eliminar")]
    [HttpDelete("guias/{idGuia:int}/salida/despachos/{idAsignacion:int}")]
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
            }) : NotFound(new Respuesta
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
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());

            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudo eliminar la asignación."
            });
        }
    }

  
}
