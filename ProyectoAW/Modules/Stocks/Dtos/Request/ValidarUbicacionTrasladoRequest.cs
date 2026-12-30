using System.ComponentModel.DataAnnotations;

namespace ProyectoAW.Modules.Stocks.Dtos.Request;

public sealed class ValidarUbicacionTrasladoRequest
{
    [Range(1, int.MaxValue)]
    public int IdAlmacen { get; init; }
    [Required, StringLength(100)]
    public string CodigoUbicacion { get; init; } = string.Empty;
    [Required, StringLength(100)]
    public string CodigoProducto { get; init; } = string.Empty;
    [Range(1, int.MaxValue)]
    public int Cantidad { get; init; }
    [Required]
    public string Tipo { get; init; } = string.Empty;
    public int? IdDetalleTraslado { get; init; }
}
