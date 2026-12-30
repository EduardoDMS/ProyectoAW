using ProyectoAW.Modules.Maestros.Almacenes.Entities;
using ProyectoAW.Modules.Maestros.Productos.Entities;
using ProyectoAW.Modules.Maestros.Ubicaciones.Entities;

namespace ProyectoAW.Modules.Stocks.Entities;

public class PreparacionTrasladoUbicacion
{
    public Guid IdSolicitud { get; set; }
    public int IdUsuarioOperador { get; set; }
    public int IdAlmacen { get; set; }
    public int IdProducto { get; set; }
    public int IdUbicacionOrigen { get; set; }
    public int? IdUbicacionDestino { get; set; }
    public int Cantidad { get; set; }
    public int? IdMovimientoStock { get; set; }
    public string FechaRegistro { get; set; } = string.Empty;
    public Almacen? Almacen { get; set; }
    public Producto? Producto { get; set; }
    public Ubicacion? UbicacionOrigen { get; set; }
    public Ubicacion? UbicacionDestino { get; set; }
    public MovimientoStock? Movimiento { get; set; }
}
