using ProyectoAW.Modules.Guias.Entities;
using ProyectoAW.Modules.Stocks.Dtos.Request;
using ProyectoAW.Modules.Stocks.Dtos.Response;

namespace ProyectoAW.Modules.Stocks.Services
{
    public interface IMovimientoStockService
    {
        Task TomarGuiaAsync(int idGuia);
        Task<IReadOnlyList<GuiaOperadorDto>> ListarGuiasOperadorAsync(int? idEstadoGuia);
        Task<GuiaOperadorDto> ObtenerMiGuiaAsync(int idGuia);
        Task<ResumenSalidaGuiaDto> PrepararProductoSalidaAsync(int idGuia, PrepararProductoSalidaRequest request);
        Task<ResumenSalidaGuiaDto> AsignarDespachoSalidaAsync(int idGuia, AsignarDespachoSalidaRequest request);
        Task<int> ValidarUbicacionDespachoSalidaAsync(int idGuia, string codigo);
        Task<bool> EliminarAsignacionDespachoSalidaAsync(int idGuia, int idAsignacion);
        Task<IReadOnlyList<ResumenSalidaGuiaDto>> ObtenerResumenSalidaAsync(int idGuia);
        Task<RecepcionProductoGuiaDto> RegistrarRecepcionProductoAsync(int idGuia, RegistrarRecepcionProductoRequest request);
        Task<bool> EliminarRecepcionProductoAsync(int idGuia, string codProducto);
        Task<RecepcionProductoGuiaDto?> UbicarProductoRecepcionAsync(int idGuia, string codProducto, UbicarProductoRecepcionRequest request);
        Task<RecepcionProductoGuiaDto?> EliminarUbicacionRecepcionAsync(int idGuia, string codProducto, string codUbicacion);
        Task<ResumenRecepcionGuiaDto> ObtenerResumenRecepcionAsync(int idGuia);
        Task<bool> EliminarLecturaAsync(int idGuia, long idLecturaGuia);
        Task FinalizarLecturaAsync(int idGuia);
        Task<IReadOnlyList<MovimientoStockDto>> ListarAsync(int? idGuia, int? idAlmacen, int? idOperacion);
    }
}
