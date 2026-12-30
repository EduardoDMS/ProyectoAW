using ProyectoAW.Modules.Maestros.Almacenes.Entities;

namespace ProyectoAW.Modules.Stocks.Entities;

public enum EstadoTrasladoUbicacion
{
    EnProceso = 1,
    Finalizado = 2,
    Cancelado = 3
}

public class PreparacionTrasladoUbicacion
{
    public int IdPreparacionTraslado { get; set; }
    public string NumeroMovimiento { get; private set; } = string.Empty;
    public EstadoTrasladoUbicacion Estado { get; set; } = EstadoTrasladoUbicacion.EnProceso;
    public int IdUsuarioOperador { get; set; }
    public int? IdAlmacen { get; set; }
    public string FechaRegistro { get; set; } = string.Empty;
    public Almacen? Almacen { get; set; }
    public List<DetalleTrasladoUbicacion> Detalles { get; set; } = [];
    public List<MovimientoStock> Movimientos { get; set; } = [];
}
