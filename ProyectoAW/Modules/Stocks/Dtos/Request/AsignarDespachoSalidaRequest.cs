using System.ComponentModel.DataAnnotations;

namespace ProyectoAW.Modules.Stocks.Dtos.Request;

public sealed class AsignarDespachoSalidaRequest
{
    [Required, StringLength(100)] 
    public string CodigoProducto { get; init; } = string.Empty;
    
    [Required, StringLength(100)] 
    public string CodigoUbicacionDespacho { get; init; } = string.Empty;
    [Range(1, int.MaxValue)] 
    public int Cantidad { get; init; }
}
