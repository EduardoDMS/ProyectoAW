using ProyectoAW.Modules.Maestros.Ubicaciones.Entities;
using ProyectoAW.Modules.Stocks.Entities;

namespace ProyectoAW.Modules.Maestros.Ubicaciones.Repositories
{
    public interface IUbicacionRepository
    {
        Task<List<Ubicacion>> ListarUbicacionesAsync();
       // Task<List<Ubicacion>> ListarUbicacionesAsync(int? idAlmacen, bool soloActivas);
        Task<Ubicacion?> ObtenerUbicacionPorIdAsync(int id);
        Task<Ubicacion?> ObtenerUbicacionPorCodigoAsync(string codigo);
        Task CrearUbicacionAsync(Ubicacion ubicacion);
        Task ActualizarUbicacionAsync(Ubicacion ubicacion);
        Task UbicacionEliminarAsync(Ubicacion ubicacion);
        Task<bool> TieneGuiaAsignadaAsync(int idUbicacion);
        Task<bool> TieneDespachosEnCursoAsync(int idUbicacion);
        Task<List<StockUbicacion>> ListarSaldosUbicacionAsync(int idUbicacion);
        Task<Ubicacion?> ComprobarUbicacionPerteneceAlmacenAsync(string codUbicacion, int idAlmacen);
        Task<List<StockUbicacion>> ListarStockPorUbicacionAsync(int idUbicacion);
    }
}
