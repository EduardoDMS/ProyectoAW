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
    private readonly TrasladoProductoUbicacionService _traslados;


    public MovimientoStockApiController(IMovimientoStockService service,IStockService stockservice,
        TrasladoProductoUbicacionService traslados)
    {
        _service = service;
        _stockService = stockservice;
        _traslados = traslados;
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

  

    [Authorize(Policy = "Operador")]
    [Authorize(Policy = "Stocks.Crear")]
    [HttpPost("ubicaciones/iniciar")]
    public async Task<IActionResult> IniciarTraslado()
    {
        try
        {
            var inicio = await _traslados.IniciarAsync();
            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Traslado iniciado correctamente.",
                Datos = inicio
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
                Mensaje = "No se pudo completar la operación de traslado."
            });
        }
    }

    [Authorize(Policy = "Operador")]
    [Authorize(Policy = "Stocks.Ver")]
    [HttpGet("ubicaciones/en-proceso")]
    public async Task<IActionResult> ListarTrasladosEnProceso()
    {
        try
        {
            var traslado_proceso = await _traslados.ListarEnProcesoAsync();

            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Traslados en proceso obtenidos correctamente.",
                Datos = traslado_proceso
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
                Mensaje = "No se pudo completar la operación de traslado."
            });
        }
    }

    [Authorize(Policy = "Operador")]
    [Authorize(Policy = "Stocks.Actualizar")]
    [HttpPost("ubicaciones/{idPreparacion:int}/preparar")]
    public async Task<IActionResult> PrepararTraslado(int idPreparacion, [FromBody] PrepararTrasladoUbicacionRequest request)
    {
        try
        {
            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Origen preparado correctamente.",
                Datos = await _traslados.PrepararAsync(idPreparacion, request)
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
                Mensaje = "No se pudo completar la operación de traslado."
            });
        }
    }

    [Authorize(Policy = "Operador")]
    [Authorize(Policy = "Stocks.Actualizar")]
    [HttpPost("ubicaciones/{idPreparacion:int}/ubicar")]
    public async Task<IActionResult> UbicarTraslado(int idPreparacion, [FromBody] UbicarTrasladoRequest request)
    {
        try
        {
            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Destino asignado correctamente.",
                Datos = await _traslados.UbicarAsync(idPreparacion, request)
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
                Mensaje = "No se pudo completar la operación de traslado."
            });
        }
    }

    [Authorize(Policy = "Operador")]
    [Authorize(Policy = "Stocks.Ver")]
    [HttpGet("ubicaciones/{idPreparacion:int}/resumen")]
    public async Task<IActionResult> ObtenerResumenTraslado(int idPreparacion)
    {
        try
        {
            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Resumen obtenido correctamente.",
                Datos = await _traslados.ObtenerResumenAsync(idPreparacion)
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
                Mensaje = "No se pudo completar la operación de traslado."
            });
        }
    }

    [Authorize(Policy = "Operador")]
    [Authorize(Policy = "Stocks.Actualizar")]
    [HttpPost("ubicaciones/{idPreparacion:int}/finalizar")]
    public async Task<IActionResult> FinalizarTraslado(int idPreparacion)
    {
        try
        {
            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Traslado finalizado correctamente.",
                Datos = await _traslados.FinalizarAsync(idPreparacion)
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
                Mensaje = "No se pudo completar la operación de traslado."
            });
        }
    }

    [Authorize(Policy = "Operador")]
    [Authorize(Policy = "Stocks.Actualizar")]
    [HttpPost("ubicaciones/{idPreparacion:int}/cancelar")]
    public async Task<IActionResult> CancelarTraslado(int idPreparacion)
    {
        try
        {
            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Traslado cancelado correctamente.",
                Datos = await _traslados.CancelarAsync(idPreparacion)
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
                Mensaje = "No se pudo completar la operación de traslado."
            });
        }
    }

    [Authorize(Policy = "Operador")]
    [Authorize(Policy = "Stocks.Ver")]
    [HttpPost("ubicaciones/{idPreparacion:int}/validar-ubicacion")]
    public async Task<IActionResult> ValidarUbicacionTraslado(int idPreparacion, [FromBody] ValidarUbicacionTrasladoRequest request)
    {
        try
        {
            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Ubicación válida para el almacén seleccionado.",
                Datos = await _traslados.ValidarUbicacionAsync(idPreparacion, request)
            });
        }
        catch (NegocioException ex)
        {
            return BadRequest(new Respuesta { Exito = false, Mensaje = ex.Message });
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
            return StatusCode(500, new Respuesta { Exito = false, Mensaje = "No se pudo validar la ubicación." });
        }
    }

    [Authorize(Policy = "Operador")]
    [Authorize(Policy = "Stocks.Ver")]
    [HttpGet("ubicaciones/{idPreparacion:int}/detalles")]
    public async Task<IActionResult> ObtenerDetallesTraslado(int idPreparacion)
    {
        try
        {
            var resumen = await _traslados.ObtenerResumenAsync(idPreparacion);
            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Detalles del traslado obtenidos correctamente.",
                Datos = new
                {
                    resumen.IdPreparacionTraslado,
                    resumen.NumeroMovimiento,
                    resumen.IdAlmacen,
                    resumen.NombreAlmacen,
                    resumen.Estado,
                    resumen.PuedeFinalizar,
                    resumen.Productos
                }
            });
        }
        catch (NegocioException ex)
        {
            return BadRequest(new Respuesta { Exito = false, Mensaje = ex.Message });
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
            return StatusCode(500, new Respuesta { Exito = false, Mensaje = "No se pudieron obtener los detalles." });
        }
    }
}
