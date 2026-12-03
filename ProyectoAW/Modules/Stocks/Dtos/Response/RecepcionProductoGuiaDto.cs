namespace ProyectoAW.Modules.Stocks.Dtos.Response;

public sealed class RecepcionProductoGuiaDto
{
    public int IdProducto { get; set; }
    public string CodigoProducto { get; set; } = string.Empty;
    public string NombreProducto { get; set; } = string.Empty;
    public decimal? CantidadEsperada { get; set; }
    public int CantidadRecibida { get; set; }
    public int CantidadUbicada { get; set; }
    public decimal? Diferencia { get; set; }
    public bool EsProductoExtra { get; set; }
    public string? MotivoProductoExtra { get; set; }
    public IReadOnlyList<UbicacionRecepcionDto> Ubicaciones { get; set; } = Array.Empty<UbicacionRecepcionDto>();
}
