using System.ComponentModel.DataAnnotations;

namespace ProyectoAW.Modules.Stocks.Dtos.Request;

public sealed class PrepararTrasladoUbicacionRequest
{
    // recordar que el init isirve para darle solamente un valor inicial y luego dejarlo a modo de lectura
    public int IdAlmacen { get; init; }
    public string CodigoProducto { get; init; } = string.Empty;
    public string CodigoUbicacionOrigen { get; init; } = string.Empty;
    public int Cantidad { get; init; }
}
