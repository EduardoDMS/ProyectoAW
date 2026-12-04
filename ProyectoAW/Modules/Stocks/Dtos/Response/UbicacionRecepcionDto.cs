namespace ProyectoAW.Modules.Stocks.Dtos.Response;

public sealed class UbicacionRecepcionDto
{
    public int IdUbicacion { get; set; }
    public string CodigoUbicacion { get; set; } = string.Empty;
    public string? NombreUbicacion { get; set; }
    public int Cantidad { get; set; }
}
