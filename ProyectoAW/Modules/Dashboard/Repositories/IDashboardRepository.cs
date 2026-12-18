using ProyectoAW.Modules.Guias.Entities;
using ProyectoAW.Modules.Maestros.Almacenes.DTOs.Responses;

namespace ProyectoAW.Modules.Dashboard.Repositories
{
    public interface IDashboardRepository
    {
        Task<List<AlmacenItemDto>> ListarAlmacenesActivosAsync();
        Task<AlmacenItemDto?> ObtenerAlmacenActivoAsync(int idAlmacen);
        Task<List<UbicacionAlmacenDto>> ListarUbicacionesActivasAsync(int idAlmacen);
        Task<List<StockProductoAlmacenDto>> ListarStockProductosAsync(int idAlmacen);
        Task<Dictionary<int, int>> ContarGuiasAtendidasPorTipoAsync(int idAlmacen);
        Task<int> ContarGuiasVencidasAsync(string inicioHoy);

        //paso 2
        Task<List<Guia>> ListarGuiasEstancadasAsync(string limite);
        Task<Dictionary<int, string>> ObtenerNombresUsuariosAsync(List<int> ids);
        Task<List<MovimientoDiaDto>> ListarMovimientoPorDiaAsync(string desde, int? idAlmacen);
        Task<List<Guia>> ListarGuiasVencidasAsync(string inicioHoy, int top);
        Task<List<ProductoPlanificadoDto>> ListarProductosPlanificadosAlmacenAsync(int idAlmacen, int idEstadoGuia);


        Task<List<Guia>> ListarUltimasGuiasAlmacenAsync(int idAlmacen, int idEstadoGuia, int top);

    }
}
