namespace ProyectoAW.Modules.Stocks.Dtos.Response;

public sealed class ResumenSalidaGuiaDto
{
    public int IdProducto { get; set; }
    public string CodigoProducto { get; set; } = string.Empty;
    public string NombreProducto { get; set; } = string.Empty;
    public decimal CantidadEsperada { get; set; }
    public int CantidadPreparada { get; set; }
    public int CantidadUbicada => UbicacionesDespacho.Sum(ubicacion => ubicacion.Cantidad);
    public decimal Diferencia => CantidadPreparada - CantidadEsperada;
    public IReadOnlyList<DetalleSalidaUbicacionDto> UbicacionesOrigen { get; set; } = Array.Empty<DetalleSalidaUbicacionDto>();
    public IReadOnlyList<DetalleSalidaUbicacionDto> UbicacionesDespacho { get; set; } = Array.Empty<DetalleSalidaUbicacionDto>();
}

public sealed class DetalleSalidaUbicacionDto
{
    public long? IdPreparacion { get; set; }
    public int? IdAsignacion { get; set; }
    public string? CodigoUbicacion { get; set; }
    public int Cantidad { get; set; }
}
