using ProyectoAW.Modules.Stocks.Dtos.Response;

namespace ProyectoAW.Modules.Stocks.Services
{
    public interface IStockService
    {
        Task<IReadOnlyList<ExistenciaDto>> ListarAsync(int idAlmacen);
    }
}
