using ProyectoAW.Modules.Maestros.Proveedores.DTOs.Requests;
using ProyectoAW.Modules.Maestros.Proveedores.DTOs.Responses;

namespace ProyectoAW.Modules.Maestros.Proveedores.Services
{
    public interface IProveedorService
    {
        Task<List<ProveedorDto>> ObtenerTodosAsync();
        Task<ProveedorDto?> ObtenerPorIdAsync(int id);
        Task<ProveedorDto?> ObtenerPorNumeroDocumento(string numeroDocumento);
        Task<ProveedorDto> CrearAsync(CrearProveedorDto dto);
        Task<bool> ActualizarAsync(int id, ActualizarProveedorDto dto);
        Task<bool> CambiarEstadoAsync(int id, bool activo);
        Task EliminarAsync(int idEliminado);
    }
}
