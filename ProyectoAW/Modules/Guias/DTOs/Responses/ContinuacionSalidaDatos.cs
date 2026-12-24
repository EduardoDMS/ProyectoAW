namespace ProyectoAW.Modules.Guias.DTOs.Responses;

public class ContinuacionSalidaDatos
{
    public List<ContinuacionPreparacionSalidaDatos> Productos { get; init; } = new();
    public List<ContinuacionDespachoSalidaDatos> Despachos { get; init; } = new();
}

public class ContinuacionPreparacionSalidaDatos
{
    public int IdProducto { get; init; }
    public string CodProducto { get; init; } = string.Empty;
    public string NombreProducto { get; init; } = string.Empty;
    public decimal CantidadSolicitada { get; init; }
    public decimal CantidadPreparada { get; init; }
    public decimal CantidadPendiente { get; init; }
}

public class ContinuacionDespachoSalidaDatos
{
    public int IdProducto { get; init; }
    public string CodProducto { get; init; } = string.Empty;
    public string NombreProducto { get; init; } = string.Empty;
    public decimal CantidadPreparada { get; init; }
    public decimal CantidadDespachada { get; init; }
    public decimal CantidadPendiente { get; init; }
    public List<UbicacionDespachoSalidaDatos> Ubicaciones { get; init; } = new();
}

public class UbicacionDespachoSalidaDatos
{
    public int IdAsignacion { get; init; }
    public long IdPreparacion { get; init; }
    public int IdUbicacion { get; init; }
    public string CodigoUbicacion { get; init; } = string.Empty;
    public string NombreUbicacion { get; init; } = string.Empty;
    public int Cantidad { get; init; }
}
