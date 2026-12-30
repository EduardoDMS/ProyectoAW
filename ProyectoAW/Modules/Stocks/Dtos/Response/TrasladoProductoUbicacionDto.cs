namespace ProyectoAW.Modules.Stocks.Dtos.Response;

public sealed record TrasladoProductoUbicacionDto
{
    public int? IdMovimientoStock { get; init; }
    public bool Finalizado => IdMovimientoStock.HasValue;
    public bool PuedeFinalizar => !Finalizado && CantidadUbicada == Cantidad;
    public Guid IdSolicitud { get; init; }
    public int IdAlmacen { get; init; }
    public string NombreAlmacen { get; init; } = string.Empty;
    public string CodigoProducto { get; init; } = string.Empty;
    public string NombreProducto { get; init; } = string.Empty;
    public string CodigoUbicacionOrigen { get; init; } = string.Empty;
    public string NombreUbicacionOrigen { get; init; } = string.Empty;
    public string CodigoUbicacionDestino { get; init; } = string.Empty;
    public string NombreUbicacionDestino { get; init; } = string.Empty;
    public int Cantidad { get; init; }
    public int CantidadPreparada => Cantidad;
    public int CantidadUbicada { get; init; }
}
