namespace ProyectoAW.Modules.Stocks.Dtos.Request;

public sealed class TrasladarProductoUbicacionRequest
{
    public Guid IdSolicitud { get; init; }
    public int IdAlmacen { get; init; }
    public string CodigoProducto { get; init; } = string.Empty;
    public string CodigoUbicacionOrigen { get; init; } = string.Empty;
    public string CodigoUbicacionDestino { get; init; } = string.Empty;
    public int Cantidad { get; init; }
}
