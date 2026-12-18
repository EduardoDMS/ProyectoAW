using ProyectoAW.Modules.Maestros.Productos.DTOs;
using ProyectoAW.Modules.Maestros.Productos.DTOs.Requests;
using ProyectoAW.Modules.Maestros.Productos.DTOs.Responses;

namespace ProyectoAW.Modules.Maestros.Productos.Services;

public interface IProductoService
{
    Task<List<ProductoDto>> ObtenerTodosAsync();
    Task<ProductoDto?> ObtenerPorIdAsync(int id);
    Task<ProductoDto?> ObtenerPorCodigoAsync(string codigo);
    Task<ProductoXcodigoDto?> ObtenerProductoPorCodigoAsync(int idGuia, string codigo);
    Task<ProductoDto> CrearAsync(CrearProductoDto dto);
    Task<bool> ActualizarAsync(int id, ActualizarProductoDto dto);
    Task<bool> CambiarEstadoAsync(int id, bool activo);
    Task EliminarProductoAsync(int id);

    Task<List<ProductoAlmacenDto>> ListarPorAlmacenAsync(int idAlmacen);
    Task<ProductoDisponibilidadDto?> ObtenerDisponibilidadPorCodigoAsync(string codigo);
}