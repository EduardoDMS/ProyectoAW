using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ProyectoAW.Infraestructure.RP;
using ProyectoAW.Modules.Guias.DTOs.Requests;
using ProyectoAW.Modules.Guias.Services;
using ProyectoAW.Modules.Stocks.Services;

namespace ProyectoAW.Modules.Guias.Controllers;

[ApiController]
[Route("api/guias")]
public class GuiaApiController : ControllerBase
{
    //Ado
    private readonly IGuiaService _service;
    private readonly IMovimientoStockService _movimientoStockService;

    public GuiaApiController(IGuiaService service, IMovimientoStockService movimientoStockService)
    {
        _service = service;
        _movimientoStockService = movimientoStockService;
    }

    [Authorize(Policy = "Guias.Ver")]
    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        try
        {
            var guias = await _service.ObtenerTodosAsync();
            return Ok( new Respuesta
            {
                Exito = true,
                Mensaje = "Listado de Guias , correcto.",
                Datos = guias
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
                Mensaje = "Hubo un error al consultar la bd para obtener sus guias , comuniquese con soporte o vuelva a intentarlo :( ."
            });
        }
    }


    [Authorize(Policy = "Guias.Ver")]
    [HttpGet("guias-vencidas")]
    public async Task<IActionResult> ListarGuiasPasadas()
    {
        try
        {
            var lista = await _service.ListarUltimas10GuiasExcedidas();
            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Se listo las guias vencidas",
                Datos = lista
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
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "Error interno del servidor",
            });

        }
    }


    [Authorize(Policy = "Guias.Ver")]
    [HttpGet("tipo-operacion/{idTipoOperacionGuia:int}")]
    public async Task<IActionResult> ListarPorOperacion(int idTipoOperacionGuia)
    {
        try
        {
            var guiasOpera = await _service.ListarGuiasXtipoOperacionAsync(idTipoOperacionGuia);
            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Se listo correctamente las guias por el tipo de operacion",
                Datos = guiasOpera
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
                Mensaje = "Error interno en el servidor , contactese con DMS"
            });
        }
    }


    [Authorize(Policy = "Guias.Ver")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        try
        {
            var guia = await _service.ObtenerPorIdAsync(id);
            return Ok( new Respuesta
            {
                Exito = true,
                Mensaje = "Se encontro la guia solicitada",
                Datos = guia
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
                Mensaje = "Algo fallo al querer obtener la guia solicitada"
            });
        }
    }


    [Authorize(Policy = "Guias.Ver")]
    [HttpGet("obtenerXcodigo/{codigo}")]
    public async Task<IActionResult> ObtenerGuiaPorCodigo(string codigo)
    {
        try
        {
            var guia = await _service.ObtenerGuiaXcodigo(codigo);
            return Ok(new Respuesta
            {
               Exito = true,
               Mensaje = $"Se obtuvo la guia con el codigo {codigo}",
               Datos = guia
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
                Mensaje = "Error interno en el servidor "
            });
        }
    }
  

    //cometa
    [Authorize(Policy = "Guias.Ver")]
    [HttpGet("salida/{id:int}")]
    public async Task<IActionResult> ObtenerGuiaSalida(int id)
    {
        try
        {
            var guia = await _service.ObtenerGuiaSalidaAsync(id);
            if (guia is null)
                return NotFound(new Respuesta
                {
                    Exito = false,
                    Mensaje = $"No se encontro la guia de salida {id}."
                });

            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Guia de salida encontrada.",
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
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
            
            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudo obtener la guía de salida."
            });
        }
    }

    [AllowAnonymous]
    [HttpGet("VerificarUbicacionEnGuia/{idGuia:int}/{codigo}")]
    public async Task<IActionResult> ComprobarUbicacionOrigen(int idGuia, string codigo)
    {
        try
        {
            var esValida = await _service.ValidarUbicacionSalidaAsync(idGuia, codigo);
            return Ok(new Respuesta
            {
                Exito = esValida,
                Mensaje = esValida
                    ? "Ubicación válida."
                    : "La ubicación no es válida o no tiene stock para esta guía."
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
                Mensaje = "Ocurrió un error inesperado." 
            });
        }
    }


    [Authorize(Policy = "Guias.Crear")]
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearGuiaDto request)
    {
        try
        {
            var guia = await _service.CrearAsync(request);
            return CreatedAtAction(
                                nameof(ObtenerPorId),
                                new { id = guia.IdGuia },
                                new Respuesta
                                {
                                    Exito = true,
                                    Mensaje = "Se creo la nueva guia con exito",
                                    Datos = guia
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
        catch (DbUpdateException)
        {
            return BadRequest(new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudo guardar la guía. Verifica que el cliente, almacén, producto y usuario enviados existan."
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());

            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudo crear la guia , intentelo nuevamente o comuniquese con DMS " 
            });
        }
    }
    

    [Authorize(Policy = "Administrador")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarGuiaDto request)
    {
        try
        {
            var actualizado = await _service.ActualizarAsync(id, request);
            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Se logro actualizar la guia con exito. ",
                Datos = actualizado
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
                Mensaje = "No se pudo Actualizar la guia , intentelo nuevamente o contactese con DMS"
            });
        }
    }


    [Authorize(Policy = "Guias.Eliminar")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Cancelar(int id)
    {
        try
        {
            var cancelado = await _service.CancelarAsync(id);

            if (!cancelado)
                throw new NegocioException("No se pudo cancelar la guia ");

            return Ok(new Respuesta
            {
                Exito= true,
                Mensaje = "Se cancelo la guia satisfactoriamente",
                Datos = cancelado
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
                Mensaje = "No se pudo cancelar la guia verifique si se encuentra en uso o comuniquese con DMS"
            });
        }
    }


    [Authorize(Policy = "Guias.Ver")]
    [HttpGet("resumen")]
    public async Task<IActionResult> ObtenerResumen() 
    {
        try
        {
            var resumen = await _service.ObtenerResumenGuiasAsync();
            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Resumen de guias obtenido correctamente",
                Datos = resumen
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
                Mensaje = "Error interno contactese con DMS o vuelva a intentarlo"
            });
        }
    }


    [Authorize(Policy = "Guias.Ver")]
    [HttpGet("guias-operador/resumen")]
    public async Task<IActionResult> ObtenerMiResumen()
    {
        try
        {
            var contadorResumen = await _service.ObtenerMiResumenAsync();
            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Datos del operador actual obtenidos correctamente",
                Datos = contadorResumen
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
                Mensaje = "Error interno, comuniquese con DMS o vuelva a intentarlo"
            });
        }
    }


    [Authorize(Policy = "Guias.Ver")]
    [HttpGet("entrada/pendiente")]
    public async Task<IActionResult> ListarGuiasEntradaPendiente()
    {
        try
        {
            var guiasEntradaPendiente = await _service.ListarGuiasEntradaPendienteAsync();
            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Listado de guias de entrada pendiente obtenido correctamente",
                Datos = guiasEntradaPendiente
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
                Mensaje = "Error interno, comuniquese con DMS o vuelva a intentarlo"
            });
        }
    }


    [Authorize(Policy = "Guias.Ver")]
    [HttpGet("salida/pendiente")]
    public async Task<IActionResult> ListarGuiasSalidaPendiente()
    {
        try
        {
            var guiasSalidaPendiente = await _service.ListarGuiasSalidaPendienteAsync();
            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Listado de guias de salida pendiente obtenido correctamente",
                Datos = guiasSalidaPendiente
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
                Mensaje = "Error interno, comuniquese con DMS o vuelva a intentarlo"
            });
        }
    }


    [Authorize(Policy = "Guias.Ver")]
    [HttpGet("listarGuiasxOperador/Entrada")]
    public async Task<IActionResult> ListarGuiasEntradaPorOperador()
    {
        try
        {
            var guiasEntradaOperador = await _service.ListarGuiasEntradaPorOperadorAsync();
            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Se listo correctamente las guias de entrada del usuario actual",
                Datos = guiasEntradaOperador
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
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudo reconocer ,contactese con DMS o vuelva a intentarlo"
            });
        }
    }


    [Authorize(Policy ="Guias.Ver")]
    [HttpGet("listarGuiasxOperador/Salida")]
    public async Task<IActionResult> ListarGuiasSalidaPorOperador()
    {
        try
        {
            var guiasSalidaOperador = await _service.ListarGuiasSalidaPorOperadorAsync();
            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Listado de guias de salida por operador obtenido correctamente",
                Datos = guiasSalidaOperador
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
                Mensaje = "Error interno, comuniquese con DMS o vuelva a intentarlo"
            });
        }
    }


    [Authorize(Policy = "Guias.Ver")]
    [HttpGet("Guias-operador/EnProceso")]
    public async Task<IActionResult> ListarGuiasOperador_EnProceso()
    {
        try
        {
            var guiasEnProceso = await _service.ListarGuiasEnProcesoPorOperadorAsync();
            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Guias en proceso obtenidas correctamente",
                Datos = guiasEnProceso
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
                Mensaje = "Error interno, comuniquese con DMS o vuelva a intentarlo"
            });
        }
    }


    [Authorize(Policy = "Guias.Ver")]
    [HttpGet("Guias-operador/Finalizadas")]
    public async Task<IActionResult> ListarGuiasOperador_Finalizadas()
    {
        try
        {
            var guiasFinalizadas = await _service.ListarGuiasFinalizadasPorOperadorAsync();
            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Guias finalizadas obtenidas correctamente",
                Datos = guiasFinalizadas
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
                Mensaje = "Error interno, comuniquese con DMS o vuelva a intentarlo"
            });
        }
    }


    [Authorize(Policy = "Guias.Actualizar")]
    [HttpPost("{idGuia:int}/tomar")]
    public async Task<IActionResult> TomarGuia(int idGuia)
    {
        try
        {
            await _movimientoStockService.TomarGuiaAsync(idGuia);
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
        catch(Exception ex)
        {
            Console.WriteLine(ex.ToString());

            return StatusCode(500, new Respuesta
            {
                Exito = false,
                Mensaje = "No se pudo tomar la guía. Inténtelo nuevamente."
            });
        }
    }


    [Authorize(Policy = "Guias.Ver")]
    [HttpGet("ContinuarOperacionRecepcion/{idGuia:int}")]
    public async Task<IActionResult> ContinuarOperacionRecepcion(int idGuia)
    {
        try
        {
            var detalleGuia = await _service.ObtenerContinuacionGuiaAsync(idGuia);
            return Ok(new Respuesta
            {
                Exito = true,
                Mensaje = "Detalle de productos y ubicaciones obtenido correctamente.",
                Datos = detalleGuia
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
                Mensaje = "Error interno, comuniquese con DMS o vuelva a intentarlo"
            });
        }
    }

    [Authorize(Policy = "Guias.Ver")]
    [HttpGet("ContinuarOperacionSalida/{idGuia:int}")]
    public async Task<IActionResult> ContinuarOperacionSalida(int idGuia)
    {
        try
        {
            var detalle = await _service.ObtenerContinuacionSalidaAsync(idGuia);
            return Ok(new Respuesta 
            { 
                Exito = true, 
                Mensaje = "Continuación de salida obtenida.",
                Datos = detalle 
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
                Mensaje = "No se pudo obtener la continuación de salida." });
        }
    }

    //[Authorize(Policy = "Guias.Ver")]
    //[HttpGet("ContinuarOperacionDespacho/{idGuia:int}")]
    //public async Task<IActionResult> ContinuarOperacionDespacho(int idGuia)
    //{
    //    try
    //    {
    //        var detalleGuia = await _movimientoStockService.ObtenerResumenSalidaAsync(idGuia);
    //        return Ok(new Respuesta
    //        {
    //            Exito = true,
    //            Mensaje = "Detalle de productos y ubicaciones de salida obtenido correctamente.",
    //            Datos = detalleGuia
    //        });
    //    }
    //    catch (NegocioException ex)
    //    {
    //        return BadRequest(new Respuesta
    //        {
    //            Exito = false,
    //            Mensaje = ex.Message
    //        });
    //    }
    //    catch (Exception ex)
    //    {
    //        Console.WriteLine(ex.ToString());

    //        return StatusCode(500, new Respuesta
    //        {
    //            Exito = false,
    //            Mensaje = "No se pudo obtener el detalle de salida de la guía."
    //        });
    //    }
    //}


}
