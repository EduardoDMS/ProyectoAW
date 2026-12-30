using ProyectoAW.Modules.Guias.DTOs.Requests;
using ProyectoAW.Modules.Guias.DTOs.Responses;
namespace ProyectoAW.Modules.Guias.Services;

public interface IGuiaService
{
    Task<List<GuiaDto>> ObtenerTodosAsync();
    Task<List<GuiaDto>> ListarGuiasXtipoOperacionAsync(int idTipoOperacionGuia);
    Task<GuiaDto?> ObtenerPorIdAsync(int id);
    Task<GuiaDto?> ObtenerGuiaSalidaAsync(int id);
    Task<GuiaDto> CrearAsync(CrearGuiaDto request);
    Task<bool> ActualizarAsync(int id, ActualizarGuiaDto request);
    Task<bool> CancelarAsync(int id);
    Task<ResumenGuiasDto> ObtenerResumenGuiasAsync();
    Task<ResumenOperadorDto> ObtenerMiResumenAsync();
    Task<List<GuiaDto>> ListarGuiasEntradaPendienteAsync();
    Task<List<GuiaDto>> ListarGuiasSalidaPendienteAsync();
    Task<List<GuiaDto>> ListarGuiasEntradaPorOperadorAsync();
    Task<List<GuiaDto>> ListarGuiasSalidaPorOperadorAsync();
    Task<List<GuiaDto>> ListarGuiasEnProcesoPorOperadorAsync();
    Task<List<GuiaDto>> ListarGuiasFinalizadasPorOperadorAsync();
    Task<ContinuacionGuiaDatos> ObtenerContinuacionGuiaAsync(int idGuia);
    Task<ContinuacionSalidaDatos> ObtenerContinuacionSalidaAsync(int idGuia);
    Task<bool> ValidarUbicacionSalidaAsync(int idGuia, string codigoUbicacion);

    Task<List<GuiaDto>> ListarUltimas10GuiasExcedidas();
    Task<GuiaDto> ObtenerGuiaXcodigo(string codigo);
}
