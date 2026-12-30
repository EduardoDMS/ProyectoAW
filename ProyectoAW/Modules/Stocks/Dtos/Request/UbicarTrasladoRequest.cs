using System.ComponentModel.DataAnnotations;

namespace ProyectoAW.Modules.Stocks.Dtos.Request;

public sealed class UbicarTrasladoRequest
{
    [Range(1, int.MaxValue)]
    public int IdDetalleTraslado { get; init; }
    [Required, StringLength(100)]
    public string CodigoUbicacionDestino { get; init; } = string.Empty;
    [Range(1, int.MaxValue)]
    public int Cantidad { get; init; }
}
