using ProyectoAW.Modules.Guias.Entities;
using ProyectoAW.Modules.Stocks.Entities;
using ProyectoAW.Modules.Maestros.Ubicaciones.Entities;
using ProyectoAW.Modules.Maestros.Productos.Entities;

namespace ProyectoAW.Modules.Stocks.Repositories
{
    public interface ILecturaGuiaRepository 
    {
        Task<Guia?> ObtenerGuiaParaLecturaAsync(int idGuia);
        Task<Guia?> ObtenerGuiaOperadorAsync(int idGuia, int idOperador);
        Task<IReadOnlyList<Guia>> ListarGuiasParaLecturaAsync(int? idEstadoGuia);
        Task<IReadOnlyList<Guia>> ListarGuiasParaOperadorAsync(int idOperador, int? intEstadoGuia);
        Task<IReadOnlyList<LecturaGuia>> ListarLecturasAsync(int idGuia, int idOperador);
        Task<LecturaGuia?> ObtenerLecturaGuiaAsync(int idGuia, long idLecturaGuia, int idOperador);
        Task<IReadOnlySet<int>> ObtenerUbicacionesActivasAsync(int idAlmacen,IReadOnlyCollection<int> idsUbicaciones,bool soloDespacho);
        Task<Ubicacion?> ObtenerUbicacionPorIdAsync(int idUbicacion);
        Task<bool> ExisteOperadorAsync(int idOperador);
        Task<bool> TieneUbicacionesDeDespacho(int idAlmacen);
        Task<string?> ObtenerCodigoProductoAsync(int idProducto);
        Task<Producto?> ObtenerProductoPorCodigoAsync(string codigo);
        Task<Ubicacion?> ObtenerUbicacionActivaPorCodigoAsync(int idAlmacen, string codigo);
        Task<IReadOnlyList<RecepcionProductoGuia>> ListarRecepcionesProductoAsync(int idGuia);
        Task<RecepcionProductoGuia?> ObtenerRecepcionProductoAsync(int idGuia, int idProducto);
        Task<RecepcionProductoGuia?> ObtenerRecepcionProductoConUbicacionesAsync(int idGuia, int idProducto);
        void AgregarRecepcionProducto(RecepcionProductoGuia recepcion);
        void EliminarRecepcionProducto(RecepcionProductoGuia recepcion);
        void AgregarUbicacionRecepcion(UbicacionRecepcionGuia ubicacion);
        void EliminarUbicacionRecepcion(UbicacionRecepcionGuia ubicacion);
        Task<long> ObtenerCantidadStockAsync(int idUbicacion, int idProducto);
        Task<long> ObtenerCantidadLeidaAsync(int idGuia, int idProducto,int idUbicacion);
        Task<IReadOnlyList<LecturaGuia>> ListarPreparacionesSalidaAsync(int idGuia);
        Task<IReadOnlyList<LecturaGuia>> ListarPreparacionesSalidaAsync(int idGuia, int idProducto);
        Task<IReadOnlyList<AsignacionDespachoSalidaGuia>> ListarAsignacionesDespachoAsync(int idGuia);
        Task<AsignacionDespachoSalidaGuia?> ObtenerAsignacionDespachoAsync(int idGuia, int idOperador, int idAsignacion);
        Task<int> ObtenerCantidadDespachadaAsync(long idLecturaGuia);
        void AgregarAsignacionDespacho(AsignacionDespachoSalidaGuia asignacion);
        void EliminarAsignacionDespacho(AsignacionDespachoSalidaGuia asignacion);
        Task GuardarCambiosAsync();
        void AgregarLectura(LecturaGuia lectura);
        void EliminarLectura(LecturaGuia lectura);
    }
}
