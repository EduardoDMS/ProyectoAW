using ProyectoAW.Modules.Maestros.Proveedores.Entities;

namespace ProyectoAW.Modules.Maestros.Proveedores.Repositories
{
    public interface IProveedorRepository
    {
        Task<List<Proveedor>> ObtenerTodosAsync();
        Task<Proveedor?> ObtenerPorIdAsync(int id);
        Task<Proveedor?> ObtenerPorNumeroDocumentoAsync(string numeroDocumento);
        Task CrearAsync(Proveedor proveedor);
        Task ActualizarAsync(Proveedor proveedor);
        Task EliminarAsync(Proveedor proveedor);
    }
}
