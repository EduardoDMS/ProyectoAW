using ProyectoAW.Modules.Stocks.Dtos.Response;
using ProyectoAW.Modules.Stocks.Repositories;

namespace ProyectoAW.Modules.Stocks.Services
{
    public class StockService : IStockService
    {
        private readonly IStockRepository _repository;

        public StockService(IStockRepository repository)
        {
            _repository = repository;
        }

        public Task<IReadOnlyList<ExistenciaDto>> ListarAsync(int idAlmacen)
        {
            return _repository.ListarAsync(idAlmacen);
        }
    }
}
