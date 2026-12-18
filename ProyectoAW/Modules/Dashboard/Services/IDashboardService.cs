using ProyectoAW.Modules.Maestros.Almacenes.DTOs.Responses;

namespace ProyectoAW.Modules.Dashboard.Services
{
    public interface IDashboardService
    {
        Task<List<AlmacenItemDto>> ListarAlmacenesActivosAsync();
        Task<AlmacenDetalleDto> ObtenerDetalleAlmacenAsync(int idAlmacen);

        Task<GuiasEstancadasDto> ObtenerGuiasEstancadasAsync(int horas);
        Task<MovimientosPorDiaDto> ObtenerMovimientosPorDiaAsync(int dias, int? idAlmacen);

        Task<GuiasVencidasDto> ListarUltimas10GuiasExcedidas();
        Task<AlmacenGuiasDto> ObtenerGuiasAlmacenAsync(int idAlmacen, int top);

    }
}
