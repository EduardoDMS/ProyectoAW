namespace ProyectoAW.Modules.Stocks.Dtos.Response;

public sealed record TrasladoProductoUbicacionDto
{
    public int IdPreparacionTraslado { get; init; }
    public string NumeroMovimiento { get; init; } = string.Empty;
    public string Estado { get; init; } = string.Empty;
    public bool Finalizado => Estado == "Finalizado";
    public bool PuedeFinalizar => Estado == "EnProceso" && IdAlmacen.HasValue &&
        Detalles.Count > 0 && Detalles.All(d => d.CantidadPendiente == 0);
    public int? IdAlmacen { get; init; }
    public string NombreAlmacen { get; init; } = string.Empty;
    public long CantidadPreparada => Detalles.Sum(d => (long)d.CantidadPreparada);
    public long CantidadUbicada => Detalles.Sum(d => (long)d.CantidadUbicada);
    public IReadOnlyList<DetalleTrasladoDto> Detalles { get; init; } = [];
    public IReadOnlyList<ProductoTrasladoDto> Productos => Detalles
        .GroupBy(d => d.IdProducto)
        .Select(g => new ProductoTrasladoDto
        {
            IdProducto = g.Key,
            CodigoProducto = g.First().CodigoProducto,
            NombreProducto = g.First().NombreProducto,
            CantidadPreparada = g.Sum(d => (long)d.CantidadPreparada),
            CantidadUbicada = g.Sum(d => d.CantidadUbicada),
            Detalles = g.ToList()
        }).ToList();
}

public sealed record ProductoTrasladoDto
{
    public int IdProducto { get; init; }
    public string CodigoProducto { get; init; } = string.Empty;
    public string NombreProducto { get; init; } = string.Empty;
    public long CantidadPreparada { get; init; }
    public long CantidadUbicada { get; init; }
    public long CantidadPendiente => CantidadPreparada - CantidadUbicada;
    public IReadOnlyList<DetalleTrasladoDto> Detalles { get; init; } = [];
}

public sealed record DetalleTrasladoDto
{
    public int IdDetalleTraslado { get; init; }
    public int IdProducto { get; init; }
    public string CodigoProducto { get; init; } = string.Empty;
    public string NombreProducto { get; init; } = string.Empty;
    public int IdUbicacionOrigen { get; init; }
    public string CodigoUbicacionOrigen { get; init; } = string.Empty;
    public string NombreUbicacionOrigen { get; init; } = string.Empty;
    public int CantidadPreparada { get; init; }
    public long CantidadUbicada => Destinos.Sum(d => (long)d.Cantidad);
    public long CantidadPendiente => CantidadPreparada - CantidadUbicada;
    public IReadOnlyList<DestinoTrasladoDto> Destinos { get; init; } = [];
}

public sealed record DestinoTrasladoDto
{
    public int IdDestinoTraslado { get; init; }
    public int IdUbicacionDestino { get; init; }
    public string CodigoUbicacionDestino { get; init; } = string.Empty;
    public string NombreUbicacionDestino { get; init; } = string.Empty;
    public int Cantidad { get; init; }
}
