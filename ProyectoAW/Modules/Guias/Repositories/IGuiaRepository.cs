using ProyectoAW.Modules.Guias.DTOs.Responses;
using ProyectoAW.Modules.Guias.Entities;

namespace ProyectoAW.Modules.Guias.Repositories;

public interface IGuiaRepository
{
    Task<List<Guia>> ObtenerTodosAsync();
    Task<Guia?> ObtenerPorIdAsync(int id);
    Task<string?> ValidarReferenciasAsync(Guia guia);
    Task CrearAsync(Guia guia);
    Task ActualizarAsync(Guia guia);
    Task<List<Guia>> ListarGuiasTipoOperacionAsync(int idTipoOperacion);

    Task<Dictionary<int, int>> ContarGuiasPorEstadoAsync();
    Task<int> ContarEntradasPendientesAsync();
    Task<int> ContarSalidasPendientesAsync();

    Task<Dictionary<int, int>> ContarGuiasOperadorPorEstadoAsync(int idOperador);

    // XD
    Task<List<Guia>> ListarGuiaEntradaPendiente();
    Task<List<Guia>> ListarGuiaSalidaPendiente();

    //Listado de guías por operador y estado
    Task <List<Guia>> ListarGuiasEntradaPorOperadorAsync(int idOperador);
    Task <List<Guia>> ListarGuiasSalidaPorOperadorAsync(int idOperador);

    Task<List<ContinuacionRecepcionDatos>> ObtenerContinuacionRecepcionAsync(int idGuia, int idOperador);
    Task<List<ContinuacionUbicacionDatos>> ObtenerContinuacionUbicacionAsync(int idGuia, int idOperador);

    Task<List<Guia>> ListarGuiasEnProcesoPorOperadorAsync(int idOperador);
    Task<List<Guia>> ListarGuiasFinalizadasPorOperadorAsync(int idOperador);

}
