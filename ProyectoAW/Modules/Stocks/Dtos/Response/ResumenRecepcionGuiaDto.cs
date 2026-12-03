namespace ProyectoAW.Modules.Stocks.Dtos.Response;

public sealed class ResumenRecepcionGuiaDto
{
    public int IdGuia { get; set; }
    public string NumeroGuia { get; set; } = string.Empty;
    public IReadOnlyList<RecepcionProductoGuiaDto> Productos { get; set; } = Array.Empty<RecepcionProductoGuiaDto>();
}
