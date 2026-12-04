using ProyectoAW.Modules.Maestros.UnidadesMedida.DTOs.Responses;

namespace ProyectoAW.Modules.Stocks.Dtos.Response;

public sealed class ProductoRecepcionDto
{
    public int IdProducto { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool EsProductoExtra { get; set; }
    public decimal? CantidadEsperada { get; set; }

    public string CodigoUnidadMedida { get; set; } = string.Empty;
}

