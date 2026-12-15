using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ProyectoAW.Infraestructure.RP;
using ProyectoAW.Modules.Maestros.MotivosGuia.DTOs.Requests;
using ProyectoAW.Modules.Maestros.MotivosGuia.Services;

namespace ProyectoAW.Modules.Maestros.MotivosGuia.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MotivoGuiaApiController : ControllerBase
{
    private readonly IMotivoGuiaService _service;

    public MotivoGuiaApiController(IMotivoGuiaService service)
    {
        _service = service;
    }

    [Authorize(Policy = "MotivosGuia.Ver")]
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int? idOperacion, [FromQuery] bool soloActivos = false)
    {
        try
        {
            var motivos = await _service.ListarAsync(idOperacion, soloActivos);
            return Ok(new Respuesta
            {
                Mensaje = "Motivos obtenidos exitosamente.",
                Exito = true,
                Datos = motivos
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
                Mensaje = "Ocurrio un error inesperado.",
                Exito = false 
            });
        }
    }

    [Authorize(Policy = "MotivosGuia.Ver")]
    [HttpGet("comportamientos")]
    public async Task<IActionResult> ListarComportamientos()
    {
        try
        {
            var tipos = await _service.ListarComportamientosAsync();
            return Ok(new Respuesta
            {
                Mensaje = "Tipos de comportamiento obtenidos exitosamente.",
                Exito = true,
                Datos = tipos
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
                Mensaje = "Ocurrio un error inesperado.",
                Exito = false 
            });
        }
    }

    [Authorize(Policy = "MotivosGuia.Ver")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id)
    {
        try
        {
            var motivo = await _service.ObtenerAsync(id);
            return Ok(new Respuesta
            {
                Mensaje = "Motivo encontrado.",
                Exito = true,
                Datos = motivo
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
                Mensaje = "Ocurrio un error inesperado.",
                Exito = false 
            });
        }
    }

    [Authorize(Policy = "MotivosGuia.Crear")]
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearMotivoGuiaDto request)
    {
        try
        {
            var motivo = await _service.CrearAsync(request);
            return CreatedAtAction(nameof(Obtener), new { id = motivo.IdMotivoGuia }, new Respuesta
            {
                Mensaje = "Motivo creado exitosamente.",
                Exito = true,
                Datos = motivo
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
                Mensaje = "Ocurrio un error inesperado.",
                Exito = false 
            });
        }
    }

    [Authorize(Policy = "MotivosGuia.Actualizar")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarMotivoGuiaDto request)
    {
        try
        {
            var actualizado = await _service.ActualizarAsync(id, request);
            
            if (!actualizado)
                throw new NegocioException("No fue posible actualizar el motivo.");

            return Ok(new Respuesta
            {
                Mensaje = "Motivo actualizado exitosamente.",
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

            return StatusCode(500, new Respuesta 
            { 
                Mensaje = "Ocurrio un error inesperado.", 
                Exito = false 
            });
        }
    }

    [Authorize(Policy = "MotivosGuia.Actualizar")]
    [HttpPatch("{id:int}/estado")]
    public async Task<IActionResult> CambiarEstado(int id, [FromBody] bool activo)
    {
        try
        {
            var actualizado = await _service.CambiarEstadoAsync(id, activo);
            if (!actualizado)
                throw new NegocioException("No fue posible actualizar el estado del motivo.");

            return Ok(new Respuesta
            {
                Mensaje = "Estado del motivo actualizado exitosamente.",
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

            return StatusCode(500, new Respuesta 
            { 
                Mensaje = "Ocurrio un error inesperado.",
                Exito = false 
            });
        }
    }

    [Authorize(Policy = "MotivosGuia.Eliminar")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        try
        {
            await _service.EliminarAsync(id);
            return Ok(new Respuesta
            {
                Mensaje = "Motivo eliminado exitosamente.",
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

            return StatusCode(500, new Respuesta 
            { 
                Mensaje = "Ocurrio un error inesperado.",
                Exito = false 
            });
        }
    }
}
