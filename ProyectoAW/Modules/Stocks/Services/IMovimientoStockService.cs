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
        Task<ProductoRecepcionDto> BuscarProductoRecepcionAsync(int idGuia, string codigo);
        Task<ProductoRecepcionDto> BuscarProductoGuiaAsync(int idGuia, string codigo);
        Task<ResumenSalidaGuiaDto> PrepararProductoSalidaAsync(int idGuia, PrepararProductoSalidaRequest request);
        Task<ResumenSalidaGuiaDto> AsignarDespachoSalidaAsync(int idGuia, AsignarDespachoSalidaRequest request);
        Task<bool> EliminarAsignacionDespachoSalidaAsync(int idGuia, int idAsignacion);
        Task<IReadOnlyList<ResumenSalidaGuiaDto>> ObtenerResumenSalidaAsync(int idGuia);
        Task<RecepcionProductoGuiaDto> RegistrarRecepcionProductoAsync(int idGuia, RegistrarRecepcionProductoRequest request);
        Task<bool> EliminarRecepcionProductoAsync(int idGuia, int idProducto);
        Task<RecepcionProductoGuiaDto> UbicarProductoRecepcionAsync(int idGuia, int idProducto, UbicarProductoRecepcionRequest request);
        Task<RecepcionProductoGuiaDto?> EliminarUbicacionRecepcionAsync(int idGuia, int idProducto, int idUbicacion);
        Task<ResumenRecepcionGuiaDto> ObtenerResumenRecepcionAsync(int idGuia);
        Task<LecturaGuiaDto> RegistrarLecturaAsync(int idGuia, RegistrarLecturaGuiaRequest request);
        Task<bool> EliminarLecturaAsync(int idGuia, long idLecturaGuia);
        Task FinalizarLecturaAsync(int idGuia);
        Task<IReadOnlyList<MovimientoStockDto>> ListarAsync(int? idGuia, int? idAlmacen, int? idOperacion);
    }
}
