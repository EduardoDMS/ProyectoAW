using System.ComponentModel.DataAnnotations;

namespace ProyectoAW.Modules.Stocks.Dtos.Request;

public sealed class RegistrarRecepcionProductoRequest
{
    [Required]
    [StringLength(100)]
    public string CodigoProducto { get; init; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int CantidadRecibida { get; init; }

    [StringLength(100)]
    public string? Lote { get; init; }

    [StringLength(100)]
    public string? Serie { get; init; }

    [StringLength(300)]
    public string? Observacion { get; init; }

    [StringLength(300)]
    public string? MotivoProductoExtra { get; init; }
}
