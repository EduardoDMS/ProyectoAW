using ProyectoAW.Modules.Stocks.Entities;

using ProyectoAW.Modules.Stocks.Dtos.Response;

namespace ProyectoAW.Modules.Stocks.Repositories
{
    public interface IStockRepository
    {
        Task<IReadOnlyList<ExistenciaDto>> ListarAsync(
            int? idAlmacen = null, int? idProducto = null, string? codigoUbicacion = null);
        Task<IReadOnlyList<StockAlmacen>> ListarStockAlmacenAsync(
            int? idAlmacen = null, int? idProducto = null);
        Task<IReadOnlyDictionary<int, long>> ObtenerDisponibilidadAsync(
            int idAlmacen, IReadOnlyCollection<int> idsProductos);
    }
}
